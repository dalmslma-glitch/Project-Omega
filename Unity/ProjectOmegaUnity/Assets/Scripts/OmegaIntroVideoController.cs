using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

/// <summary>
/// Automatically plays the PROJECT OMEGA opening trailer and then loads the main menu.
/// Configure the VideoPlayer, optional RawImage/AudioSource, VideoClip and menu scene
/// in the Unity Inspector. The clip must be included in the built application.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaIntroVideoController : MonoBehaviour
{
    [Header("Playback")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RawImage videoSurface;
    [SerializeField] private VideoClip introClip;
    [SerializeField] private AudioSource videoAudio;
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool allowSkip = true;

    [Header("Flow")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField, Min(0f)] private float fallbackDelaySeconds = 2f;

    private bool leavingIntro;

    private void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer == null)
            return;

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;
        videoPlayer.waitForFirstFrame = true;
        videoPlayer.skipOnDrop = true;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.errorReceived += OnVideoError;

        if (videoAudio != null)
        {
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.EnableAudioTrack(0, true);
            videoPlayer.SetTargetAudioSource(0, videoAudio);
        }
    }

    private void Start()
    {
        if (!playOnStart)
            return;

        if (videoPlayer == null || introClip == null)
        {
            Debug.LogWarning("PROJECT OMEGA: intro VideoPlayer or VideoClip is not assigned.");
            ScheduleMainMenuFallback();
            return;
        }

        videoPlayer.source = VideoSource.VideoClip;
        videoPlayer.clip = introClip;

        if (videoSurface != null && videoPlayer.targetTexture != null)
            videoSurface.texture = videoPlayer.targetTexture;

        // Subscribe before Prepare so a fast prepare cannot be missed.
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.Prepare();
        CancelInvoke(nameof(LoadMainMenu));
        Invoke(nameof(OnPrepareTimeout), Mathf.Max(15f, introClip.length > 0f ? introClip.length : 15f));
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        source.prepareCompleted -= OnVideoPrepared;
        CancelInvoke(nameof(OnPrepareTimeout));

        if (!leavingIntro)
            source.Play();
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        LoadMainMenu();
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        Debug.LogError("PROJECT OMEGA intro video playback failed: " + message);
        ScheduleMainMenuFallback();
    }

    private void OnPrepareTimeout()
    {
        if (videoPlayer != null && !videoPlayer.isPlaying && !leavingIntro)
        {
            Debug.LogWarning("PROJECT OMEGA intro video preparation timed out.");
            ScheduleMainMenuFallback();
        }
    }

    /// <summary>Connect this method to the UI Skip button OnClick event.</summary>
    public void SkipIntro()
    {
        if (allowSkip)
            LoadMainMenu();
    }

    private void ScheduleMainMenuFallback()
    {
        if (!leavingIntro)
            Invoke(nameof(LoadMainMenu), fallbackDelaySeconds);
    }

    private void LoadMainMenu()
    {
        if (leavingIntro)
            return;

        leavingIntro = true;
        CancelInvoke();

        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.errorReceived -= OnVideoError;

            if (videoPlayer.isPlaying)
                videoPlayer.Stop();
        }

        if (string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            Debug.LogError("PROJECT OMEGA: main menu scene name is empty; cannot leave intro.");
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        CancelInvoke();

        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.errorReceived -= OnVideoError;
        }
    }
}
