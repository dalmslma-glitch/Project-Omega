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

    private bool controlsEnabled = true;

    private bool CanAcceptInput => isActiveAndEnabled && controlsEnabled;

    private void OnEnable()
    {
        // A disabled bridge must never leave the aircraft weapon bay locked
        // after the vehicle UI is re-enabled.
        if (aircraftWeaponBay != null)
            aircraftWeaponBay.SetControlsEnabled(controlsEnabled);
    }

    public void FirePrimary()
    {
        if (!CanAcceptInput) return;
        if (primaryWeapon != null && primaryWeapon.isActiveAndEnabled)
            primaryWeapon.Fire();
    }

    public void FireSecondary()
    {
        if (!CanAcceptInput) return;

        if (aircraftWeaponBay != null && aircraftWeaponBay.isActiveAndEnabled)
            aircraftWeaponBay.FireMissile();
        else if (tankCannon != null && tankCannon.isActiveAndEnabled)
            tankCannon.Fire();
    }

    public void ReloadPrimary()
    {
        if (!CanAcceptInput) return;
        if (primaryWeapon != null && primaryWeapon.isActiveAndEnabled)
            primaryWeapon.Reload();
    }

    public void SetTurretAim(Vector2 normalizedInput)
    {
        if (!CanAcceptInput) return;
        if (tankCannon != null && tankCannon.isActiveAndEnabled)
            tankCannon.SetAimInput(normalizedInput);
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled) ClearTurretAim();

        if (aircraftWeaponBay != null)
            aircraftWeaponBay.SetControlsEnabled(enabled);
    }

    public void ClearTurretAim()
    {
        if (tankCannon != null)
            tankCannon.ClearAimInput();
    }

    private void OnDisable()
    {
        // Release held turret input and lock the weapon bay whenever this
        // bridge is disabled (for example, when leaving a vehicle seat).
        ClearTurretAim();
        if (aircraftWeaponBay != null)
            aircraftWeaponBay.SetControlsEnabled(false);
    }
}
