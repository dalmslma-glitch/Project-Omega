using UnityEngine;
using UnityEngine.Events;

/// <summary>Player-facing smoke utility with a limited charge count and cooldown.</summary>
public class SmokeGrenadeThrower : MonoBehaviour
{
    [SerializeField] private SmokeGrenadeProjectile grenadePrefab;
    [SerializeField] private Transform throwOrigin;
    [SerializeField] private Camera aimCamera;
    [SerializeField, Min(0)] private int startingCharges = 2;
    [SerializeField, Min(0)] private int maximumCharges = 4;
    [SerializeField, Min(0.1f)] private float cooldown = 1.2f;

    public UnityEvent<int> onChargesChanged = new UnityEvent<int>();
    private int charges;
    private float nextThrowTime;

    public int Charges => charges;

    private void Awake()
    {
        charges = Mathf.Clamp(startingCharges, 0, maximumCharges);
        onChargesChanged?.Invoke(charges);
    }

    public bool Throw()
    {
        if (!isActiveAndEnabled || grenadePrefab == null || charges <= 0 ||
            Time.time < nextThrowTime) return false;

        Transform origin = throwOrigin != null ? throwOrigin : transform;
        Vector3 direction = origin.forward;
        if (aimCamera != null)
        {
            Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            direction = ray.direction;
        }

        SmokeGrenadeProjectile grenade = Instantiate(grenadePrefab,
            origin.position + direction.normalized * 0.5f, Quaternion.LookRotation(direction));
        grenade.Launch(direction, transform.root);
        charges--;
        nextThrowTime = Time.time + cooldown;
        onChargesChanged?.Invoke(charges);
        return true;
    }

    public void AddCharges(int amount)
    {
        if (amount <= 0) return;
        int previous = charges;
        charges = Mathf.Min(maximumCharges, charges + amount);
        if (charges != previous) onChargesChanged?.Invoke(charges);
    }
}
