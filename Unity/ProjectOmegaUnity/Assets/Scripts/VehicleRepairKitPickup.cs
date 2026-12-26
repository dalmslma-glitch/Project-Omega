using UnityEngine;
using UnityEngine.Events;

/// <summary>Trigger pickup for field vehicle-repair kits.</summary>
[RequireComponent(typeof(Collider))]
public class VehicleRepairKitPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int kitAmount = 1;
    [SerializeField] private bool destroyOnPickup = true;
    public UnityEvent onPickedUp = new UnityEvent();

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        VehicleFieldRepair repair = other.GetComponentInParent<VehicleFieldRepair>();
        if (repair == null || !repair.HasRepairKitCapacity) return;
        repair.AddRepairKits(kitAmount);
        onPickedUp?.Invoke();
        if (destroyOnPickup) Destroy(gameObject);
    }
}
