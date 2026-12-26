using UnityEngine;

/// <summary>
/// Basic tank turret and cannon foundation. Assign separate yaw and barrel-pitch pivots.
/// The projectile prefab must contain RocketProjectile.
/// </summary>
public class TankTurretController : MonoBehaviour
{
    [Header("Turret")]
    [SerializeField] private Transform turretYawPivot;
    [SerializeField] private Transform barrelPitchPivot;
    [SerializeField] private float yawSpeed = 90f;
    [SerializeField] private float pitchSpeed = 65f;
    [SerializeField] private float minimumPitch = -8f;
    [SerializeField] private float maximumPitch = 22f;

    [Header("Cannon")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private RocketProjectile projectilePrefab;
    [SerializeField, Min(0.1f)] private float reloadSeconds = 2.5f;

    private Vector2 aimInput;
    private float pitch;
    private float nextFireTime;
    private Quaternion barrelBaseRotation;

    private void Awake()
    {
        if (barrelPitchPivot != null)
        {
            barrelBaseRotation = barrelPitchPivot.localRotation;
            pitch = NormalizeAngle(barrelPitchPivot.localEulerAngles.x);
        }
    }

    /// <summary>Supply normalized look-stick or touch-drag input.</summary>
    public void SetAimInput(Vector2 input)
    {
        aimInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void ClearAimInput() => aimInput = Vector2.zero;

    private void Update()
    {
        if (turretYawPivot != null)
            turretYawPivot.Rotate(Vector3.up, aimInput.x * yawSpeed * Time.deltaTime, Space.World);

        if (barrelPitchPivot != null)
        {
            pitch = Mathf.Clamp(pitch - aimInput.y * pitchSpeed * Time.deltaTime,
                minimumPitch, maximumPitch);
            barrelPitchPivot.localRotation = barrelBaseRotation * Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    public bool Fire()
    {
        if (projectilePrefab == null || muzzle == null || Time.time < nextFireTime)
            return false;

        RocketProjectile projectile = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        projectile.SetOwner(transform.root);
        nextFireTime = Time.time + Mathf.Max(0.1f, reloadSeconds);
        return true;
    }

    private static float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    private void OnDisable() => ClearAimInput();
}
