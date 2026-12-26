using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    /// <summary>Health component for cars, trucks, APCs and tanks.</summary>
    public class VehicleHealth : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maximumHealth = 500f;
        [SerializeField] private UnityEvent onDamaged = new UnityEvent();
        [SerializeField] private UnityEvent onDisabled = new UnityEvent();
        [SerializeField] private UnityEvent<float, float> onHealthChanged =
            new UnityEvent<float, float>();
        [SerializeField] private UnityEvent<float> onRepaired = new UnityEvent<float>();

        public float CurrentHealth { get; private set; }
        public float MaximumHealth => maximumHealth;
        public float NormalizedHealth => maximumHealth <= 0f
            ? 0f : Mathf.Clamp01(CurrentHealth / maximumHealth);
        public bool IsDisabled { get; private set; }
        public UnityEvent DisabledEvent => onDisabled;
        public UnityEvent<float, float> HealthChangedEvent => onHealthChanged;
        public UnityEvent<float> RepairedEvent => onRepaired;

        private void Awake()
        {
            maximumHealth = Mathf.Max(1f, maximumHealth);
            CurrentHealth = maximumHealth;
            onHealthChanged?.Invoke(CurrentHealth, maximumHealth);
        }

        public void TakeDamage(float amount, Vector3 hitPoint) => ApplyDamage(amount);

        public void ApplyDamage(float amount)
        {
            if (IsDisabled || amount <= 0f) return;

            float previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth < previousHealth)
            {
                onDamaged?.Invoke();
                onHealthChanged?.Invoke(CurrentHealth, maximumHealth);
            }

            if (CurrentHealth <= 0f)
            {
                IsDisabled = true;
                onDisabled?.Invoke();
            }
        }

        public void Repair(float amount)
        {
            if (amount <= 0f || CurrentHealth >= maximumHealth) return;

            float previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Min(maximumHealth, CurrentHealth + amount);
            float restored = CurrentHealth - previousHealth;
            if (restored <= 0f) return;

            if (IsDisabled && CurrentHealth > 0f) IsDisabled = false;
            onHealthChanged?.Invoke(CurrentHealth, maximumHealth);
            onRepaired?.Invoke(restored);
        }

        /// <summary>Call from a repair station or mission script to restore a disabled vehicle.</summary>
        public void RestoreToFull()
        {
            float restored = maximumHealth - CurrentHealth;
            bool wasDisabled = IsDisabled;
            CurrentHealth = maximumHealth;
            IsDisabled = false;

            if (restored > 0f)
            {
                onHealthChanged?.Invoke(CurrentHealth, maximumHealth);
                onRepaired?.Invoke(restored);
            }
        }
    }
}
