using UnityEngine;\nusing ProjectOmega;

/// <summary>
/// Connect this component to WeaponController UnityEvents and mobile UI events.
/// Methods are public and parameterless for Inspector wiring.
/// </summary>
public class OmegaAnimationEventBridge : MonoBehaviour
{
    [SerializeField] private OmegaAnimationDriver animationDriver;
    [SerializeField] private ThirdPersonAimCamera aimCamera;\n    [SerializeField] private PlayerMovement playerMovement;\n    [SerializeField] private WeaponController weaponController;

    private void Awake()
    {
        if (animationDriver == null)
            animationDriver = GetComponentInChildren<OmegaAnimationDriver>();
        if (aimCamera == null)
            aimCamera = GetComponentInParent<ThirdPersonAimCamera>();
    }

    private void OnEnable()\n    {\n        if (weaponController != null)\n        {\n            weaponController.onFire.AddListener(OnWeaponFired);\n            weaponController.onReloadStarted.AddListener(OnReloadStarted);\n        }\n        if (playerMovement != null)\n            playerMovement.onJump.AddListener(OnJumpPressed);\n    }\n\n    private void OnDisable()\n    {\n        if (weaponController != null)\n        {\n            weaponController.onFire.RemoveListener(OnWeaponFired);\n            weaponController.onReloadStarted.RemoveListener(OnReloadStarted);\n        }\n        if (playerMovement != null)\n            playerMovement.onJump.RemoveListener(OnJumpPressed);\n    }\n\n    public void OnWeaponFired()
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
