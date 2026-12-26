using UnityEngine;
using UnityEngine.Events;

/// <summary>Trigger pickup that restores smoke-grenade charges.</summary>
[RequireComponent(typeof(Collider))]
public class SmokeChargePickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int chargeAmount = 1;
    [SerializeField] private bool destroyOnPickup = true;
    public UnityEvent onPickedUp = new UnityEvent();

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        SmokeGrenadeThrower thrower = other.GetComponentInParent<SmokeGrenadeThrower>();
        if (thrower == null) return;
        int previous = thrower.Charges;
        thrower.AddCharges(chargeAmount);
        if (thrower.Charges == previous) return;
        onPickedUp?.Invoke();
        if (destroyOnPickup) Destroy(gameObject);
    }
}
