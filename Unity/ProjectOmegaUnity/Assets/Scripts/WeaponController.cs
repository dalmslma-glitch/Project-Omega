using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Configurable first-pass hitscan weapon. Assign a camera or aim transform,
/// muzzle point, and optional projectile prefab in the Inspector.
/// </summary>
public class WeaponController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform aimOrigin;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Camera aimCamera;
    [SerializeField] private RocketProjectile projectilePrefab;

    [Header("Weapon")]
    [SerializeField, Min(1f)] private float range = 180f;
    [SerializeField, Min(0f)] private float damage = 25f;
    [SerializeField, Min(0.01f)] private float shotsPerSecond = 6f;
    [SerializeField, Min(1)] private int magazineSize = 30;
    [SerializeField, Min(0f)] private float reloadSeconds = 1.6f;
    [SerializeField] private LayerMask hitLayers = ~0;
    [SerializeField] private bool useProjectile;

    [Header("Events")]
    public UnityEvent onFire = new UnityEvent();
    public UnityEvent onReloadStarted = new UnityEvent();
    public UnityEvent onReloadFinished = new UnityEvent();
    public UnityEvent<float> onAmmoChanged = new UnityEvent<float>();

    private int ammo;
    private float nextShotTime;
    private bool reloading;

    public int CurrentAmmo => ammo;
    public bool IsReloading => reloading;

    private void Awake()
    {
        ammo = magazineSize;
        onAmmoChanged?.Invoke(ammo);
    }

    /// <summary>Call from the input system or UI fire button.</summary>
    public void Fire()
    {
        if (reloading || Time.time < nextShotTime) return;
        if (ammo <= 0)
        {
            Reload();
            return;
        }

        nextShotTime = Time.time + 1f / shotsPerSecond;
        ammo--;
        onAmmoChanged?.Invoke(ammo);

        Vector3 origin = aimOrigin != null ? aimOrigin.position : transform.position;
        Vector3 direction = aimOrigin != null ? aimOrigin.forward : transform.forward;

        if (aimCamera != null)
        {
            Ray cameraRay = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(cameraRay, out RaycastHit cameraHit, range, hitLayers))
                direction = (cameraHit.point - (muzzle != null ? muzzle.position : origin)).normalized;
            else
                direction = cameraRay.direction;
        }

        if (useProjectile && projectilePrefab != null && muzzle != null)
        {
            RocketProjectile rocket = Instantiate(
                projectilePrefab, muzzle.position, Quaternion.LookRotation(direction));
            rocket.SetOwner(transform.root);
        }
        else if (Physics.Raycast(origin, direction, out RaycastHit hit, range, hitLayers))
        {
            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null)
                target.TakeDamage(damage, hit.point);
        }

        onFire?.Invoke();
    }

    public void Reload()
    {
        if (reloading || ammo >= magazineSize) return;
        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        reloading = true;
        onReloadStarted?.Invoke();
        yield return new WaitForSeconds(reloadSeconds);
        ammo = magazineSize;
        reloading = false;
        onAmmoChanged?.Invoke(ammo);
        onReloadFinished?.Invoke();
    }
}
