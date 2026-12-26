using UnityEngine;
using UnityEngine.AI;

[DisallowMultipleComponent]
public class SquadTacticalMember : MonoBehaviour
{
    public enum Order { Follow, Hold, Defend, Attack }

    [Header("Movement")]
    [SerializeField] private NavMeshAgent navAgent;
    [SerializeField, Min(0.1f)] private float fallbackMoveSpeed = 3.5f;
    [SerializeField, Min(0.1f)] private float arrivalDistance = 1.4f;
    [SerializeField] private Transform formationLeader;
    [SerializeField] private Vector3 formationOffset;

    [Header("Combat")]
    [SerializeField] private WeaponController weapon;
    [SerializeField] private TeamMember teamMember;
    [SerializeField, Min(1f)] private float engagementRange = 28f;
    [SerializeField, Min(0.1f)] private float fireInterval = 0.22f;
    [SerializeField] private LayerMask lineOfSightMask = ~0;

    private Order currentOrder = Order.Follow;
    private Transform attackTarget;
    private Vector3 defendPosition;
    private float nextShotTime;

    public Order CurrentOrder => currentOrder;
    public Transform AttackTarget => attackTarget;

    private void Awake()
    {
        if (navAgent == null) navAgent = GetComponent<NavMeshAgent>();
        if (weapon == null) weapon = GetComponentInChildren<WeaponController>();
        if (teamMember == null) teamMember = GetComponent<TeamMember>();
    }

    private void Update()
    {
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
        formationLeader = leader;
        formationOffset = offset;
        attackTarget = null;
        currentOrder = Order.Follow;
        ResumeMovement();
    }

    public void IssueHold()
    {
        attackTarget = null;
        currentOrder = Order.Hold;
        StopMovement();
    }

    public void IssueDefend(Vector3 position)
    {
        defendPosition = position;
        attackTarget = null;
        currentOrder = Order.Defend;
        MoveTo(defendPosition);
    }

    public void IssueAttack(Transform target)
    {
        if (target == null) return;
        attackTarget = target;
        currentOrder = Order.Attack;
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
        else StopMovement();
    }

    private void UpdateAttack()
    {
        if (attackTarget == null)
        {
            IssueHold();
            return;
        }

        TeamMember targetTeam = attackTarget.GetComponentInParent<TeamMember>();
        if (teamMember != null && targetTeam != null &&
            teamMember.IsFriendlyTo(targetTeam))
        {
            IssueHold();
            return;
        }

        Vector3 origin = transform.position + Vector3.up * 1.3f;
        Vector3 targetPoint = attackTarget.position + Vector3.up;
        Vector3 delta = targetPoint - origin;
        float distance = delta.magnitude;

        if (distance > engagementRange)
        {
            MoveTo(attackTarget.position);
            return;
        }

        if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
            navAgent.ResetPath();

        FaceTarget(delta);
        if (HasLineOfSight(origin, targetPoint, distance) &&
            weapon != null && Time.time >= nextShotTime)
        {
            weapon.Fire();
            nextShotTime = Time.time + fireInterval;
        }
    }

    private bool HasLineOfSight(Vector3 origin, Vector3 targetPoint, float distance)
    {
        if (distance <= 0.01f) return true;
        Vector3 direction = (targetPoint - origin).normalized;
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, distance,
            lineOfSightMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            Transform hitTransform = hit.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform))
                continue;
            return hitTransform == attackTarget || hitTransform.IsChildOf(attackTarget);
        }
        return true;
    }

    private void MoveTo(Vector3 destination)
    {
        if (navAgent != null && navAgent.enabled && navAgent.isOnNavMesh)
        {
            navAgent.isStopped = false;
            navAgent.SetDestination(destination);
            return;
        }

        Vector3 flat = destination - transform.position;
        flat.y = 0f;
        if (flat.magnitude <= arrivalDistance) return;
        transform.position = Vector3.MoveTowards(transform.position, destination,
            fallbackMoveSpeed * Time.deltaTime);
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

    private void FaceTarget(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(direction.normalized), 8f * Time.deltaTime);
    }

    private void OnDisable() => StopMovement();
}
