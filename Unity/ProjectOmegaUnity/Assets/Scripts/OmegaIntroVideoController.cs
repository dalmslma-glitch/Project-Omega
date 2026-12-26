using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

/// <summary>
/// Plays the PROJECT OMEGA opening trailer automatically, then opens the main menu.
/// Add this component to the intro scene and assign the VideoClip, RawImage and
/// the main-menu scene name in the Inspector. The video asset itself must be added
/// under Assets/StreamingAssets or imported as a VideoClip before building.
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
    [SerializeField] private float missingVideoFallbackSeconds = 2f;

    private bool leavingIntro;

    private void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.waitForFirstFrame = true;
            videoPlayer.skipOnDrop = true;
            videoPlayer.loopPointReached += OnVideoFinished;

            if (videoAudio != null)
            {
                videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
                videoPlayer.EnableAudioTrack(0, true);
                videoPlayer.SetTargetAudioSource(0, videoAudio);
            }
        }
    }

    private void Start()
    {
        if (!playOnStart)
            return;

        if (videoPlayer == null || introClip == null)
        {
            Debug.LogWarning("PROJECT OMEGA intro video is not assigned. Returning to the main menu.");
            Invoke(nameof(LoadMainMenu), Mathf.Max(0f, missingVideoFallbackSeconds));
            return;
        }

        videoPlayer.source = VideoSource.VideoClip;
        videoPlayer.clip = introClip;

        if (videoSurface != null && videoPlayer.targetTexture != null)
            videoSurface.texture = videoPlayer.targetTexture;

        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnVideoPrepared;
    }

    private void OnVideoPrepared(VideoPlayer source)
    {
        source.prepareCompleted -= OnVideoPrepared;
        source.Play();
    }

    private void OnVideoFinished(VideoPlayer source)
    {
        LoadMainMenu();
    }

    /// <summary>Connect this method to the UI Skip button's OnClick event.</summary>
    public void SkipIntro()
    {
        if (allowSkip)
            LoadMainMenu();
    }

    private void LoadMainMenu()
    {
        if (leavingIntro)
            return;

        leavingIntro = true;
        CancelInvoke(nameof(LoadMainMenu));

        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.loopPointReached -= OnVideoFinished;
            if (videoPlayer.isPlaying)
                videoPlayer.Stop();
        }

        if (string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            Debug.LogError("PROJECT OMEGA main menu scene name is empty.");
            return;
        }

        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}
