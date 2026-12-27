using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Damage receiver for a dedicated head, torso, arm or leg hitbox.
/// Place the script and a trigger collider on the same child object.
/// </summary>
[DisallowMultipleComponent]
public class SoldierDamageZone : MonoBehaviour, IDamageable
{
    public enum BodyZone { Head, Torso, Arm, Leg }

    [SerializeField] private BodyZone bodyZone = BodyZone.Torso;
    [SerializeField, Min(0.05f)] private float damageMultiplier = 1f;
    [SerializeField] private SoldierHealth health;
    [SerializeField] private SoldierInjuryEffects injuryEffects;

    public UnityEvent<float> onZoneHit = new UnityEvent<float>();
    public BodyZone Zone => bodyZone;
    public float DamageMultiplier => damageMultiplier;
    public SoldierHealth Health => health;

    private void Awake()
    {
        if (health == null) health = GetComponentInParent<SoldierHealth>();
        if (injuryEffects == null) injuryEffects = GetComponentInParent<SoldierInjuryEffects>();
        damageMultiplier = Mathf.Max(0.05f, damageMultiplier);
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        if (health == null || amount <= 0f || health.IsDead) return;

        float applied = amount * damageMultiplier;
        onZoneHit?.Invoke(applied);
        if (injuryEffects != null)
            injuryEffects.ApplyZoneDamage(bodyZone, applied);
        health.ApplyDamage(applied);
    }

    public void SetBodyZone(BodyZone zone) => bodyZone = zone;

    public void SetDamageMultiplier(float multiplier)
    {
        damageMultiplier = Mathf.Max(0.05f, multiplier);
    }
}
