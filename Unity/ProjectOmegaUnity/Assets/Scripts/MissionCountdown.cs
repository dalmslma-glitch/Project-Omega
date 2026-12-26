using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Optional mission countdown. Call StartTimer from a mission start event.
/// Expiry can fail the mission, trigger reinforcements, or invoke a UI event.
/// </summary>
public class MissionCountdown : MonoBehaviour
{
    [SerializeField, Min(1f)] private float durationSeconds = 300f;
    [SerializeField] private bool startOnEnable;
    [SerializeField] private bool pauseWhenApplicationUnfocused = true;

    public UnityEvent<float> onTimeChanged = new UnityEvent<float>();
    public UnityEvent onTimerExpired = new UnityEvent();

    private float remaining;
    private bool running;
    private bool expired;

    public float RemainingSeconds => remaining;
    public bool IsRunning => running;
    public bool HasExpired => expired;

    private void OnEnable()
    {
        if (startOnEnable) StartTimer();
    }

    public void StartTimer()
    {
        remaining = Mathf.Max(1f, durationSeconds);
        expired = false;
        running = true;
        onTimeChanged.Invoke(remaining);
    }

    public void PauseTimer() => running = false;

    public void ResumeTimer()
    {
        if (!expired && remaining > 0f) running = true;
    }

    public void StopTimer() => running = false;

    public void AddTime(float seconds)
    {
        if (expired || seconds <= 0f) return;
        remaining += seconds;
        onTimeChanged.Invoke(remaining);
    }

    private void Update()
    {
        if (!running || expired) return;
        if (pauseWhenApplicationUnfocused && !Application.isFocused) return;

        remaining = Mathf.Max(0f, remaining - Time.deltaTime);
        onTimeChanged.Invoke(remaining);

        if (remaining <= 0f)
        {
            running = false;
            expired = true;
            onTimerExpired.Invoke();
        }
    }
}
