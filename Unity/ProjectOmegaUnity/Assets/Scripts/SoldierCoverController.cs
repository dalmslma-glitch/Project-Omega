using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Finds and reserves cover positions that block a hostile target's line of fire.
/// Searches are throttled so multiple enemies do not scan the entire level every frame.
/// </summary>
[DisallowMultipleComponent]
public class SoldierCoverController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform eyePoint;
    [SerializeField] private CoverPoint currentCover;

    [Header("Search")]
    [SerializeField, Min(1f)] private float searchRadius = 24f;
    [SerializeField, Min(0.1f)] private float arrivalDistance = 1.1f;
    [SerializeField, Min(0.1f)] private float searchCooldown = 1.0f;
    [SerializeField] private LayerMask coverObstacleLayers = ~0;
    [SerializeField] private LayerMask navigationGroundLayers = ~0;

    [Header("Behaviour")]
    [SerializeField] private bool stopAtCover = true;
    [SerializeField] private bool releaseCoverWhenDisabled = true;

    public bool HasCover => currentCover != null;
    public bool IsAtCover { get; private set; }

    private Vector3 fallbackDestination;
    private bool fallbackMoving;
    private float nextSearchTime;

    private void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (eyePoint == null) eyePoint = transform;
    }

    public bool SeekCover(Transform threat)
    {
        if (threat == null || Time.time < nextSearchTime) return false;
        nextSearchTime = Time.time + searchCooldown;

        CoverPoint[] points = FindObjectsOfType<CoverPoint>();
        CoverPoint best = null;
        float bestScore = float.MaxValue;
        Vector3 threatPosition = threat.position + Vector3.up * 1.2f;

        foreach (CoverPoint point in points)
        {
            if (point == null || (!point.IsAvailable && point != currentCover)) continue;
            Vector3 candidate = point.Position;
            float distance = Vector3.Distance(transform.position, candidate);
            if (distance > searchRadius || !IsProtectedFrom(threatPosition, candidate))
                continue;

            float score = distance + Vector3.Distance(threat.position, candidate) * 0.08f;
            if (score < bestScore)
            {
                best = point;
                bestScore = score;
            }
        }

        if (best == null) return false;
        if (best == currentCover)
        {
            if (!IsAtCover) MoveToCover(best.Position);
            return true;
        }
        if (!best.TryClaim(this)) return false;

        ReleaseCurrentCover();
        currentCover = best;
        IsAtCover = false;
        MoveToCover(best.Position);
        return true;
    }

    public void LeaveCover()
    {
        ReleaseCurrentCover();
        IsAtCover = false;
        fallbackMoving = false;
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.ResetPath();
        }
    }

    private bool IsProtectedFrom(Vector3 threatPosition, Vector3 candidate)
    {
        Vector3 chest = candidate + Vector3.up * 1.1f;
        Vector3 direction = chest - threatPosition;
        float distance = direction.magnitude;
        if (distance < 0.1f) return false;
        return Physics.Raycast(threatPosition, direction / distance, distance,
            coverObstacleLayers, QueryTriggerInteraction.Ignore);
    }

    private void MoveToCover(Vector3 destination)
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh &&
            NavMesh.SamplePosition(destination, out NavMeshHit navHit, 2f, agent.areaMask))
        {
            fallbackMoving = false;
            agent.isStopped = false;
            agent.SetDestination(navHit.position);
            return;
        }
        // Do not let an old NavMesh path fight the manual fallback movement.
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
        fallbackDestination = destination;
        fallbackMoving = true;
        IsAtCover = false;
    }

    private void Update()
    {
        if (fallbackMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position,
                fallbackDestination, 3f * Time.deltaTime);
            if (Vector3.Distance(transform.position, fallbackDestination) <= arrivalDistance)
            {
                fallbackMoving = false;
                IsAtCover = true;
            }
        }

        if (currentCover == null || agent == null || !agent.enabled || !agent.isOnNavMesh)
            return;

        if (!agent.pathPending &&
            (agent.remainingDistance <= Mathf.Max(arrivalDistance, agent.stoppingDistance)))
        {
            IsAtCover = true;
            if (stopAtCover) agent.isStopped = true;
        }
    }

    private void ReleaseCurrentCover()
    {
        if (currentCover != null) currentCover.Release(this);
        currentCover = null;
    }

    private void OnDisable()
    {
        if (releaseCoverWhenDisabled) ReleaseCurrentCover();
        fallbackMoving = false;
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.ResetPath();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (currentCover == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, currentCover.Position);
        Gizmos.DrawWireSphere(currentCover.Position, 0.35f);
    }
}