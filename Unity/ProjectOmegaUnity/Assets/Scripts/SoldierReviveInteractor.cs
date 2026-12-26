using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Mobile-friendly revive action. Hook RevivePressed to a UI button.
/// The rescuer and target must share a TeamMember team id.
/// </summary>
public class SoldierReviveInteractor : MonoBehaviour
{
    [Header("Revive")]
    [SerializeField, Min(0.5f)] private float reviveRange = 2.5f;
    [SerializeField, Min(0.1f)] private float reviveDuration = 3.5f;
    [SerializeField, Range(1f, 100f)] private float revivedHealth = 40f;
    [SerializeField] private LayerMask targetLayers = ~0;
    [SerializeField] private TeamMember rescuerTeam;
    [SerializeField] private SoldierHealth rescuerHealth;

    [Header("Events")]
    public UnityEvent onReviveStarted = new UnityEvent();
    public UnityEvent onReviveCancelled = new UnityEvent();
    public UnityEvent onReviveCompleted = new UnityEvent();

    private Coroutine reviveRoutine;
    private SoldierHealth currentTarget;
    private float reviveStartTime;
    private bool rescuerWasDamaged;

    private void Awake()
    {
        if (rescuerTeam == null) rescuerTeam = GetComponentInParent<TeamMember>();
        if (rescuerHealth == null) rescuerHealth = GetComponentInParent<SoldierHealth>();
    }

    private void OnEnable()
    {
        if (rescuerHealth != null)
            rescuerHealth.onDamaged.AddListener(OnRescuerDamaged);
    }

    private void OnDisable()
    {
        if (rescuerHealth != null)
            rescuerHealth.onDamaged.RemoveListener(OnRescuerDamaged);
        CancelRevive();
    }

    /// <summary>Connect this method to the mobile Revive button.</summary>
    public void RevivePressed()
    {
        if (reviveRoutine != null) return;
        SoldierHealth target = FindNearestDownedAlly();
        if (target == null) return;

        currentTarget = target;
        rescuerWasDamaged = false;
        reviveStartTime = Time.time;
        onReviveStarted.Invoke();
        reviveRoutine = StartCoroutine(ReviveRoutine(target));
    }

    public void CancelRevive()
    {
        if (reviveRoutine == null) return;
        StopCoroutine(reviveRoutine);
        reviveRoutine = null;
        currentTarget = null;
        onReviveCancelled.Invoke();
    }

    private IEnumerator ReviveRoutine(SoldierHealth target)
    {
        while (Time.time - reviveStartTime < reviveDuration)
        {
            if (target == null || target.IsDead || !target.IsDowned ||
                rescuerWasDamaged ||
                Vector3.Distance(transform.position, target.transform.position) > reviveRange)
            {
                CancelRevive();
                yield break;
            }
            yield return null;
        }

        reviveRoutine = null;
        currentTarget = null;
        if (target != null && target.Revive(revivedHealth))
            onReviveCompleted.Invoke();
        else
            onReviveCancelled.Invoke();
    }

    private SoldierHealth FindNearestDownedAlly()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, reviveRange,
            targetLayers, QueryTriggerInteraction.Ignore);
        SoldierHealth nearest = null;
        float bestDistance = float.MaxValue;

        foreach (Collider candidate in nearby)
        {
            SoldierHealth health = candidate.GetComponentInParent<SoldierHealth>();
            if (health == null || health == rescuerHealth ||
                health.IsDead || !health.IsDowned)
                continue;

            TeamMember targetTeam = health.GetComponentInParent<TeamMember>();
            if (rescuerTeam != null &&
                (targetTeam == null || !rescuerTeam.IsFriendlyTo(targetTeam)))
                continue;

            float distance = (health.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = health;
            }
        }
        return nearest;
    }

    private void OnRescuerDamaged()
    {
        rescuerWasDamaged = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, reviveRange);
    }
}
