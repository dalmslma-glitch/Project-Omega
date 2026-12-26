using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using ProjectOmega;

/// <summary>
/// Repairs the nearest damaged vehicle after a stationary interaction.
/// The target must remain within interaction range until the repair completes.
/// </summary>
public class VehicleFieldRepair : MonoBehaviour
{
    [SerializeField, Min(0.5f)] private float interactionRadius = 4f;
    [SerializeField, Min(1f)] private float repairAmount = 180f;
    [SerializeField, Min(0.1f)] private float repairDuration = 2.5f;
    [SerializeField, Min(0)] private int startingRepairKits = 2;
    [SerializeField, Min(0)] private int maximumRepairKits = 4;
    [SerializeField] private LayerMask vehicleLayers = ~0;

    public UnityEvent onRepairStarted = new UnityEvent();
    public UnityEvent onRepairCancelled = new UnityEvent();
    public UnityEvent onRepairCompleted = new UnityEvent();
    public UnityEvent<int> onKitsChanged = new UnityEvent<int>();

    private int kits;
    private Coroutine repairRoutine;
    private VehicleHealth repairTarget;

    public int RepairKits => kits;
    public bool HasRepairKitCapacity => kits < maximumRepairKits;
    public bool IsRepairing => repairRoutine != null;

    private void Awake()
    {
        maximumRepairKits = Mathf.Max(0, maximumRepairKits);
        kits = Mathf.Clamp(startingRepairKits, 0, maximumRepairKits);
        onKitsChanged?.Invoke(kits);
    }

    public bool RepairNearestVehicle()
    {
        if (!isActiveAndEnabled || repairRoutine != null || kits <= 0) return false;
        VehicleHealth target = FindNearestDamagedVehicle();
        if (target == null) return false;
        repairTarget = target;
        repairRoutine = StartCoroutine(RepairRoutine());
        return true;
    }

    public void CancelRepair()
    {
        if (repairRoutine == null) return;
        StopCoroutine(repairRoutine);
        repairRoutine = null;
        repairTarget = null;
        onRepairCancelled?.Invoke();
    }

    public void AddRepairKits(int amount)
    {
        if (amount <= 0) return;
        int previous = kits;
        kits = Mathf.Min(maximumRepairKits, kits + amount);
        if (kits != previous) onKitsChanged?.Invoke(kits);
    }

    private VehicleHealth FindNearestDamagedVehicle()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, interactionRadius,
            vehicleLayers, QueryTriggerInteraction.Ignore);
        VehicleHealth best = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            VehicleHealth candidate = hit.GetComponentInParent<VehicleHealth>();
            if (candidate == null || candidate.NormalizedHealth >= 0.999f) continue;
            float distance = (candidate.transform.position - transform.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                best = candidate;
                bestDistance = distance;
            }
        }
        return best;
    }

    private IEnumerator RepairRoutine()
    {
        onRepairStarted?.Invoke();
        float elapsed = 0f;
        Vector3 startPosition = transform.position;

        while (elapsed < repairDuration)
        {
            if (repairTarget == null ||
                Vector3.Distance(transform.position, startPosition) > 1.25f ||
                Vector3.Distance(transform.position, repairTarget.transform.position) > interactionRadius ||
                repairTarget.NormalizedHealth >= 0.999f)
            {
                repairRoutine = null;
                repairTarget = null;
                onRepairCancelled?.Invoke();
                yield break;
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (repairTarget != null && kits > 0 &&
            Vector3.Distance(transform.position, startPosition) <= 1.25f &&
            Vector3.Distance(transform.position, repairTarget.transform.position) <= interactionRadius)
        {
            float previousHealth = repairTarget.CurrentHealth;
            repairTarget.Repair(repairAmount);

            // A kit is consumed only if this interaction actually restored health.
            if (repairTarget.CurrentHealth > previousHealth)
            {
                kits--;
                onKitsChanged?.Invoke(kits);
                onRepairCompleted?.Invoke();
            }
            else
            {
                onRepairCancelled?.Invoke();
            }
        }
        else
        {
            onRepairCancelled?.Invoke();
        }

        repairRoutine = null;
        repairTarget = null;
    }

    private void OnDisable() => CancelRepair();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}