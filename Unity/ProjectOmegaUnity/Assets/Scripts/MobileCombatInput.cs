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

    private void Awake()\n    {\n        if (weaponInventory != null && weaponInventory.CurrentWeapon != null)\n            weaponController = weaponInventory.CurrentWeapon;\n    }\n\n    public void NextWeaponPressed()\n    {\n        if (weaponInventory == null) return;\n        weaponInventory.SelectNext();\n        weaponController = weaponInventory.CurrentWeapon;\n    }\n\n    public void PreviousWeaponPressed()\n    {\n        if (weaponInventory == null) return;\n        weaponInventory.SelectPrevious();\n        weaponController = weaponInventory.CurrentWeapon;\n    }\n\n    public void SelectWeaponSlot(int slot)\n    {\n        if (weaponInventory == null) return;\n        weaponInventory.SelectSlot(slot);\n        weaponController = weaponInventory.CurrentWeapon;\n    }\n\n    public void FirePressed()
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
}