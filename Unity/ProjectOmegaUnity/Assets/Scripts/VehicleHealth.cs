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

        public float CurrentHealth { get; private set; }
        public float NormalizedHealth => maximumHealth <= 0f ? 0f : CurrentHealth / maximumHealth;
        public bool IsDisabled { get; private set; }
        public UnityEvent DisabledEvent => onDisabled;

        private void Awake()
        {
            maximumHealth = Mathf.Max(1f, maximumHealth);
            CurrentHealth = maximumHealth;
        }

        public void TakeDamage(float amount, Vector3 hitPoint) => ApplyDamage(amount);

        public void ApplyDamage(float amount)
        {
            if (IsDisabled || amount <= 0f) return;

            float previousHealth = CurrentHealth;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            if (CurrentHealth < previousHealth)
                onDamaged?.Invoke();

            if (CurrentHealth <= 0f)
            {
                IsDisabled = true;
                onDisabled?.Invoke();
            }
        }

        public void Repair(float amount)
        {
            if (amount <= 0f || CurrentHealth >= maximumHealth) return;
            CurrentHealth = Mathf.Min(maximumHealth, CurrentHealth + amount);
            if (IsDisabled && CurrentHealth > 0f) IsDisabled = false;
        }

        /// <summary>Call from a repair station or mission script to restore a disabled vehicle.</summary>
        public void RestoreToFull()
        {
            CurrentHealth = maximumHealth;
            IsDisabled = false;
        }
    }
}
