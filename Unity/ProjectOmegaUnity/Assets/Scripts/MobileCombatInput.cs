using UnityEngine;
using ProjectOmega;

public class MobileCombatInput : MonoBehaviour
{
    [Header("Connected systems")]
    public PlayerMovement playerMovement;
    public WeaponController weaponController;
    public ThirdPersonAimCamera aimCamera;
    public OmegaAnimationEventBridge animationBridge;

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

    public void FirePressed()
    {
        if (weaponController != null) weaponController.Fire();
    }

    public void ReloadPressed()
    {
        if (weaponController != null) weaponController.Reload();
    }

    public void JumpPressed()
    {
        if (playerMovement != null) playerMovement.Jump();
        if (animationBridge != null) animationBridge.OnJumpPressed();
    }

    public void CrouchDown()\n    {\n        if (playerMovement != null) playerMovement.SetCrouch(true);\n        if (animationBridge != null) animationBridge.OnCrouchPressed();\n    }\n\n    public void CrouchUp()\n    {\n        if (playerMovement != null) playerMovement.SetCrouch(false);\n        if (animationBridge != null) animationBridge.OnCrouchReleased();\n    }\n\n    public void NextOpticPressed()
    {
        if (aimCamera != null) aimCamera.SelectNextOptic();
    }
}
