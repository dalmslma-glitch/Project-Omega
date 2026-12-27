using UnityEngine;
using UnityEngine.Events;

/// <summary>Limited-use field medical kit with self and nearby ally treatment.</summary>
public class SoldierFieldMedic : MonoBehaviour
{
    [Header("Medical supplies")]
    [SerializeField, Min(0)] private int charges = 2;
    [SerializeField, Min(1)] private int maximumCharges = 4;
    [SerializeField, Min(1f)] private float healAmount = 45f;
    [SerializeField, Min(1f)] private float reviveHealth = 40f;
    [SerializeField, Min(0.5f)] private float treatmentRange = 2.4f;
    [SerializeField] private LayerMask soldierLayers = ~0;
    [SerializeField] private SoldierHealth ownerHealth;
    [SerializeField] private TeamMember ownerTeam;

    public UnityEvent<int> onChargesChanged = new UnityEvent<int>();
    public UnityEvent onTreatmentUsed = new UnityEvent();
    public UnityEvent onReviveUsed = new UnityEvent();
    public UnityEvent onNoSupplies = new UnityEvent();

    public int Charges => charges;

    private void Awake()
    {
        if (ownerHealth == null)
            ownerHealth = GetComponent<SoldierHealth>() ??
                GetComponentInChildren<SoldierHealth>(true) ??
                GetComponentInParent<SoldierHealth>();
        if (ownerTeam == null)
            ownerTeam = GetComponent<TeamMember>() ??
                GetComponentInChildren<TeamMember>(true) ??
                GetComponentInParent<TeamMember>();
        maximumCharges = Mathf.Max(1, maximumCharges);
        charges = Mathf.Clamp(charges, 0, maximumCharges);
    }

    public void UseOnSelf()
    {
        if (!CanProvideAid() || ownerHealth == null)
            return;
        if (ownerHealth.CurrentHealth >= ownerHealth.maxHealth) return;
        if (!ConsumeCharge()) return;

        ownerHealth.Heal(healAmount);
        onTreatmentUsed?.Invoke();
    }

    public void TreatNearestAlly()
    {
        if (!CanProvideAid() || !ConsumeAvailableCheck()) return;
        SoldierHealth target = FindNearestTreatableAlly();
        if (target == null) return;
        if (!ConsumeCharge()) return;

        target.Heal(healAmount);
        onTreatmentUsed?.Invoke();
    }

    /// <summary>Revives the nearest downed teammate within treatment range.</summary>
    public bool ReviveNearestAlly()
    {
        if (!CanProvideAid() || !ConsumeAvailableCheck()) return false;
        SoldierHealth target = FindNearestDownedAlly();
        if (target == null) return false;
        // Spend the kit only after the health component confirms the revive.
        if (!target.Revive(reviveHealth)) return false;
        if (!ConsumeCharge()) return false;
        onReviveUsed?.Invoke();
        return true;
    }

    private SoldierHealth FindNearestDownedAlly()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, treatmentRange,
            soldierLayers, QueryTriggerInteraction.Ignore);
        SoldierHealth best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider candidate in nearby)
        {
            SoldierHealth health = candidate.GetComponentInParent<SoldierHealth>();
            if (health == null || health == ownerHealth || health.IsDead || !health.IsDowned)
                continue;

            TeamMember team = health.GetComponentInParent<TeamMember>();
            if (ownerTeam == null || team == null || !ownerTeam.IsFriendlyTo(team))
                continue;

            float distance = (health.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = health;
            }
        }
        return best;
    }

    private SoldierHealth FindNearestTreatableAlly()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, treatmentRange,
            soldierLayers, QueryTriggerInteraction.Ignore);
        SoldierHealth best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider candidate in nearby)
        {
            SoldierHealth health = candidate.GetComponentInParent<SoldierHealth>();
            if (health == null || health == ownerHealth || health.IsDead || health.IsDowned ||
                health.CurrentHealth >= health.maxHealth)
                continue;

            TeamMember team = health.GetComponentInParent<TeamMember>();
            // Never treat an unknown-team target as an ally; missing team wiring
            // must fail closed rather than allowing medical support on hostiles.
            if (ownerTeam == null || team == null || !ownerTeam.IsFriendlyTo(team))
                continue;

            float distance = (health.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = health;
            }
        }
        return best;
    }

    private bool CanProvideAid()
    {
        // A dead or incapacitated medic cannot perform field treatment.
        return isActiveAndEnabled &&
            (ownerHealth == null || (!ownerHealth.IsDead && !ownerHealth.IsDowned));
    }

    private bool ConsumeAvailableCheck()
    {
        if (charges > 0) return true;
        onNoSupplies?.Invoke();
        return false;
    }

    private bool ConsumeCharge()
    {
        if (charges <= 0)
        {
            onNoSupplies?.Invoke();
            return false;
        }
        charges--;
        onChargesChanged?.Invoke(charges);
        return true;
    }

    public bool AddCharges(int amount)
    {
        if (amount <= 0 || charges >= maximumCharges) return false;
        int previous = charges;
        charges = Mathf.Min(maximumCharges, charges + amount);
        if (charges == previous) return false;
        onChargesChanged?.Invoke(charges);
        return true;
    }
}
