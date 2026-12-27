using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public class SquadTacticalMember : MonoBehaviour
{
    public enum Order { Follow, Hold, Defend, Attack }

    [Header("Movement")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private CharacterController characterController;
    [SerializeField, Min(0.1f)] private float fallbackMoveSpeed = 3.5f;
    [SerializeField, Range(0.25f, 1f)] private float injurySpeedMultiplier = 1f;
    [SerializeField, Min(0.1f)] private float arrivalDistance = 1.4f;
    [SerializeField] private Transform formationLeader;
    [SerializeField] private Vector3 formationOffset;
    [SerializeField, Min(0.05f)] private float destinationRefreshInterval = 0.35f;
    [SerializeField, Min(0.1f)] private float destinationChangeThreshold = 0.8f;

    [Header("Combat")]
    [SerializeField] private WeaponController weapon;
    [SerializeField] private TeamMember teamMember;
    [SerializeField] private SoldierCoverController coverController;
    [SerializeField, Min(1f)] private float engagementRange = 28f;
    [SerializeField, Min(0.1f)] private float fireInterval = 0.22f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;

    private Order currentOrder = Order.Follow;
    private SoldierHealth soldierHealth;
    private Transform attackTarget;
    private Vector3 attackApproachOffset;
    private Vector3 defendPosition;
    private float nextShotTime;
    private float nextDestinationRefreshTime;
    private Vector3 lastDestination;
    private bool hasDestination;
    private NavMeshPath cachedPath;

    public Order CurrentOrder => currentOrder;
    public Transform AttackTarget => attackTarget;

    public void SetInjurySpeedMultiplier(float multiplier)
    {
        injurySpeedMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);
        if (navAgent != null) navAgent.speed = fallbackMoveSpeed * injurySpeedMultiplier;
    }

    private void Awake()
    {
        cachedPath = new NavMeshPath();
        if (navAgent == null) navAgent = GetComponent<NavMeshAgent>();
        if (characterController == null) characterController = GetComponent<CharacterController>();
        if (navAgent != null) navAgent.speed = fallbackMoveSpeed * injurySpeedMultiplier;
        if (weapon == null) weapon = GetComponentInChildren<WeaponController>();
        if (coverController == null) coverController = GetComponent<SoldierCoverController>();
        if (soldierHealth == null)
            soldierHealth = GetComponent<SoldierHealth>() ??
                GetComponentInChildren<SoldierHealth>(true) ??
                GetComponentInParent<SoldierHealth>();
        if (teamMember == null)
            teamMember = GetComponent<TeamMember>() ??
                GetComponentInChildren<TeamMember>(true) ??
                GetComponentInParent<TeamMember>();
    }

    private void Update()
    {
        // Incapacitated squad members retain their assigned order, but never
        // move, seek cover, or fire until a medic revives them.
        if (soldierHealth != null && (soldierHealth.IsDead || soldierHealth.IsDowned))
        {
            StopMovement();
            if (coverController != null) coverController.LeaveCover();
            return;
        }

        switch (currentOrder)
        {
            case Order.Follow: UpdateFollow(); break;
            case Order.Hold: StopMovement(); break;
            case Order.Defend: UpdateDefend(); break;
            case Order.Attack: UpdateAttack(); break;
        }
    }

    public void IssueFollow(Transform leader, Vector3 offset)
    {
        if (!IsOperational()) return;
        formationLeader = leader;
        formationOffset = offset;
        attackTarget = null;
        attackApproachOffset = Vector3.zero;
        if (coverController != null) coverController.LeaveCover();
        currentOrder = Order.Follow;
        InvalidateDestination();
        ResumeMovement();
    }

    public void IssueHold()
    {
        if (!IsOperational()) return;
        attackTarget = null;
        attackApproachOffset = Vector3.zero;
        if (coverController != null) coverController.LeaveCover();
        currentOrder = Order.Hold;
        InvalidateDestination();
        StopMovement();
    }

    public void IssueDefend(Vector3 position)
    {
        if (!IsOperational()) return;
        defendPosition = position;
        attackTarget = null;
        attackApproachOffset = Vector3.zero;
        if (coverController != null) coverController.LeaveCover();
        currentOrder = Order.Defend;
        InvalidateDestination();
        MoveTo(defendPosition);
    }

    public void IssueAttack(Transform target)
    {
        IssueAttack(target, Vector3.zero);
    }

    public void IssueAttack(Transform target, Vector3 localApproachOffset)
    {
        if (!IsOperational()) return;
        if (target == null || !IsValidAttackTarget(target)) return;
        attackTarget = target;
        attackApproachOffset = localApproachOffset;
        currentOrder = Order.Attack;
        InvalidateDestination();
        ResumeMovement();
    }

    private void UpdateFollow()
    {
        if (formationLeader != null)
            MoveTo(formationLeader.TransformPoint(formationOffset));
    }

    private void UpdateDefend()
    {
        if (Vector3.Distance(transform.position, defendPosition) > arrivalDistance)
            MoveTo(defendPosition);
        else
            StopMovement();
    }

    private void UpdateAttack()
    {
        if (!IsValidAttackTarget(attackTarget))
        {
            IssueHold();
            return;
        }

        Vector3 origin = transform.position + Vector3.up * 1.3f;
        Vector3 targetPoint = attackTarget.position + Vector3.up;
        Vector3 delta = targetPoint - origin;
        float distance = delta.magnitude;

        bool canSeeTarget = HasLineOfSight(origin, targetPoint, distance);
        if (!canSeeTarget)
        {
            // Squad members use the same reserved-cover system as enemy AI.
            // Do not keep walking directly into an unseen threat; let the cover
            // controller own movement while it searches or travels to cover.
            if (coverController != null)
            {
                if (!coverController.HasCover && !coverController.SeekCover(attackTarget))
                    StopMovement();
            }
            else
            {
                StopMovement();
            }
            return;
        }

        if (coverController != null && coverController.HasCover)
            coverController.LeaveCover();

        if (distance > engagementRange)
        {
            // Each squad member receives a separate approach lane around the
            // target, reducing the tendency for Saqr and Barq to stack on one
            // another while closing in.
            MoveTo(attackTarget.TransformPoint(attackApproachOffset));
            return;
        }

        StopMovement();
        FaceTarget(delta);
        if (weapon != null && Time.time >= nextShotTime)
        {
            // Squad weapons must aim at the commanded target explicitly.
            // Fire() follows the weapon's local/camera aim direction, which can
            // diverge from the target when the soldier is moving or the muzzle
            // is offset. FireAt keeps squad orders deterministic.
            weapon.FireAt(targetPoint);
            nextShotTime = Time.time + fireInterval;
        }
    }

    private bool IsOperational()
    {
        return soldierHealth == null || (!soldierHealth.IsDead && !soldierHealth.IsDowned);
    }

    private bool IsValidAttackTarget(Transform candidate)
    {
        if (candidate == null) return false;

        TeamMember targetTeam = candidate.GetComponent<TeamMember>() ??
            candidate.GetComponentInParent<TeamMember>() ??
            candidate.GetComponentInChildren<TeamMember>(true);

        if (targetTeam != null && !targetTeam.isActive) return false;
        if (teamMember != null && targetTeam != null &&
            teamMember.IsFriendlyTo(targetTeam)) return false;

        SoldierHealth health = candidate.GetComponent<SoldierHealth>() ??
            candidate.GetComponentInParent<SoldierHealth>() ??
            candidate.GetComponentInChildren<SoldierHealth>(true);

        return health == null || (!health.IsDead && !health.IsDowned);
    }

    private bool HasLineOfSight(Vector3 origin, Vector3 targetPoint, float distance)
    {
        if (distance <= 0.01f) return true;
        Vector3 direction = (targetPoint - origin).normalized;
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, distance,
            lineOfSightMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        Transform ownRoot = transform.root;
        Transform targetRoot = attackTarget.root;
        foreach (RaycastHit hit in hits)
        {
            Transform hitTransform = hit.transform;
            if (hitTransform == ownRoot || hitTransform.IsChildOf(ownRoot))
                continue;

            if (hitTransform == targetRoot || hitTransform.IsChildOf(targetRoot) ||
                targetRoot.IsChildOf(hitTransform))
                return true;

            return false;
        }
        return true;
    }

    private void MoveTo(Vector3 destination)
    {
        if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
        {
            bool destinationChanged = !hasDestination ||
                (destination - lastDestination).sqrMagnitude >=
                destinationChangeThreshold * destinationChangeThreshold;

            if (destinationChanged || Time.time >= nextDestinationRefreshTime)
            {
                nextDestinationRefreshTime = Time.time + destinationRefreshInterval;

                // Formation offsets and moving targets can land outside the
                // baked NavMesh. Resolve a nearby navigable point and verify a
                // complete path before sending the agent there.
                bool hasNavDestination =
                    NavMesh.SamplePosition(destination, out NavMeshHit hit, 3f, navAgent.areaMask) &&
                    navAgent.CalculatePath(hit.position, cachedPath) &&
                    cachedPath.status == NavMeshPathStatus.PathComplete;

                if (hasNavDestination && navAgent.SetDestination(hit.position))
                {
                    navAgent.isStopped = false;
                    lastDestination = hit.position;
                    hasDestination = true;
                }
                else
                {
                    navAgent.isStopped = true;
                    navAgent.ResetPath();
                    hasDestination = false;
                }
            }
            return;
        }

        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= arrivalDistance) return;

        // The no-NavMesh fallback is planar ground movement. Keep the
        // companion's authored root height instead of interpolating toward
        // a leader's pivot height and making the soldier hover above terrain.
        Vector3 fallbackDestination = destination;
        fallbackDestination.y = transform.position.y;
        Vector3 nextPosition = Vector3.MoveTowards(transform.position,
            fallbackDestination, fallbackMoveSpeed * injurySpeedMultiplier * Time.deltaTime);
        Vector3 movementDelta = nextPosition - transform.position;
        if (characterController != null && characterController.enabled)
            characterController.Move(movementDelta);
        else
            transform.position = nextPosition;
        FaceTarget(flat);
    }

    private void StopMovement()
    {
        if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            navAgent.isStopped = true;
    }

    private void ResumeMovement()
    {
        if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            navAgent.isStopped = false;
    }

    private void InvalidateDestination()
    {
        hasDestination = false;
        nextDestinationRefreshTime = 0f;
    }

    private void FaceTarget(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(direction.normalized), 8f * Time.deltaTime);
    }

    private void OnDisable()
    {
        StopMovement();
        InvalidateDestination();
    }
}
