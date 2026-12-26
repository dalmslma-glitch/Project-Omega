using System.Collections;
using UnityEngine;
using UnityEngine.Events;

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
    [SerializeField, Min(0)] private int startingReserveAmmo = 90;
    [SerializeField, Min(0)] private int maxReserveAmmo = 180;
    [SerializeField, Min(0f)] private float reloadSeconds = 1.6f;
    [SerializeField] private LayerMask hitLayers = ~0;
    [SerializeField] private bool useProjectile;
    [SerializeField] private bool preventFriendlyFire = true;

    [Header("Events")]
    public UnityEvent onFire = new UnityEvent();
    public UnityEvent onReloadStarted = new UnityEvent();
    public UnityEvent onReloadFinished = new UnityEvent();
    public UnityEvent<float> onAmmoChanged = new UnityEvent<float>();
    public UnityEvent<int> onReserveAmmoChanged = new UnityEvent<int>();

    private int ammo;
    private int reserveAmmo;
    private float nextShotTime;
    private bool reloading;
    private TeamMember ownerTeam;

    public int CurrentAmmo => ammo;
    public int MagazineSize => magazineSize;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => reloading;

    private void Awake()
    {
        magazineSize = Mathf.Max(1, magazineSize);
        shotsPerSecond = Mathf.Max(0.01f, shotsPerSecond);
        maxReserveAmmo = Mathf.Max(0, maxReserveAmmo);
        startingReserveAmmo = Mathf.Max(0, startingReserveAmmo);
        reloadSeconds = Mathf.Max(0f, reloadSeconds);
        ammo = magazineSize;
        reserveAmmo = Mathf.Clamp(startingReserveAmmo, 0, maxReserveAmmo);
        ownerTeam = GetComponent<TeamMember>() ??
            GetComponentInChildren<TeamMember>(true) ??
            GetComponentInParent<TeamMember>();
        onAmmoChanged?.Invoke(ammo);
        onReserveAmmoChanged?.Invoke(reserveAmmo);
    }

    public void Fire() => FireInternal(null);

    /// <summary>Fire toward a world-space point; intended for AI-controlled soldiers.</summary>
    public void FireAt(Vector3 targetPosition) => FireInternal(targetPosition);

    private void FireInternal(Vector3? targetPosition)
    {
        if (!isActiveAndEnabled || reloading || Time.time < nextShotTime) return;
        if (ammo <= 0)
        {
            Reload();
            return;
        }

        Vector3 origin = aimOrigin != null ? aimOrigin.position : transform.position;
        Vector3 direction = aimOrigin != null ? aimOrigin.forward : transform.forward;

        if (targetPosition.HasValue)
        {
            Vector3 firingOrigin = muzzle != null ? muzzle.position : origin;
            direction = (targetPosition.Value - firingOrigin).normalized;
        }
        else if (aimCamera != null)
        {
            Ray cameraRay = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (TryGetAimPoint(cameraRay, out Vector3 point))
            {
                Vector3 firingOrigin = muzzle != null ? muzzle.position : origin;
                direction = (point - firingOrigin).normalized;
            }
            else direction = cameraRay.direction;
        }

        if (direction.sqrMagnitude < 0.001f) return;

        nextShotTime = Time.time + 1f / shotsPerSecond;
        ammo--;
        onAmmoChanged?.Invoke(ammo);

        if (useProjectile && projectilePrefab != null && muzzle != null)
        {
            RocketProjectile projectile = Instantiate(projectilePrefab, muzzle.position,
                Quaternion.LookRotation(direction));
            projectile.SetOwner(transform.root);
        }
        else
        {
            Vector3 shotOrigin = muzzle != null ? muzzle.position : origin;
            ApplyHitscan(shotOrigin, direction.normalized);
        }

        onFire?.Invoke();
    }

    private bool TryGetAimPoint(Ray ray, out Vector3 point)
    {
        RaycastHit[] hits = Physics.RaycastAll(ray, range, hitLayers,
            QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (IsOwnCollider(hit.collider)) continue;
            // Keep the reticle on the first friendly obstruction instead of
            // selecting an enemy behind a teammate that the weapon must not hit.
            point = hit.point;
            return true;
        }

        point = ray.origin + ray.direction * range;
        return false;
    }

    private void ApplyHitscan(Vector3 origin, Vector3 direction)
    {
        RaycastHit[] hits = Physics.RaycastAll(origin, direction, range,
            hitLayers, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (IsOwnCollider(hit.collider)) continue;

            // A teammate is a physical obstruction: never let a hitscan round
            // pass through an ally and damage an enemy standing behind them.
            if (preventFriendlyFire && IsFriendly(hit.collider))
                break;

            IDamageable target = hit.collider.GetComponentInParent<IDamageable>();
            if (target != null) target.TakeDamage(damage, hit.point);
            break; // The first valid obstruction stops a hitscan round.
        }
    }

    private bool IsOwnCollider(Collider candidate)
    {
        Transform hit = candidate.transform;
        Transform root = transform.root;
        return hit == root || hit.IsChildOf(root);
    }

    private bool IsFriendly(Collider candidate)
    {
        if (ownerTeam == null) return false;
        TeamMember targetTeam = candidate.GetComponentInParent<TeamMember>();
        return targetTeam != null && ownerTeam.IsFriendlyTo(targetTeam);
    }

    public void AddAmmo(int amount)
    {
        if (amount <= 0) return;
        int previous = reserveAmmo;
        reserveAmmo = Mathf.Min(maxReserveAmmo, reserveAmmo + amount);
        if (reserveAmmo != previous) onReserveAmmoChanged?.Invoke(reserveAmmo);
    }

    public void Reload()
    {
        if (!isActiveAndEnabled || reloading || ammo >= magazineSize || reserveAmmo <= 0) return;
        StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        reloading = true;
        onReloadStarted?.Invoke();
        yield return new WaitForSeconds(reloadSeconds);
        int needed = magazineSize - ammo;
        int transferred = Mathf.Min(needed, reserveAmmo);
        ammo += transferred;
        reserveAmmo -= transferred;
        reloading = false;
        onAmmoChanged?.Invoke(ammo);
        onReserveAmmoChanged?.Invoke(reserveAmmo);
        onReloadFinished?.Invoke();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        reloading = false;
    }
}