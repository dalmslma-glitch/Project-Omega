using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Finds and reserves cover positions that block a hostile target's line of fire.
/// Uses a shared cover-point registry and validates NavMesh paths before keeping
/// a reservation, so soldiers do not remain assigned to unreachable positions.
/// </summary>
[DisallowMultipleComponent]
public class SoldierCoverController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform eyePoint;
    [SerializeField] private CoverPoint currentCover;

    [Header("Search")]
    [SerializeField, Min(1f)] private float searchRadius = 24f;
    [SerializeField, Min(0.1f)] private float arrivalDistance = 1.1f;
    [SerializeField, Min(0.1f)] private float searchCooldown = 1.0f;
    [SerializeField] private LayerMask coverObstacleLayers = ~0;
    [SerializeField] private LayerMask navigationGroundLayers = ~0;

    [Header("Navigation")]
    [SerializeField, Min(0.25f)] private float pathFailureTimeout = 4f;
    [SerializeField, Min(0.1f)] private float fallbackMoveSpeed = 3f;

    [Header("Behaviour")]
    [SerializeField] private bool stopAtCover = true;
    [SerializeField] private bool releaseCoverWhenDisabled = true;

    public bool HasCover => currentCover != null && currentCover.IsUsable;
    public bool IsAtCover { get; private set; }

    private Vector3 fallbackDestination;
    private bool fallbackMoving;
    private bool navMeshPathRequested;
    private float pathDeadline;
    private float nextSearchTime;
    private float movementSpeedMultiplier = 1f;
    private float originalAgentSpeed = 3.5f;

    private void Awake()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (characterController == null) characterController = GetComponent<CharacterController>();
        if (agent != null) originalAgentSpeed = agent.speed;
        if (eyePoint == null) eyePoint = transform;
    }

    public void SetMovementSpeedMultiplier(float multiplier)
    {
        movementSpeedMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);
        if (agent != null) agent.speed = originalAgentSpeed * movementSpeedMultiplier;
    }

    public bool SeekCover(Transform threat)
    {
        if (threat == null || Time.time < nextSearchTime) return false;
        nextSearchTime = Time.time + searchCooldown;

        // CoverPoint maintains this list as objects enable/disable. This avoids
        // repeated scene-wide object searches and their temporary array allocations.
        var points = CoverPoint.ActivePoints;
        CoverPoint best = null;
        float bestScore = float.MaxValue;
        Vector3 threatPosition = threat.position + Vector3.up * 1.2f;

        for (int i = 0; i < points.Count; i++)
        {
            CoverPoint point = points[i];
            if (point == null || !point.IsUsable ||
                (!point.IsAvailable && point != currentCover))
                continue;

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
            if (!IsAtCover && !fallbackMoving && !navMeshPathRequested)
                MoveToCover(best.Position);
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
        navMeshPathRequested = false;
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
        bool hasUsableAgent = agent != null && agent.enabled && agent.isOnNavMesh;
        if (hasUsableAgent &&
            NavMesh.SamplePosition(destination, out NavMeshHit navHit, 2f, agent.areaMask) &&
            agent.SetDestination(navHit.position))
        {
            fallbackMoving = false;
            navMeshPathRequested = true;
            pathDeadline = Time.time + pathFailureTimeout;
            agent.isStopped = false;
            return;
        }

        BeginFallbackMovement(destination);
    }

    private void BeginFallbackMovement(Vector3 destination)
    {
        // Never let an old NavMesh path fight the manual fallback movement.
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        navMeshPathRequested = false;
        fallbackDestination = destination;
        fallbackMoving = true;
        IsAtCover = false;
    }

    private void Update()
    {
        if (currentCover != null && !currentCover.IsUsable)
        {
            ReleaseCurrentCover();
            IsAtCover = false;
            fallbackMoving = false;
            navMeshPathRequested = false;
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.ResetPath();
            }
        }

        if (fallbackMoving)
        {
            Vector3 nextPosition = Vector3.MoveTowards(transform.position,
                fallbackDestination, fallbackMoveSpeed * movementSpeedMultiplier * Time.deltaTime);
            Vector3 movementDelta = nextPosition - transform.position;
            if (characterController != null && characterController.enabled)
                characterController.Move(movementDelta);
            else
                transform.position = nextPosition;
            if (Vector3.Distance(transform.position, fallbackDestination) <= arrivalDistance)
            {
                fallbackMoving = false;
                IsAtCover = true;
            }
        }

        if (currentCover == null || !navMeshPathRequested)
            return;

        // If an agent is removed or detached from the NavMesh mid-move, retain
        // the existing cover reservation and switch to the lightweight fallback.
        if (agent == null || !agent.enabled || !agent.isOnNavMesh)
        {
            BeginFallbackMovement(currentCover.Position);
            return;
        }

        if (agent.pathPending)
        {
            if (Time.time >= pathDeadline)
                FailNavigationToCover();
            return;
        }

        float arrivalThreshold = Mathf.Max(arrivalDistance, agent.stoppingDistance);
        if (agent.hasPath)
        {
            if (agent.pathStatus != NavMeshPathStatus.PathComplete)
            {
                FailNavigationToCover();
                return;
            }

            if (agent.remainingDistance <= arrivalThreshold)
            {
                navMeshPathRequested = false;
                IsAtCover = true;
                if (stopAtCover) agent.isStopped = true;
            }
            else if (Time.time >= pathDeadline)
            {
                FailNavigationToCover();
            }
            return;
        }

        // A completed agent path may be cleared by Unity on arrival. Confirm
        // physical proximity before treating an empty path as a successful move.
        if (Vector3.Distance(transform.position, currentCover.Position) <= arrivalThreshold)
        {
            navMeshPathRequested = false;
            IsAtCover = true;
            if (stopAtCover) agent.isStopped = true;
        }
        else if (Time.time >= pathDeadline)
        {
            FailNavigationToCover();
        }
    }

    private void FailNavigationToCover()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.ResetPath();
        }

        navMeshPathRequested = false;
        fallbackMoving = false;
        IsAtCover = false;
        ReleaseCurrentCover();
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
        navMeshPathRequested = false;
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
