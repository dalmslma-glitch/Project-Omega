using UnityEngine;
using ProjectOmega;

/// <summary>
/// Bridges movement, weapon and health events to the character Animator.
/// References may live anywhere on the character hierarchy; camera references
/// can be assigned explicitly when the camera is outside that hierarchy.
/// </summary>
public class OmegaAnimationEventBridge : MonoBehaviour
{
    [SerializeField] private OmegaAnimationDriver animationDriver;
    [SerializeField] private ThirdPersonAimCamera aimCamera;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private SoldierHealth soldierHealth;
    [SerializeField] private OmegaWeaponFeedback weaponFeedback;

    private void Awake() => ResolveReferences();

    private void LateUpdate()
    {
        if (animationDriver == null) return;
        if (aimCamera != null) animationDriver.SetAiming(aimCamera.IsAiming);
        if (playerMovement != null) animationDriver.SetCrouching(playerMovement.IsCrouching);
    }

    private void OnEnable()
    {
        ResolveReferences();
        if (weaponController != null)
        {
            weaponController.onFire.AddListener(OnWeaponFired);
            weaponController.onReloadStarted.AddListener(OnReloadStarted);
        }
        if (playerMovement != null)
            playerMovement.onJump.AddListener(OnJumpPressed);
        if (soldierHealth != null)
        {
            soldierHealth.onDamaged.AddListener(OnSoldierDamaged);
            soldierHealth.onDowned.AddListener(OnSoldierDowned);
            soldierHealth.onRevived.AddListener(OnSoldierRevived);
            soldierHealth.onDeath.AddListener(OnSoldierDied);
        }
    }

    private void ResolveReferences()
    {
        if (animationDriver == null)
            animationDriver = GetComponentInChildren<OmegaAnimationDriver>(true);
        if (aimCamera == null)
            aimCamera = GetComponentInParent<ThirdPersonAimCamera>() ??
                        GetComponentInChildren<ThirdPersonAimCamera>(true);
        if (playerMovement == null)
            playerMovement = GetComponentInParent<PlayerMovement>() ??
                             GetComponentInChildren<PlayerMovement>(true);
        if (weaponController == null)
            weaponController = GetComponentInParent<WeaponController>() ??
                               GetComponentInChildren<WeaponController>(true);
        if (soldierHealth == null)
            soldierHealth = GetComponentInParent<SoldierHealth>() ??
                            GetComponentInChildren<SoldierHealth>(true);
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
        if (soldierHealth != null)
        {
            soldierHealth.onDamaged.RemoveListener(OnSoldierDamaged);
            soldierHealth.onDowned.RemoveListener(OnSoldierDowned);
            soldierHealth.onRevived.RemoveListener(OnSoldierRevived);
            soldierHealth.onDeath.RemoveListener(OnSoldierDied);
        }
    }

    public void OnWeaponFired()
    {
        if (animationDriver != null) animationDriver.PlayFire();
        if (weaponFeedback == null)
            weaponFeedback = GetComponentInChildren<OmegaWeaponFeedback>(true);
        if (weaponFeedback != null) weaponFeedback.PlayFire();
    }

    public void OnReloadStarted()
    {
        if (animationDriver != null) animationDriver.PlayReload();
        if (weaponFeedback == null)
            weaponFeedback = GetComponentInChildren<OmegaWeaponFeedback>(true);
        if (weaponFeedback != null) weaponFeedback.PlayReload();
    }
    public void OnJumpPressed() { if (animationDriver != null) animationDriver.PlayJump(); }
    public void OnSoldierDamaged() { if (animationDriver != null) animationDriver.PlayHit(); }
    public void OnSoldierDowned() { if (animationDriver != null) animationDriver.SetDowned(true); }

    public void OnSoldierRevived()
    {
        if (animationDriver == null) return;
        animationDriver.SetDowned(false);
        animationDriver.PlayRevive();
    }

    public void OnSoldierDied()
    {
        if (animationDriver == null) return;
        animationDriver.SetDowned(false);
        animationDriver.PlayDeath();
    }

    public void OnAimPressed() { if (animationDriver != null) animationDriver.SetAiming(true); }
    public void OnAimReleased() { if (animationDriver != null) animationDriver.SetAiming(false); }
    public void OnCrouchPressed() { if (animationDriver != null) animationDriver.SetCrouching(true); }
    public void OnCrouchReleased() { if (animationDriver != null) animationDriver.SetCrouching(false); }
    public void OnLobbyShowcaseEntered() { if (animationDriver != null) animationDriver.SetLobbyIdle(true); }
    public void OnGameplayEntered() { if (animationDriver != null) animationDriver.SetLobbyIdle(false); }

    public void SyncAimState()
    {
        if (animationDriver != null && aimCamera != null)
            animationDriver.SetAiming(aimCamera.IsAiming);
    }
}