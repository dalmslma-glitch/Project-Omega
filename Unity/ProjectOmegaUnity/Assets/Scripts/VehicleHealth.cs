using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    public class VehicleHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private float maximumHealth = 500f;
        [SerializeField] private UnityEvent onDisabled;
        public float CurrentHealth { get; private set; }
        public float NormalizedHealth => maximumHealth <= 0f ? 0f : CurrentHealth / maximumHealth;
        private bool disabled;

        private void Awake() => CurrentHealth = maximumHealth;

        public void TakeDamage(float amount, Vector3 hitPoint) => ApplyDamage(amount);

        public void ApplyDamage(float amount)
        {
            if (disabled || amount <= 0f) return;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth <= 0f)
            {
                disabled = true;
                onDisabled?.Invoke();
            }
        }

        public void Repair(float amount)
        {
            if (disabled || amount <= 0f) return;
            CurrentHealth = Mathf.Min(maximumHealth, CurrentHealth + amount);
        }
    }
}
