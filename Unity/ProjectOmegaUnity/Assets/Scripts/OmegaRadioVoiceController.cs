using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Localized radio-voice playback for Arabic, Turkish and English.
/// Assign recorded clips in the Inspector; the system remains silent-safe
/// when a language pack has not yet been supplied.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(AudioSource))]
public sealed class OmegaRadioVoiceController : MonoBehaviour
{
    public enum VoiceLanguage { Arabic, Turkish, English }
    public enum RadioCue
    {
        CommanderReady,
        EnemySpotted,
        ReinforcementsRequested,
        TakingFire,
        NeedMedic,
        Revive,
        Reloading,
        ObjectiveUpdated,
        MissionComplete,
        Regroup,
        HoldPosition,
        AttackTarget
    }

    [System.Serializable]
    public sealed class VoiceLine
    {
        public RadioCue cue;
        [TextArea] public string arabicSubtitle;
        [TextArea] public string turkishSubtitle;
        [TextArea] public string englishSubtitle;
        public AudioClip arabic;
        public AudioClip turkish;
        public AudioClip english;
    }

    [Header("Language")]
    [SerializeField] private VoiceLanguage language = VoiceLanguage.Arabic;
    [SerializeField] private VoiceLine[] voiceLines = new VoiceLine[0];
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField] private bool interruptCurrentLine;

    public UnityEvent<string> onSubtitleChanged = new UnityEvent<string>();
    public UnityEvent onVoiceLineStarted = new UnityEvent();
    public UnityEvent onVoiceLineUnavailable = new UnityEvent();

    private const string VoiceLanguagePreferenceKey = "PROJECT_OMEGA_VOICE_LANGUAGE";
    private AudioSource source;

    public VoiceLanguage Language => language;
    public bool IsPlaying => source != null && source.isPlaying;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = volume;

        int savedLanguage = PlayerPrefs.GetInt(VoiceLanguagePreferenceKey, (int)language);
        if (savedLanguage >= 0 && savedLanguage <= (int)VoiceLanguage.English)
            language = (VoiceLanguage)savedLanguage;
    }

    public void SetLanguage(VoiceLanguage newLanguage)
    {
        language = newLanguage;
        PlayerPrefs.SetInt(VoiceLanguagePreferenceKey, (int)language);
        PlayerPrefs.Save();
    }

    public void SetArabic() => SetLanguage(VoiceLanguage.Arabic);
    public void SetTurkish() => SetLanguage(VoiceLanguage.Turkish);
    public void SetEnglish() => SetLanguage(VoiceLanguage.English);

    public bool PlayCue(RadioCue cue) => PlayCue(cue, false);

    private bool PlayCue(RadioCue cue, bool force)
    {
        if (source == null) source = GetComponent<AudioSource>();
        if (source == null || voiceLines == null)
        {
            onVoiceLineUnavailable?.Invoke();
            return false;
        }

        VoiceLine line = null;
        foreach (VoiceLine candidate in voiceLines)
        {
            if (candidate != null && candidate.cue == cue)
            {
                line = candidate;
                break;
            }
        }

        if (line == null)
        {
            onVoiceLineUnavailable?.Invoke();
            return false;
        }

        AudioClip clip = GetClip(line);
        string subtitle = GetSubtitle(line);
        if (!string.IsNullOrWhiteSpace(subtitle))
            onSubtitleChanged?.Invoke(subtitle);

        if (clip == null)
        {
            onVoiceLineUnavailable?.Invoke();
            return false;
        }

        if (source.isPlaying && !interruptCurrentLine && !force)
            return false;

        source.Stop();
        source.volume = volume;
        source.PlayOneShot(clip, volume);
        onVoiceLineStarted?.Invoke();
        return true;
    }

    public void PlayCommanderReady() => PlayCue(RadioCue.CommanderReady, true);
    public void PlayEnemySpotted() => PlayCue(RadioCue.EnemySpotted);
    public void PlayReinforcementsRequested() => PlayCue(RadioCue.ReinforcementsRequested, true);
    public void PlayTakingFire() => PlayCue(RadioCue.TakingFire);
    public void PlayNeedMedic() => PlayCue(RadioCue.NeedMedic, true);
    public void PlayRevive() => PlayCue(RadioCue.Revive, true);
    public void PlayReloading() => PlayCue(RadioCue.Reloading);
    public void PlayObjectiveUpdated() => PlayCue(RadioCue.ObjectiveUpdated);
    public void PlayMissionComplete() => PlayCue(RadioCue.MissionComplete, true);
    public void PlayRegroup() => PlayCue(RadioCue.Regroup);
    public void PlayHoldPosition() => PlayCue(RadioCue.HoldPosition);
    public void PlayAttackTarget() => PlayCue(RadioCue.AttackTarget);

    private AudioClip GetClip(VoiceLine line)
    {
        switch (language)
        {
            case VoiceLanguage.Turkish: return line.turkish;
            case VoiceLanguage.English: return line.english;
            default: return line.arabic;
        }
    }

    private string GetSubtitle(VoiceLine line)
    {
        switch (language)
        {
            case VoiceLanguage.Turkish: return line.turkishSubtitle;
            case VoiceLanguage.English: return line.englishSubtitle;
            default: return line.arabicSubtitle;
        }
    }
}
