using UnityEngine;

/// <summary>
/// Single touch-control bridge for mounted vehicle weapons.
/// Connect UI buttons to the public methods; use SetTurretAim for a drag/look pad.
/// </summary>
public class VehicleCombatInput : MonoBehaviour
{
    [SerializeField] private WeaponController primaryWeapon;
    [SerializeField] private TankTurretController tankCannon;
    [SerializeField] private AircraftWeaponBay aircraftWeaponBay;

    public void FirePrimary()
    {
        if (primaryWeapon != null) primaryWeapon.Fire();
    }

    public void FireSecondary()
    {
        if (aircraftWeaponBay != null)
            aircraftWeaponBay.FireMissile();
        else if (tankCannon != null)
            tankCannon.Fire();
    }

    public void ReloadPrimary()
    {
        if (primaryWeapon != null) primaryWeapon.Reload();
    }

    public void SetTurretAim(Vector2 normalizedInput)
    {
        if (tankCannon != null) tankCannon.SetAimInput(normalizedInput);
    }

    public void ClearTurretAim()
    {
        if (tankCannon != null) tankCannon.ClearAimInput();
    }

    private void OnDisable() => ClearTurretAim();
}
