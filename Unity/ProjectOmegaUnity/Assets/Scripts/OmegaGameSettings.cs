using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Applies persisted audio and subtitle preferences. Audio mixer parameter names are
/// optional; when left blank, AudioListener.volume provides a simple master fallback.
/// </summary>
public class OmegaGameSettings : MonoBehaviour
{
    [Header("Optional mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private string musicVolumeParameter = "MusicVolume";
    [SerializeField] private string effectsVolumeParameter = "EffectsVolume";

    [Header("Optional UI")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider effectsSlider;
    [SerializeField] private Toggle subtitlesToggle;
    [SerializeField] private GameObject subtitlesRoot;

    public UnityEvent<bool> onSubtitlesChanged = new UnityEvent<bool>();

    private void OnEnable()
    {
        if (musicSlider != null) musicSlider.onValueChanged.AddListener(SetMusicVolume);
        if (effectsSlider != null) effectsSlider.onValueChanged.AddListener(SetEffectsVolume);
        if (subtitlesToggle != null) subtitlesToggle.onValueChanged.AddListener(SetSubtitles);
    }

    private void OnDisable()
    {
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (effectsSlider != null) effectsSlider.onValueChanged.RemoveListener(SetEffectsVolume);
        if (subtitlesToggle != null) subtitlesToggle.onValueChanged.RemoveListener(SetSubtitles);
    }

    private void Start()
    {
        OmegaSaveSystem.Load();
        ApplyMusicVolume(OmegaSaveSystem.MusicVolume, false);
        ApplyEffectsVolume(OmegaSaveSystem.EffectsVolume, false);
        ApplySubtitles(OmegaSaveSystem.SubtitlesEnabled, false);

        if (musicSlider != null) musicSlider.SetValueWithoutNotify(OmegaSaveSystem.MusicVolume);
        if (effectsSlider != null) effectsSlider.SetValueWithoutNotify(OmegaSaveSystem.EffectsVolume);
        if (subtitlesToggle != null)
            subtitlesToggle.SetIsOnWithoutNotify(OmegaSaveSystem.SubtitlesEnabled);
    }

    public void SetMusicVolume(float value) => ApplyMusicVolume(value, true);
    public void SetEffectsVolume(float value) => ApplyEffectsVolume(value, true);
    public void SetSubtitles(bool enabled) => ApplySubtitles(enabled, true);

    private void ApplyMusicVolume(float value, bool save)
    {
        value = Mathf.Clamp01(value);
        SetMixerVolume(musicVolumeParameter, value);
        if (audioMixer == null)
            AudioListener.volume = Mathf.Clamp01(value * OmegaSaveSystem.EffectsVolume);
        if (save) OmegaSaveSystem.SetAudioVolumes(value, OmegaSaveSystem.EffectsVolume);
    }

    private void ApplyEffectsVolume(float value, bool save)
    {
        value = Mathf.Clamp01(value);
        SetMixerVolume(effectsVolumeParameter, value);
        if (audioMixer == null)
            AudioListener.volume = Mathf.Clamp01(OmegaSaveSystem.MusicVolume * value);
        if (save) OmegaSaveSystem.SetAudioVolumes(OmegaSaveSystem.MusicVolume, value);
    }

    private void SetMixerVolume(string parameter, float linear)
    {
        if (audioMixer == null || string.IsNullOrEmpty(parameter)) return;
        float decibels = linear <= 0.0001f ? -80f : Mathf.Log10(linear) * 20f;
        audioMixer.SetFloat(parameter, decibels);
    }

    private void ApplySubtitles(bool enabled, bool save)
    {
        if (subtitlesRoot != null) subtitlesRoot.SetActive(enabled);
        if (save) OmegaSaveSystem.SetSubtitlesEnabled(enabled);
        onSubtitlesChanged?.Invoke(enabled);
    }

    public void ResetSettings()
    {
        ApplyMusicVolume(1f, false);
        ApplyEffectsVolume(1f, false);
        ApplySubtitles(true, false);
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(1f);
        if (effectsSlider != null) effectsSlider.SetValueWithoutNotify(1f);
        if (subtitlesToggle != null) subtitlesToggle.SetIsOnWithoutNotify(true);
        OmegaSaveSystem.SetAudioVolumes(1f, 1f);
        OmegaSaveSystem.SetSubtitlesEnabled(true);
    }
}