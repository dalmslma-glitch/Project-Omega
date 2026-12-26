using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Starts a bleed-out countdown when SoldierHealth enters its downed state.
/// Reviving cancels the countdown; expiry eliminates the soldier.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SoldierHealth))]
public class SoldierBleedout : MonoBehaviour
{
    [SerializeField, Min(1f)] private float bleedoutSeconds = 45f;
    public UnityEvent<float> onBleedoutTimerChanged = new UnityEvent<float>();
    public UnityEvent onBleedoutExpired = new UnityEvent();

    private SoldierHealth health;
    private Coroutine bleedoutRoutine;

    private void Awake()
    {
        health = GetComponent<SoldierHealth>();
    }

    private void OnEnable()
    {
        if (health == null) health = GetComponent<SoldierHealth>();
        health.onDowned.AddListener(BeginBleedout);
        health.onRevived.AddListener(CancelBleedout);
        health.onDeath.AddListener(CancelBleedout);
        if (health.IsDowned) BeginBleedout();
    }

    private void OnDisable()
    {
        if (health != null)
        {
            health.onDowned.RemoveListener(BeginBleedout);
            health.onRevived.RemoveListener(CancelBleedout);
            health.onDeath.RemoveListener(CancelBleedout);
        }
        CancelBleedout();
    }

    private void BeginBleedout()
    {
        if (bleedoutRoutine != null) StopCoroutine(bleedoutRoutine);
        bleedoutRoutine = StartCoroutine(BleedoutRoutine());
    }

    private IEnumerator BleedoutRoutine()
    {
        float remaining = bleedoutSeconds;
        while (remaining > 0f && health != null &&
               health.IsDowned && !health.IsDead)
        {
            onBleedoutTimerChanged.Invoke(remaining);
            yield return null;
            remaining -= Time.deltaTime;
        }

        bleedoutRoutine = null;
        if (health != null && health.IsDowned && !health.IsDead)
        {
            onBleedoutExpired.Invoke();
            health.ApplyDamage(health.CurrentHealth);
        }
    }

    private void CancelBleedout()
    {
        if (bleedoutRoutine != null)
        {
            StopCoroutine(bleedoutRoutine);
            bleedoutRoutine = null;
        }
    }
}
