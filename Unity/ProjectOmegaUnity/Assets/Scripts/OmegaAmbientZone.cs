using UnityEngine;

/// <summary>
/// Optional scene component for local environmental loops such as wind, rain,
/// desert gusts, machinery hum and distant battle ambience.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class OmegaAmbientZone : MonoBehaviour
{
    [SerializeField] private AudioClip ambience;
    [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
    [SerializeField] private string listenerTag = "Player";
    [SerializeField] private bool restoreGlobalAmbienceOnExit = true;
    private bool inside;

    private void Reset()
    {
        var trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (inside || !other.CompareTag(listenerTag)) return;
        inside = true;
        if (OmegaSpatialAudioManager.Instance != null)
            OmegaSpatialAudioManager.Instance.SetWorldAmbience(ambience);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!inside || !other.CompareTag(listenerTag)) return;
        inside = false;
        if (restoreGlobalAmbienceOnExit && OmegaSpatialAudioManager.Instance != null)
            OmegaSpatialAudioManager.Instance.SetWorldAmbience(null);
    }
}
