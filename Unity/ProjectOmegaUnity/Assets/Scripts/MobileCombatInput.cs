using UnityEngine;

public class MobileCombatInput : MonoBehaviour
{
    [Header("Connected systems")]
    public PlayerMovement playerMovement;
    public WeaponController weaponController;
    public ThirdPersonAimCamera aimCamera;

    public Vector2 MovementInput { get; private set; }
    public bool IsSprinting { get; private set; }

    // Connect these public methods to Unity UI Button and joystick events.
    public void SetMoveInput(Vector2 value)
    {
        MovementInput = Vector2.ClampMagnitude(value, 1f);
    }

    public void ClearMoveInput()
    {
        MovementInput = Vector2.zero;
    }

    public void SetSprint(bool value)
    {
        IsSprinting = value;
    }

    public void AimDown()
    {
        if (aimCamera != null) aimCamera.SetAiming(true);
    }

    public void AimUp()
    {
        if (aimCamera != null) aimCamera.SetAiming(false);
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
    }

    public void NextOpticPressed()
    {
        if (aimCamera != null) aimCamera.SelectNextOptic();
    }
}
