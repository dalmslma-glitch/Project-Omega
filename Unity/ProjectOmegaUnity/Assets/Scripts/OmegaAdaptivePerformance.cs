using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Conservative runtime frame-pacing feedback for gameplay scenes.
/// It only adjusts visual quality while automatic mode is enabled.
/// This is a live workload adaptation, not a synthetic benchmark claim.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaAdaptivePerformance : MonoBehaviour
{
    private static OmegaAdaptivePerformance instance;
    private float sampleSeconds;
    private int sampleFrames;
    private int lowWindows;
    private int highWindows;
    private const float WindowSeconds = 8f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateRuntimeMonitor()
    {
        if (instance != null) return;
        var host = new GameObject("OMEGA Adaptive Performance Monitor");
        instance = host.AddComponent<OmegaAdaptivePerformance>();
        DontDestroyOnLoad(host);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!OmegaGraphicsSettings.IsAutoMode || !IsGameplayScene())
        {
            sampleSeconds = 0f;
            sampleFrames = 0;
            lowWindows = 0;
            highWindows = 0;
            return;
        }

        sampleSeconds += Time.unscaledDeltaTime;
        sampleFrames++;
        if (sampleSeconds < WindowSeconds) return;

        float averageFps = sampleFrames / Mathf.Max(0.01f, sampleSeconds);
        int targetFps = Mathf.Max(30, Application.targetFrameRate);
        float lowerThreshold = targetFps * 0.78f;
        float upperThreshold = targetFps * 0.96f;

        if (averageFps < lowerThreshold)
        {
            lowWindows++;
            highWindows = 0;
        }
        else if (averageFps > upperThreshold)
        {
            highWindows++;
            lowWindows = 0;
        }
        else
        {
            lowWindows = 0;
            highWindows = 0;
        }

        if (lowWindows >= 2)
        {
            ChangeQuality(-1);
            lowWindows = 0;
        }
        else if (highWindows >= 4)
        {
            ChangeQuality(1);
            highWindows = 0;
        }

        sampleSeconds = 0f;
        sampleFrames = 0;
    }

    private static bool IsGameplayScene()
    {
        string scene = SceneManager.GetActiveScene().name;
        return scene.StartsWith("Mission_") || scene == "Lobby";
    }

    private static void ChangeQuality(int direction)
    {
        if (!OmegaGraphicsSettings.IsAutoMode) return;
        int current = OmegaGraphicsSettings.CurrentGraphicsPreset;
        int next = Mathf.Clamp(current + direction, 0,
            OmegaGraphicsSettings.GraphicsPresetCount - 1);
        if (next == current) return;
        OmegaGraphicsSettings.ApplyAdaptiveGraphicsPreset(next);
    }
}
