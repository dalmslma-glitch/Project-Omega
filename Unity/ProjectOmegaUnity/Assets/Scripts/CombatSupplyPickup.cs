using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Trigger pickup for medical kits, ammunition, smoke charges and vehicle repair kits.
/// Add a trigger collider and assign the matching supply type and amount.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CombatSupplyPickup : MonoBehaviour
{
    public enum SupplyType { MedicalKit, Ammunition, SmokeCharges, VehicleRepairKits }

    [SerializeField] private SupplyType supplyType = SupplyType.MedicalKit;
    [SerializeField, Min(1)] private int supplyAmount = 1;
    [SerializeField] private bool destroyOnPickup = true;
    public UnityEvent onPickedUp = new UnityEvent();

    private bool consumed;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (consumed) return;
        bool accepted = false;

        switch (supplyType)
        {
            case SupplyType.MedicalKit:
            {
                SoldierFieldMedic medic = other.GetComponentInParent<SoldierFieldMedic>();
                if (medic != null)
                    accepted = medic.AddCharges(supplyAmount);
                break;
            }
            case SupplyType.Ammunition:
            {
                WeaponController weapon = other.GetComponentInChildren<WeaponController>();
                if (weapon == null) weapon = other.GetComponentInParent<WeaponController>();
                if (weapon != null)
                {
                    int before = weapon.ReserveAmmo;
                    weapon.AddAmmo(supplyAmount);
                    accepted = weapon.ReserveAmmo > before;
                }
                break;
            }
            case SupplyType.SmokeCharges:
            {
                SmokeGrenadeThrower thrower = other.GetComponentInParent<SmokeGrenadeThrower>();
                if (thrower != null)
                {
                    int before = thrower.Charges;
                    thrower.AddCharges(supplyAmount);
                    accepted = thrower.Charges > before;
                }
                break;
            }
            case SupplyType.VehicleRepairKits:
            {
                VehicleFieldRepair repair = other.GetComponentInParent<VehicleFieldRepair>();
                if (repair != null)
                {
                    int before = repair.RepairKits;
                    repair.AddRepairKits(supplyAmount);
                    accepted = repair.RepairKits > before;
                }
                break;
            }
        }

        if (!accepted) return;
        consumed = true;
        onPickedUp?.Invoke();
        if (destroyOnPickup) Destroy(gameObject);
    }
}