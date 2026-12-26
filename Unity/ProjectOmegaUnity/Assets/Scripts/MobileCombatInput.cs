using UnityEngine;
using ProjectOmega;

public class MobileCombatInput : MonoBehaviour
{
    [Header("Connected systems")]
    public PlayerMovement playerMovement;
    public WeaponController weaponController;
    public ThirdPersonAimCamera aimCamera;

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
