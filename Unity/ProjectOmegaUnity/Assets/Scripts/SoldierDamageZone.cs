using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Put on a hitbox child (head, torso, arms, legs) to scale incoming damage.
/// WeaponController finds this IDamageable before the root SoldierHealth.
/// </summary>
[DisallowMultipleComponent]
public class SoldierDamageZone : MonoBehaviour, IDamageable
{
    [SerializeField, Min(0.05f)] private float damageMultiplier = 1f;
    [SerializeField] private SoldierHealth health;
    public UnityEvent<float> onZoneHit = new UnityEvent<float>();

    public float DamageMultiplier => damageMultiplier;

    private void Awake()
    {
        if (health == null) health = GetComponentInParent<SoldierHealth>();
        damageMultiplier = Mathf.Max(0.05f, damageMultiplier);
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        if (health == null || amount <= 0f) return;
        float applied = amount * damageMultiplier;
        onZoneHit?.Invoke(applied);
        health.ApplyDamage(applied);
    }

    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = Mathf.Max(0.05f, multiplier);
    }
}
