using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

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
    private const string TextureKey = "OMEGA_TEXTURE_QUALITY";
    private const string ViewKey = "OMEGA_VIEW_DISTANCE";
    private const string ShadowKey = "OMEGA_SHADOW_DETAIL";
    private const string FoliageKey = "OMEGA_FOLIAGE_DENSITY";

    private static readonly string[] GraphicsNames =
    {
        "سلس", "متوازن", "HD", "Ultra HD", "2K / أعلى جودة"
    };

    private static readonly float[] RenderScales = { 0.70f, 0.85f, 1.00f, 1.15f, 1.30f };
    private static readonly int[] FrameRates = { 30, 40, 60, 90, 120 };

    [SerializeField] private Text graphicsValueText;
    [SerializeField] private Text frameRateValueText;
    [SerializeField] private Text displayInfoText;
    [SerializeField] private Text textureValueText;
    [SerializeField] private Text viewValueText;
    [SerializeField] private Text shadowValueText;
    [SerializeField] private Text foliageValueText;

    private int graphicsIndex;
    private int frameRateIndex;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedGraphicsBeforeScene()
    {
        int graphics = Mathf.Clamp(PlayerPrefs.GetInt(GraphicsKey, 2), 0, GraphicsNames.Length - 1);
        int frameRate = Mathf.Clamp(PlayerPrefs.GetInt(FrameRateKey, 2), 0, FrameRates.Length - 1);
        ApplyGraphicsProfile(graphics);
        ApplyFrameRateProfile(frameRate);
        ApplyAdvancedSettings();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyAdvancedSettings();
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
        ApplyAdvancedSettings();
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
        PlayerPrefs.SetInt(TextureKey, Mathf.Clamp(tier, 0, 3));
        PlayerPrefs.SetInt(ViewKey, Mathf.Clamp(tier, 0, 3));
        PlayerPrefs.SetInt(ShadowKey, Mathf.Clamp(tier, 0, 3));
        PlayerPrefs.SetInt(FoliageKey, Mathf.Clamp(tier, 0, 3));
        ApplyAdvancedSettings();
        RefreshLabels();
    }

    public void NextTextureQuality() => ChangeAdvancedSetting(TextureKey, 3, 1);
    public void PreviousTextureQuality() => ChangeAdvancedSetting(TextureKey, 3, -1);
    public void NextViewDistance() => ChangeAdvancedSetting(ViewKey, 3, 1);
    public void PreviousViewDistance() => ChangeAdvancedSetting(ViewKey, 3, -1);
    public void NextShadowDetail() => ChangeAdvancedSetting(ShadowKey, 3, 1);
    public void PreviousShadowDetail() => ChangeAdvancedSetting(ShadowKey, 3, -1);
    public void NextFoliageDensity() => ChangeAdvancedSetting(FoliageKey, 3, 1);
    public void PreviousFoliageDensity() => ChangeAdvancedSetting(FoliageKey, 3, -1);

    private void ChangeAdvancedSetting(string key, int max, int direction)
    {
        PlayerPrefs.SetInt(AutoModeKey, 0);
        int value = Mathf.Clamp(PlayerPrefs.GetInt(key, 2) + direction, 0, max);
        PlayerPrefs.SetInt(key, value);
        PlayerPrefs.Save();
        ApplyAdvancedSettings();
        RefreshLabels();
    }

    private static void ApplyAdvancedSettings()
    {
        int texture = Mathf.Clamp(PlayerPrefs.GetInt(TextureKey, 2), 0, 3);
        int view = Mathf.Clamp(PlayerPrefs.GetInt(ViewKey, 2), 0, 3);
        int shadows = Mathf.Clamp(PlayerPrefs.GetInt(ShadowKey, 2), 0, 3);
        int foliage = Mathf.Clamp(PlayerPrefs.GetInt(FoliageKey, 2), 0, 3);
        QualitySettings.masterTextureLimit = 3 - texture;
        QualitySettings.lodBias = new[] { 0.65f, 0.9f, 1.2f, 1.7f }[view];
        QualitySettings.shadowDistance = new[] { 0f, 25f, 55f, 95f }[shadows];
        QualitySettings.shadows = shadows == 0 ? ShadowQuality.Disable : shadows <= 2 ? ShadowQuality.HardOnly : ShadowQuality.All;
        QualitySettings.shadowResolution = shadows <= 1 ? ShadowResolution.Low : shadows == 2 ? ShadowResolution.Medium : ShadowResolution.High;
        QualitySettings.softParticles = shadows >= 2;
        QualitySettings.realtimeReflectionProbes = view >= 2;
        foreach (var terrain in Terrain.activeTerrains)
        {
            if (terrain == null) continue;
            terrain.detailObjectDistance = new[] { 15f, 30f, 55f, 90f }[foliage];
            terrain.detailObjectDensity = new[] { 0.15f, 0.35f, 0.65f, 1f }[foliage];
            terrain.treeDistance = new[] { 300f, 600f, 1000f, 1600f }[view];
            terrain.treeBillboardDistance = new[] { 35f, 60f, 90f, 130f }[view];
        }
        foreach (var camera in Camera.allCameras)
        {
            if (camera == null) continue;
            camera.farClipPlane = new[] { 650f, 950f, 1350f, 1900f }[view];
        }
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
        ApplyAdvancedSettings();
    }

    private void RefreshLabels()
    {
        if (graphicsValueText != null)
            graphicsValueText.text = GraphicsNames[graphicsIndex] +
                (graphicsIndex == 4 ? " (حسب دعم الشاشة)" : "");
        if (frameRateValueText != null)
            frameRateValueText.text = FrameRates[frameRateIndex] + " FPS كحد أقصى";
        if (textureValueText != null)
            textureValueText.text = new[] { "منخفض", "متوسط", "مرتفع", "فائق" }[Mathf.Clamp(PlayerPrefs.GetInt(TextureKey, 2), 0, 3)];
        if (viewValueText != null)
            viewValueText.text = new[] { "قريب", "متوسط", "بعيد", "بعيد جداً" }[Mathf.Clamp(PlayerPrefs.GetInt(ViewKey, 2), 0, 3)];
        if (shadowValueText != null)
            shadowValueText.text = new[] { "إيقاف", "منخفض", "متوسط", "مرتفع" }[Mathf.Clamp(PlayerPrefs.GetInt(ShadowKey, 2), 0, 3)];
        if (foliageValueText != null)
            foliageValueText.text = new[] { "قليل", "متوسط", "كثيف", "فائق" }[Mathf.Clamp(PlayerPrefs.GetInt(FoliageKey, 2), 0, 3)];
        if (displayInfoText != null)
            displayInfoText.text = string.Format("{0} × {1} • {2} • RAM {3} MB • {4}",
                Screen.width, Screen.height, IsAutoMode ? "ضبط تلقائي نشط" : "ضبط يدوي",
                SystemInfo.systemMemorySize, SystemInfo.graphicsDeviceName);
    }
}
