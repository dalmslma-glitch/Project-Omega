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
    private const string AutoModeKey = "OMEGA_GRAPHICS_AUTO_MODE";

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
        PlayerPrefs.SetInt(AutoModeKey, 0);
        graphicsIndex = (index % GraphicsNames.Length + GraphicsNames.Length) % GraphicsNames.Length;
        PlayerPrefs.SetInt(GraphicsKey, graphicsIndex);
        PlayerPrefs.Save();
        ApplyGraphicsProfile(graphicsIndex);
        RefreshLabels();
    }

    public void SetFrameRatePreset(int index)
    {
        PlayerPrefs.SetInt(AutoModeKey, 0);
        frameRateIndex = (index % FrameRates.Length + FrameRates.Length) % FrameRates.Length;
        PlayerPrefs.SetInt(FrameRateKey, frameRateIndex);
        PlayerPrefs.Save();
        ApplyFrameRateProfile(frameRateIndex);
        RefreshLabels();
    }

    public static void ApplyGraphicsProfile(int index)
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

    public static void ApplyFrameRateProfile(int index)
    {
        index = Mathf.Clamp(index, 0, FrameRates.Length - 1);
        int requested = FrameRates[index];
        int displayRefresh = Screen.currentResolution.refreshRate;
        Application.targetFrameRate = displayRefresh > 0
            ? Mathf.Min(requested, displayRefresh) : requested;
    }

    public void AutoDetectAndApply()
    {
        int ram = SystemInfo.systemMemorySize;
        int cores = SystemInfo.processorCount;
        int gpuMemory = SystemInfo.graphicsMemorySize;
        int tier;
        if (ram >= 8000 && cores >= 8 && gpuMemory >= 2048) tier = 3;
        else if (ram >= 6000 && cores >= 6 && gpuMemory >= 1024) tier = 2;
        else if (ram >= 4000 && cores >= 4) tier = 1;
        else tier = 0;

        int refresh = Screen.currentResolution.refreshRate;
        int fpsIndex = tier >= 3 && refresh >= 120 ? 4 :
            tier >= 2 && refresh >= 90 ? 3 :
            tier >= 1 && refresh >= 60 ? 2 :
            tier == 0 && refresh >= 40 ? 1 : 0;

        PlayerPrefs.SetInt(AutoModeKey, 1);
        graphicsIndex = tier;
        frameRateIndex = fpsIndex;
        PlayerPrefs.SetInt(GraphicsKey, graphicsIndex);
        PlayerPrefs.SetInt(FrameRateKey, frameRateIndex);
        PlayerPrefs.Save();
        ApplyGraphicsProfile(graphicsIndex);
        ApplyFrameRateProfile(frameRateIndex);
        RefreshLabels();
    }

    public static bool IsAutoMode => PlayerPrefs.GetInt(AutoModeKey, 0) == 1;
    public static int CurrentGraphicsPreset => Mathf.Clamp(PlayerPrefs.GetInt(GraphicsKey, 2), 0, GraphicsNames.Length - 1);
    public static int GraphicsPresetCount => GraphicsNames.Length;

    public static void ApplyAdaptiveGraphicsPreset(int index)
    {
        index = Mathf.Clamp(index, 0, GraphicsNames.Length - 1);
        PlayerPrefs.SetInt(GraphicsKey, index);
        PlayerPrefs.Save();
        ApplyGraphicsProfile(index);
    }

    private void RefreshLabels()
    {
        if (graphicsValueText != null)
            graphicsValueText.text = GraphicsNames[graphicsIndex] +
                (graphicsIndex == 4 ? " (حسب دعم الشاشة)" : "");
        if (frameRateValueText != null)
            frameRateValueText.text = FrameRates[frameRateIndex] + " FPS كحد أقصى";
        if (displayInfoText != null)
            displayInfoText.text = string.Format("{0} × {1} • {2} • RAM {3} MB • {4}",
                Screen.width, Screen.height, IsAutoMode ? "ضبط تلقائي نشط" : "ضبط يدوي",
                SystemInfo.systemMemorySize, SystemInfo.graphicsDeviceName);
    }
}
