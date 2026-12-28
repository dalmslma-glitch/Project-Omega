using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Central spatial-audio service for PROJECT OMEGA.
/// Assign mixer groups and authored clips in the Inspector; no placeholder recordings are generated.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaSpatialAudioManager : MonoBehaviour
{
    public static OmegaSpatialAudioManager Instance { get; private set; }

    [Header("Mixer routing")]
    [SerializeField] private AudioMixerGroup sfxGroup;
    [SerializeField] private AudioMixerGroup ambienceGroup;
    [SerializeField] private AudioMixerGroup voiceGroup;
    [SerializeField] private AudioMixerGroup musicGroup;

    [Header("Pool")]
    [SerializeField, Range(4, 32)] private int oneShotPoolSize = 16;
    [SerializeField, Range(5f, 250f)] private float defaultMaxDistance = 85f;
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float voiceVolume = 1f;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.65f;

    private readonly List<AudioSource> oneShotSources = new List<AudioSource>();
    private AudioSource ambienceSource;
    private AudioSource musicSource;
    private int nextSource;\n\n    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]\n    private static void EnsureRuntimeAudioService()\n    {\n        if (Instance != null) return;\n        var service = new GameObject("OMEGA - Spatial Audio Manager");\n        service.AddComponent<OmegaSpatialAudioManager>();\n    }

    private const string MasterKey = "OMEGA_AUDIO_MASTER";
    private const string SfxKey = "OMEGA_AUDIO_SFX";
    private const string AmbienceKey = "OMEGA_AUDIO_AMBIENCE";
    private const string VoiceKey = "OMEGA_AUDIO_VOICE";
    private const string MusicKey = "OMEGA_AUDIO_MUSIC";

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildSources();
        LoadVolumes();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private AudioSource CreateSource(string sourceName, bool loop, AudioMixerGroup group)
    {
        var child = new GameObject(sourceName);
        child.transform.SetParent(transform, false);
        var source = child.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.outputAudioMixerGroup = group;
        source.spatialBlend = 0f;
        source.dopplerLevel = 0f;
        return source;
    }

    private void BuildSources()
    {
        for (int i = 0; i < Mathf.Clamp(oneShotPoolSize, 4, 32); i++)
            oneShotSources.Add(CreateSource("SFX Pool " + i, false, sfxGroup));
        ambienceSource = CreateSource("World Ambience", true, ambienceGroup);
        musicSource = CreateSource("Music", true, musicGroup);
    }

    public AudioSource PlayAt(AudioClip clip, Vector3 position, float volume = 1f,
        float minDistance = 2f, float maxDistance = -1f, AudioMixerGroup route = null,
        float spatialBlend = 1f, float pitch = 1f)
    {
        if (clip == null || oneShotSources.Count == 0) return null;
        AudioSource source = oneShotSources[nextSource];
        nextSource = (nextSource + 1) % oneShotSources.Count;
        source.Stop();
        source.transform.position = position;
        source.clip = clip;
        source.outputAudioMixerGroup = route != null ? route : sfxGroup;
        float channelGain = route == voiceGroup ? voiceVolume : sfxVolume;\n        source.volume = Mathf.Clamp01(volume) * masterVolume * channelGain;
        source.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
        source.spatialBlend = Mathf.Clamp01(spatialBlend);
        source.minDistance = Mathf.Max(0.1f, minDistance);
        source.maxDistance = Mathf.Max(source.minDistance + 0.1f,
            maxDistance > 0f ? maxDistance : defaultMaxDistance);
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        source.dopplerLevel = source.spatialBlend > 0.9f ? 0.35f : 0f;
        source.Play();
        return source;
    }

    public void PlayWeaponReport(AudioClip clip, Vector3 position, float volume = 1f) =>
        PlayAt(clip, position, volume, 4f, 180f);

    public void PlayExplosion(AudioClip clip, Vector3 position, float volume = 1f) =>
        PlayAt(clip, position, volume, 5f, 240f);

    public void PlayVehicleSound(AudioClip clip, Transform emitter, float volume = 1f)
    {
        if (emitter != null) PlayAt(clip, emitter.position, volume, 3f, 130f);
    }

    public void SetWorldAmbience(AudioClip clip)
    {
        if (ambienceSource == null || ambienceSource.clip == clip) return;
        ambienceSource.Stop();
        ambienceSource.clip = clip;
        if (clip != null) ambienceSource.Play();
        ambienceSource.volume = ambienceVolume * masterVolume;
    }

    public void SetMusic(AudioClip clip)
    {
        if (musicSource == null || musicSource.clip == clip) return;
        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.volume = musicVolume * masterVolume;
        if (clip != null) musicSource.Play();
    }

    public void PlayVoiceAt(AudioClip clip, Vector3 position, float volume = 1f) =>
        PlayAt(clip, position, volume, 1.5f, 35f, voiceGroup, 1f, 1f);

    public void SetBusVolumes(float master, float sfx, float ambience, float voice, float music)
    {
        masterVolume = Mathf.Clamp01(master);
        sfxVolume = Mathf.Clamp01(sfx);
        ambienceVolume = Mathf.Clamp01(ambience);
        voiceVolume = Mathf.Clamp01(voice);
        musicVolume = Mathf.Clamp01(music);
        PlayerPrefs.SetFloat(MasterKey, masterVolume);
        PlayerPrefs.SetFloat(SfxKey, sfxVolume);
        PlayerPrefs.SetFloat(AmbienceKey, ambienceVolume);
        PlayerPrefs.SetFloat(VoiceKey, voiceVolume);
        PlayerPrefs.SetFloat(MusicKey, musicVolume);
        PlayerPrefs.Save();
        ApplyBusVolumes();
    }

    private void LoadVolumes()
    {
        masterVolume = PlayerPrefs.GetFloat(MasterKey, masterVolume);
        sfxVolume = PlayerPrefs.GetFloat(SfxKey, sfxVolume);
        ambienceVolume = PlayerPrefs.GetFloat(AmbienceKey, ambienceVolume);
        voiceVolume = PlayerPrefs.GetFloat(VoiceKey, voiceVolume);
        musicVolume = PlayerPrefs.GetFloat(MusicKey, musicVolume);
        ApplyBusVolumes();
    }

    private void ApplyBusVolumes()
    {
        foreach (var source in oneShotSources)
            if (source != null) source.volume = Mathf.Clamp01(source.volume) * masterVolume * sfxVolume;
        if (ambienceSource != null) ambienceSource.volume = masterVolume * ambienceVolume;
        if (musicSource != null) musicSource.volume = masterVolume * musicVolume;
        // Voice clips are routed through voiceGroup; expose voiceVolume for mixer setup/UI binding.
    }

    public float MasterVolume => masterVolume;
    public float SfxVolume => sfxVolume;
    public float AmbienceVolume => ambienceVolume;
    public float VoiceVolume => voiceVolume;
    public float MusicVolume => musicVolume;
}
