using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class SoldierHealth : MonoBehaviour, IDamageable
{
    [Min(1f)] public float maxHealth = 100f;
    [Range(1f, 99f)] public float downedThreshold = 25f;
    public UnityEvent onDamaged = new UnityEvent();
    public UnityEvent onDowned = new UnityEvent();
    public UnityEvent onRevived = new UnityEvent();
    public UnityEvent onDeath = new UnityEvent();
    public UnityEvent<float> onHealthChanged = new UnityEvent<float>();

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsDowned { get; private set; }

    private void Awake()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        CurrentHealth = maxHealth;
        onHealthChanged?.Invoke(CurrentHealth);
    }

    public void TakeDamage(float amount, Vector3 hitPoint) => ApplyDamage(amount);

    public void ApplyDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        // A downed soldier can still be eliminated, but cannot be downed twice.
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        onDamaged?.Invoke();
        onHealthChanged?.Invoke(CurrentHealth);

        if (CurrentHealth <= 0f)
        {
            Die();
            return;
        }

        if (!IsDowned && CurrentHealth <= downedThreshold)
        {
            IsDowned = true;
            onDowned?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || IsDowned || amount <= 0f) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        onHealthChanged?.Invoke(CurrentHealth);
    }

    public bool Revive(float healthAmount = 40f)
    {
        if (IsDead || !IsDowned) return false;
        IsDowned = false;
        CurrentHealth = Mathf.Clamp(healthAmount, 1f, maxHealth);
        onHealthChanged?.Invoke(CurrentHealth);
        onRevived?.Invoke();
        return true;
    }

    public void ResetHealth()
    {
        IsDead = false;
        IsDowned = false;
        CurrentHealth = maxHealth;
        onHealthChanged?.Invoke(CurrentHealth);
    }

    private void Die()
    {
        if (IsDead) return;
        IsDead = true;
        IsDowned = false;
        onDeath?.Invoke();
    }
}
