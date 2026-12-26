using UnityEngine;
using ProjectOmega;

public class MobileCombatInput : MonoBehaviour
{
    private bool fireHeld;
    [Header("Connected systems")]
    public PlayerMovement playerMovement;
    public WeaponController weaponController;
    public WeaponInventory weaponInventory;
    public ThirdPersonAimCamera aimCamera;
    public OmegaAnimationEventBridge animationBridge;
    public SoldierReviveInteractor reviveInteractor;
    public SoldierFieldMedic fieldMedic;
    public SmokeGrenadeThrower smokeGrenadeThrower;
    public VehicleFieldRepair vehicleFieldRepair;

    public void SetMoveInput(Vector2 value)
    {
        if (playerMovement != null) playerMovement.SetMoveInput(value);
    }

    public void ClearMoveInput()
    {
        if (playerMovement != null) playerMovement.SetMoveInput(Vector2.zero);
    }

    public void SetSprint(bool value)
    {
        if (playerMovement != null) playerMovement.SetSprint(value);
    }

    public void AimDown()
    {
        if (aimCamera != null) aimCamera.SetAiming(true);
        if (animationBridge != null) animationBridge.OnAimPressed();
    }

    public void AimUp()
    {
        if (aimCamera != null) aimCamera.SetAiming(false);
        if (animationBridge != null) animationBridge.OnAimReleased();
    }

    private void Start()
    {
        if (weaponInventory != null && weaponInventory.CurrentWeapon != null)
            weaponController = weaponInventory.CurrentWeapon;
    }

    public void NextWeaponPressed()
    {
        if (weaponInventory == null) return;
        weaponInventory.SelectNext();
        weaponController = weaponInventory.CurrentWeapon;
    }

    public void PreviousWeaponPressed()
    {
        if (weaponInventory == null) return;
        weaponInventory.SelectPrevious();
        weaponController = weaponInventory.CurrentWeapon;
    }

    public void SelectWeaponSlot(int slot)
    {
        if (weaponInventory == null) return;
        weaponInventory.SelectSlot(slot);
        weaponController = weaponInventory.CurrentWeapon;
    }

    public void FirePressed()
    {
        if (weaponController != null) weaponController.Fire();
    }

    /// <summary>Use PointerDown/PointerUp for automatic weapons.</summary>
    public void FireDown() => fireHeld = true;

    public void FireUp() => fireHeld = false;

    private void Update()
    {
        if (fireHeld && weaponController != null)
            weaponController.Fire();
    }

    private void OnDisable() => fireHeld = false;

    public void ReloadPressed()
    {
        if (weaponController != null) weaponController.Reload();
    }

    public void JumpPressed()
    {
        if (playerMovement != null) playerMovement.Jump();
    }

    public void CrouchDown()
    {
        if (playerMovement != null) playerMovement.SetCrouch(true);
        if (animationBridge != null) animationBridge.OnCrouchPressed();
    }

    public void CrouchUp()
    {
        if (playerMovement != null) playerMovement.SetCrouch(false);
        if (animationBridge != null) animationBridge.OnCrouchReleased();
    }

    public void NextOpticPressed()
    {
        if (aimCamera != null) aimCamera.SelectNextOptic();
    }

    public void RevivePressed()
    {
        if (reviveInteractor != null) reviveInteractor.RevivePressed();
    }

    public void CancelRevive()
    {
        if (reviveInteractor != null) reviveInteractor.CancelRevive();
    }

    public void UseMedicalKit()
    {
        if (fieldMedic != null) fieldMedic.UseOnSelf();
    }

    public void HealNearestAlly()
    {
        if (fieldMedic != null) fieldMedic.TreatNearestAlly();
    }

    public void ThrowSmokeGrenadePressed()
    {
        if (smokeGrenadeThrower != null) smokeGrenadeThrower.Throw();
    }

    public void RepairVehiclePressed()
    {
        if (vehicleFieldRepair != null) vehicleFieldRepair.RepairNearestVehicle();
    }

    public void CancelVehicleRepair()
    {
        if (vehicleFieldRepair != null) vehicleFieldRepair.CancelRepair();
    }
}