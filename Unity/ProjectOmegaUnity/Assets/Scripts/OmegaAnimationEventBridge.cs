using UnityEngine;
using ProjectOmega;

/// <summary>
/// Bridges actual movement and weapon events into the character Animator.
/// Assign references in the Inspector or place this on the player hierarchy.
/// </summary>
public class OmegaAnimationEventBridge : MonoBehaviour
{
    [SerializeField] private OmegaAnimationDriver animationDriver;
    [SerializeField] private ThirdPersonAimCamera aimCamera;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private WeaponController weaponController;

    private void Awake()
    {
        if (animationDriver == null)
            animationDriver = GetComponentInChildren<OmegaAnimationDriver>();
        if (aimCamera == null)
            aimCamera = GetComponentInParent<ThirdPersonAimCamera>();
        if (playerMovement == null)
            playerMovement = GetComponentInParent<PlayerMovement>();
        if (weaponController == null)
            weaponController = GetComponentInParent<WeaponController>();
    }

    private void OnEnable()
    {
        if (weaponController != null)
        {
            weaponController.onFire.AddListener(OnWeaponFired);
            weaponController.onReloadStarted.AddListener(OnReloadStarted);
        }
        if (playerMovement != null)
            playerMovement.onJump.AddListener(OnJumpPressed);
    }

    private void OnDisable()
    {
        if (weaponController != null)
        {
            weaponController.onFire.RemoveListener(OnWeaponFired);
            weaponController.onReloadStarted.RemoveListener(OnReloadStarted);
        }
        if (playerMovement != null)
            playerMovement.onJump.RemoveListener(OnJumpPressed);
    }

    public void OnWeaponFired()
    {
        if (animationDriver != null) animationDriver.PlayFire();
    }

    public void OnReloadStarted()
    {
        if (animationDriver != null) animationDriver.PlayReload();
    }

    public void OnJumpPressed()
    {
        if (animationDriver != null) animationDriver.PlayJump();
    }

    public void OnAimPressed()
    {
        if (animationDriver != null) animationDriver.SetAiming(true);
    }

    public void OnAimReleased()
    {
        if (animationDriver != null) animationDriver.SetAiming(false);
    }

    public void OnCrouchPressed()
    {
        if (animationDriver != null) animationDriver.SetCrouching(true);
    }

    public void OnCrouchReleased()
    {
        if (animationDriver != null) animationDriver.SetCrouching(false);
    }

    public void OnLobbyShowcaseEntered()
    {
        if (animationDriver != null) animationDriver.SetLobbyIdle(true);
    }

    public void OnGameplayEntered()
    {
        if (animationDriver != null) animationDriver.SetLobbyIdle(false);
    }

    public void SyncAimState()
    {
        if (animationDriver != null && aimCamera != null)
            animationDriver.SetAiming(aimCamera.IsAiming);
    }
}