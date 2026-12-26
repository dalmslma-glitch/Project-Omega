using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class SoldierHealth : MonoBehaviour, IDamageable
{
    [Min(1f)] public float maxHealth = 100f;
    public UnityEvent onDamaged = new UnityEvent();
    public UnityEvent onDeath = new UnityEvent();

    public float CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(float amount, Vector3 hitPoint)
    {
        ApplyDamage(amount);
    }

    public void ApplyDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        onDamaged?.Invoke();

        if (CurrentHealth <= 0f)
        {
            IsDead = true;
            onDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }

    public void ResetHealth()
    {
        IsDead = false;
        CurrentHealth = maxHealth;
    }
}
