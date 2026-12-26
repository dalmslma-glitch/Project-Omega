using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Multi-pylon missile launcher for aircraft and helicopters.
/// Assign one or more muzzle transforms and a RocketProjectile prefab.
/// </summary>
public class AircraftWeaponBay : MonoBehaviour
{
    [Header("Missiles")]
    [SerializeField] private RocketProjectile missilePrefab;
    [SerializeField] private Transform[] missileMuzzles = new Transform[0];
    [SerializeField, Min(1)] private int startingMissiles = 8;
    [SerializeField, Min(0.1f)] private float launchInterval = 0.65f;
    [SerializeField] private bool cycleMuzzles = true;

    [Header("Events")]
    public UnityEvent onMissileLaunched = new UnityEvent();
    public UnityEvent<int> onAmmoChanged = new UnityEvent<int>();
    public UnityEvent onEmpty = new UnityEvent();

    private int missilesRemaining;
    private int nextMuzzleIndex;
    private float nextLaunchTime;
    private bool controlsEnabled = true;

    public int MissilesRemaining => missilesRemaining;
    public bool HasMissiles => missilesRemaining > 0;

    private void Awake()
    {
        missilesRemaining = Mathf.Max(0, startingMissiles);
        onAmmoChanged?.Invoke(missilesRemaining);
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
    }

    /// <summary>Call from a secondary-fire mobile button.</summary>
    public bool FireMissile()
    {
        if (!isActiveAndEnabled || !controlsEnabled) return false;

        if (missilePrefab == null || missileMuzzles == null ||
            missileMuzzles.Length == 0 || missilesRemaining <= 0 ||
            Time.time < nextLaunchTime)
        {
            if (missilesRemaining <= 0) onEmpty?.Invoke();
            return false;
        }

        int attempts = missileMuzzles.Length;
        Transform muzzle = null;
        while (attempts-- > 0)
        {
            int index = cycleMuzzles ? nextMuzzleIndex : 0;
            nextMuzzleIndex = cycleMuzzles ? (nextMuzzleIndex + 1) % missileMuzzles.Length : 0;
            if (missileMuzzles[index] != null)
            {
                muzzle = missileMuzzles[index];
                break;
            }
        }

        if (muzzle == null) return false;

        RocketProjectile missile = Instantiate(missilePrefab, muzzle.position, muzzle.rotation);
        missile.SetOwner(transform.root);

        missilesRemaining--;
        nextLaunchTime = Time.time + Mathf.Max(0.1f, launchInterval);
        onAmmoChanged?.Invoke(missilesRemaining);
        onMissileLaunched?.Invoke();
        if (missilesRemaining == 0) onEmpty?.Invoke();
        return true;
    }

    /// <summary>Use only at a configured rearm station or mission checkpoint.</summary>
    public void Rearm()
    {
        missilesRemaining = Mathf.Max(0, startingMissiles);
        nextLaunchTime = 0f;
        nextMuzzleIndex = 0;
        onAmmoChanged?.Invoke(missilesRemaining);
    }
}
