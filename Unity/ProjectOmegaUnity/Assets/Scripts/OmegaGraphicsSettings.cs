using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// PUBG-style mobile graphics presets and frame-rate caps.
/// Resolution scaling is a render-scale preference; the device still owns its
/// physical display resolution and may clamp unsupported high-end settings.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaGraphicsSettings : MonoBehaviour
{
    private const string GraphicsKey = "OMEGA_GRAPHICS_PRESET";
    private const string FrameRateKey = "OMEGA_FRAME_RATE_PRESET";

    private static readonly string[] GraphicsNames =
    {
        "سلس", "متوازن", "HD", "Ultra HD", "2K / أعلى جودة"
    };

    private static readonly float[] RenderScales = { 0.70f, 0.85f, 1.00f, 1.15f, 1.30f };
    private static readonly int[] FrameRates = { 30, 40, 60, 90, 120 };

    [SerializeField] private Text graphicsValueText;
    [SerializeField] private Text frameRateValueText;
    [SerializeField] private Text displayInfoText;

    private int graphicsIndex;
    private int frameRateIndex;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedGraphicsBeforeScene()
    {
        int graphics = Mathf.Clamp(PlayerPrefs.GetInt(GraphicsKey, 2), 0, GraphicsNames.Length - 1);
        int frameRate = Mathf.Clamp(PlayerPrefs.GetInt(FrameRateKey, 2), 0, FrameRates.Length - 1);
        ApplyGraphicsProfile(graphics);
        ApplyFrameRateProfile(frameRate);
    }

    private void Start()
    {
        graphicsIndex = Mathf.Clamp(PlayerPrefs.GetInt(GraphicsKey, 2), 0, GraphicsNames.Length - 1);
        frameRateIndex = Mathf.Clamp(PlayerPrefs.GetInt(FrameRateKey, 2), 0, FrameRates.Length - 1);
        RefreshLabels();
    }

    public void NextGraphicsPreset() => SetGraphicsPreset(graphicsIndex + 1);
    public void PreviousGraphicsPreset() => SetGraphicsPreset(graphicsIndex - 1);
    public void NextFrameRate() => SetFrameRatePreset(frameRateIndex + 1);
    public void PreviousFrameRate() => SetFrameRatePreset(frameRateIndex - 1);

    public void SetGraphicsPreset(int index)
    {
        graphicsIndex = (index % GraphicsNames.Length + GraphicsNames.Length) % GraphicsNames.Length;
        PlayerPrefs.SetInt(GraphicsKey, graphicsIndex);
        PlayerPrefs.Save();
        ApplyGraphicsProfile(graphicsIndex);
        RefreshLabels();
    }

    public void SetFrameRatePreset(int index)
    {
        frameRateIndex = (index % FrameRates.Length + FrameRates.Length) % FrameRates.Length;
        PlayerPrefs.SetInt(FrameRateKey, frameRateIndex);
        PlayerPrefs.Save();
        ApplyFrameRateProfile(frameRateIndex);
        RefreshLabels();
    }

    private static void ApplyGraphicsProfile(int index)
    {
        index = Mathf.Clamp(index, 0, GraphicsNames.Length - 1);
        QualitySettings.resolutionScalingMode = ResolutionScalingMode.FixedDPI;
        QualitySettings.resolutionScalingFixedDPIFactor = RenderScales[index];
        QualitySettings.lodBias = new[] { 0.70f, 0.90f, 1.00f, 1.40f, 1.80f }[index];
        QualitySettings.shadowDistance = new[] { 18f, 30f, 50f, 75f, 100f }[index];
        QualitySettings.pixelLightCount = new[] { 1, 2, 2, 4, 4 }[index];
        QualitySettings.antiAliasing = new[] { 0, 0, 2, 4, 4 }[index];
        QualitySettings.shadows = index == 0 ? ShadowQuality.Disable :
            index <= 2 ? ShadowQuality.HardOnly : ShadowQuality.All;
        QualitySettings.shadowResolution = index <= 1 ? ShadowResolution.Low :
            index == 2 ? ShadowResolution.Medium :
            index == 3 ? ShadowResolution.High : ShadowResolution.VeryHigh;
        QualitySettings.realtimeReflectionProbes = index >= 3;
    }

    private static void ApplyFrameRateProfile(int index)
    {
        index = Mathf.Clamp(index, 0, FrameRates.Length - 1);
        int requested = FrameRates[index];
        int displayRefresh = Screen.currentResolution.refreshRate;
        Application.targetFrameRate = displayRefresh > 0
            ? Mathf.Min(requested, displayRefresh) : requested;
    }

    private void RefreshLabels()
    {
        if (graphicsValueText != null)
            graphicsValueText.text = GraphicsNames[graphicsIndex] +
                (graphicsIndex == 4 ? " (حسب دعم الشاشة)" : "");
        if (frameRateValueText != null)
            frameRateValueText.text = FrameRates[frameRateIndex] + " FPS كحد أقصى";
        if (displayInfoText != null)
            displayInfoText.text = string.Format("دقة العرض الحالية: {0} × {1} • الجهاز قد يقيّد الخيارات الأعلى",
                Screen.width, Screen.height);
    }
}
