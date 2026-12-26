using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Trigger pickup that restores health, field-kit charges or weapon ammunition.
/// Add a trigger collider and assign the matching supply values in the Inspector.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CombatSupplyPickup : MonoBehaviour
{
    public enum SupplyType { MedicalKit, Ammunition }

    [SerializeField] private SupplyType supplyType = SupplyType.MedicalKit;
    [SerializeField, Min(1)] private int supplyAmount = 1;
    [SerializeField] private bool destroyOnPickup = true;
    public UnityEvent onPickedUp = new UnityEvent();

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (supplyType == SupplyType.MedicalKit)
        {
            SoldierFieldMedic medic = other.GetComponentInParent<SoldierFieldMedic>();
            if (medic == null) return;
            medic.AddCharges(supplyAmount);
        }
        else
        {
            WeaponController weapon = other.GetComponentInChildren<WeaponController>();
            if (weapon == null) weapon = other.GetComponentInParent<WeaponController>();
            if (weapon == null) return;
            weapon.AddAmmo(supplyAmount);
        }

        onPickedUp?.Invoke();
        if (destroyOnPickup) Destroy(gameObject);
    }
}
