#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.Events;
using System.IO;
using ProjectOmega;

/// <summary>
/// Creates the first playable Unity scene set from repository scripts.
/// Run via PROJECT OMEGA > Build Starter Scenes. Scene art uses clearly-labelled
/// greybox primitives until final licensed character, weapon, vehicle and map assets are assigned.
/// </summary>
public static class OmegaSceneFactory
{
    private const string Root = "Assets/Scenes/";
    private const string SaqrCharacterPrefabPath = "Assets/ProjectOmega/Characters/Saqr_Character.prefab";
    private const string BarqCharacterPrefabPath = "Assets/ProjectOmega/Characters/Barq_Character.prefab";

    [MenuItem("PROJECT OMEGA/Build Starter Scenes")]
    public static void BuildAll()
    {
        BuildAllInternal(true);
    }

    internal static void BuildIfMissing()
    {
        if (File.Exists(Root + "Intro.unity") &&
            File.Exists(Root + "MainMenu.unity") &&
            File.Exists(Root + "Lobby.unity") &&
            File.Exists(Root + "Mission_01.unity"))
            return;
        BuildAllInternal(false);
    }

    private static void BuildAllInternal(bool showDialog)
    {
        Directory.CreateDirectory(Root);
        // Stage GLB, FBX and the real localized voice source files before scenes
        // are authored so their AudioClip references can be serialized safely.
        OmegaAssetBootstrap.PrepareAssets();
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        BuildIntro();
        BuildMainMenu();
        BuildLobby();
        BuildMission();
        AddScenesToBuildSettings();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (showDialog)
            EditorUtility.DisplayDialog("PROJECT OMEGA",
                "Created Intro, MainMenu, Lobby and Mission_01 scenes.\n\n" +
                "Greybox geometry is included; replace it with final art assets before release.",
                "OK");
    }

    private static void Begin(string name)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = name;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.28f, 0.30f, 0.33f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.22f, 0.24f, 0.27f);
        RenderSettings.fogDensity = 0.006f;
        CreateLight();
    }

    private static void Save(string name)
    {
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), Root + name + ".unity");
    }

    private static void CreateLight()
    {
        var go = new GameObject("OMEGA - Directional Sun");
        var light = go.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        go.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }

    private static Camera CreateCamera(Vector3 position, Vector3 target, float fov = 60f)
    {
        var go = new GameObject("Main Camera");
        go.tag = "MainCamera";
        go.transform.position = position;
        go.transform.LookAt(target);
        var camera = go.AddComponent<Camera>();
        camera.fieldOfView = fov;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 1500f;
        go.AddComponent<AudioListener>();
        return camera;
    }

    private static GameObject Cube(string name, Vector3 position, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.position = position;
        go.transform.localScale = scale;
        var shader = Shader.Find("Standard");
        if (shader != null)
        {
            var material = new Material(shader);
            material.color = color;
            go.GetComponent<Renderer>().sharedMaterial = material;
        }
        return go;
    }

    private static void CreateGround(float size = 240f)
    {
        Cube("Greybox terrain floor", new Vector3(0f, -0.35f, 0f),
            new Vector3(size, 0.6f, size), new Color(0.20f, 0.25f, 0.20f));
    }

    private static Text CreateText(Canvas canvas, string text, Vector2 pos, int size, Color color)
    {
        var go = new GameObject("UI - " + text);
        go.transform.SetParent(canvas.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(900f, 100f);
        var label = go.AddComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    private static Text CreateText(Transform parent, string text, Vector2 pos, int size, Color color)
    {
        var go = new GameObject("UI - " + text);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(900f, 100f);
        var label = go.AddComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    private static Text CreateCompactText(Canvas canvas, string text, Vector2 pos, int size, Color color, float width = 360f)
    {
        var go = new GameObject("UI - " + text);
        go.transform.SetParent(canvas.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(width, 80f);
        var label = go.AddComponent<Text>();
        label.text = text;
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = size;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = color;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        return label;
    }

    private static Slider CreateSettingsSlider(Transform parent, string name, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(560f, 34f);
        var background = go.AddComponent<Image>();
        background.color = new Color(0.12f, 0.15f, 0.16f, 1f);

        var fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(go.transform, false);
        var fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(5f, 5f);
        fillAreaRect.offsetMax = new Vector2(-5f, -5f);

        var fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = fillRect.offsetMax = Vector2.zero;
        var fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.72f, 0.58f, 0.30f, 1f);

        var slider = go.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        slider.direction = Slider.Direction.LeftToRight;
        slider.targetGraphic = background;
        slider.fillRect = fillRect;
        return slider;
    }

    private static Toggle CreateSettingsToggle(Transform parent, string name, Vector2 position)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(54f, 54f);
        var background = go.AddComponent<Image>();
        background.color = new Color(0.16f, 0.19f, 0.20f, 1f);

        var check = new GameObject("Checkmark");
        check.transform.SetParent(go.transform, false);
        var checkRect = check.AddComponent<RectTransform>();
        checkRect.anchorMin = Vector2.zero;
        checkRect.anchorMax = Vector2.one;
        checkRect.offsetMin = new Vector2(8f, 8f);
        checkRect.offsetMax = new Vector2(-8f, -8f);
        var checkImage = check.AddComponent<Image>();
        checkImage.color = new Color(0.78f, 0.66f, 0.39f, 1f);

        var toggle = go.AddComponent<Toggle>();
        toggle.targetGraphic = background;
        toggle.graphic = checkImage;
        toggle.isOn = true;
        return toggle;
    }

    private static Canvas CreateCanvas()
    {
        var go = new GameObject("OMEGA UI Canvas");
        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        go.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        go.AddComponent<GraphicRaycaster>();
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        return canvas;
    }

    private static Button CreateButton(Canvas canvas, string caption, Vector2 pos, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject("Button - " + caption);
        go.transform.SetParent(canvas.transform, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(440f, 88f);
        var image = go.AddComponent<Image>();
        image.color = new Color(0.10f, 0.16f, 0.17f, 0.94f);
        var button = go.AddComponent<Button>();
        button.onClick.AddListener(action);
        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        var labelRect = labelGo.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = labelRect.offsetMax = Vector2.zero;
        var label = labelGo.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.text = caption;
        label.fontSize = 34;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        return button;
    }

    private static void BuildIntro()
    {
        Begin("Intro");
        CreateCamera(new Vector3(0f, 3f, -11f), new Vector3(0f, 2f, 0f), 48f);
        Cube("PROJECT OMEGA metallic emblem placeholder", new Vector3(0f, 2.3f, 0f),
            new Vector3(4.5f, 2.1f, 0.35f), new Color(0.38f, 0.40f, 0.43f));
        var titleCanvas = CreateCanvas();
        CreateText(titleCanvas, "PROJECT OMEGA", new Vector2(0f, 250f), 76, new Color(0.88f, 0.82f, 0.62f));
        CreateText(titleCanvas, "الصقر  •  البرق", new Vector2(0f, -280f), 42, Color.white);
        var player = new GameObject("Intro Video Flow");
        var video = player.AddComponent<VideoPlayer>();
        video.playOnAwake = false;
        video.renderMode = VideoRenderMode.CameraNearPlane;
        video.targetCamera = Camera.main;
        var controller = player.AddComponent<OmegaIntroVideoController>();
        // Keep a visible skip path for mobile users once a real trailer clip is assigned.
        CreateButton(titleCanvas, "تخطي المقدمة", new Vector2(0f, -390f), controller.SkipIntro);
        // No video clip is bundled yet. Controller safely falls through to MainMenu.
        Save("Intro");
    }

    private static void BuildMainMenu()
    {
        Begin("MainMenu");
        CreateCamera(new Vector3(0f, 5f, -16f), new Vector3(0f, 2f, 0f), 52f);
        CreateGround(100f);
        Cube("Menu backdrop - command bunker", new Vector3(0f, 3f, 9f),
            new Vector3(28f, 8f, 1f), new Color(0.12f, 0.15f, 0.16f));
        Cube("Display platform", new Vector3(0f, 0.2f, 1f),
            new Vector3(12f, 0.4f, 6f), new Color(0.23f, 0.25f, 0.26f));
        var canvas = CreateCanvas();
        CreateText(canvas, "PROJECT OMEGA", new Vector2(0f, 380f), 82, new Color(0.86f, 0.78f, 0.57f));
        CreateText(canvas, "قيادة • تكتيك • ساحة معركة", new Vector2(0f, 300f), 32, Color.white);
        CreateButton(canvas, "دخول ساحة الانتظار", new Vector2(0f, 80f),
            () => SceneManager.LoadScene("Lobby"));
        CreateButton(canvas, "بدء المهمة الأولى", new Vector2(0f, -30f),
            () => SceneManager.LoadScene("Mission_01"));
        CreateButton(canvas, "خروج", new Vector2(0f, -140f), () => Application.Quit());

        var settingsRoot = new GameObject("Main Menu Settings Panel");
        settingsRoot.transform.SetParent(canvas.transform, false);
        var settingsRect = settingsRoot.AddComponent<RectTransform>();
        settingsRect.anchorMin = Vector2.zero;
        settingsRect.anchorMax = Vector2.one;
        settingsRect.offsetMin = settingsRect.offsetMax = Vector2.zero;
        var settingsBackground = settingsRoot.AddComponent<Image>();
        settingsBackground.color = new Color(0.025f, 0.035f, 0.04f, 0.97f);
        CreateText(settingsRoot.transform, "إعدادات PROJECT OMEGA", new Vector2(0f, 280f), 54, Color.white);
        CreateText(settingsRoot.transform, "مستوى الموسيقى", new Vector2(0f, 190f), 28, Color.white);
        CreateText(settingsRoot.transform, "مستوى المؤثرات", new Vector2(0f, 80f), 28, Color.white);
        CreateText(settingsRoot.transform, "الترجمة النصية", new Vector2(-210f, -65f), 28, Color.white);
        var musicSlider = CreateSettingsSlider(settingsRoot.transform, "Music Volume Slider", new Vector2(0f, 120f));
        var effectsSlider = CreateSettingsSlider(settingsRoot.transform, "Effects Volume Slider", new Vector2(0f, 10f));
        var subtitlesToggle = CreateSettingsToggle(settingsRoot.transform, "Subtitles Toggle", new Vector2(250f, -65f));
        var subtitlesPreview = CreateText(settingsRoot.transform, "الترجمة مفعلة", new Vector2(0f, -155f), 22, new Color(0.78f, 0.78f, 0.72f));
        CreateText(settingsRoot.transform, "جودة الرسوم ودقة التصيير", new Vector2(0f, -205f), 28, Color.white);
        var graphicsValue = CreateText(settingsRoot.transform, "HD", new Vector2(0f, -255f), 26, new Color(0.86f, 0.78f, 0.57f));
        CreateText(settingsRoot.transform, "معدل الإطارات", new Vector2(0f, -325f), 28, Color.white);
        var frameRateValue = CreateText(settingsRoot.transform, "60 FPS", new Vector2(0f, -375f), 26, new Color(0.86f, 0.78f, 0.57f));
        var displayInfo = CreateText(settingsRoot.transform, "دقة الشاشة", new Vector2(0f, -435f), 18, new Color(0.72f, 0.76f, 0.76f));
        var settingsObject = new GameObject("Omega Game Settings");
        var gameSettings = settingsObject.AddComponent<OmegaGameSettings>();
        gameSettings.enabled = false;
        var settingsSerialized = new SerializedObject(gameSettings);
        settingsSerialized.FindProperty("musicSlider").objectReferenceValue = musicSlider;
        settingsSerialized.FindProperty("effectsSlider").objectReferenceValue = effectsSlider;
        settingsSerialized.FindProperty("subtitlesToggle").objectReferenceValue = subtitlesToggle;
        settingsSerialized.FindProperty("subtitlesRoot").objectReferenceValue = subtitlesPreview.gameObject;
        settingsSerialized.ApplyModifiedPropertiesWithoutUndo();
        gameSettings.enabled = true;

        var graphicsSettings = settingsObject.AddComponent<OmegaGraphicsSettings>();
        var graphicsSerialized = new SerializedObject(graphicsSettings);
        graphicsSerialized.FindProperty("graphicsValueText").objectReferenceValue = graphicsValue;
        graphicsSerialized.FindProperty("frameRateValueText").objectReferenceValue = frameRateValue;
        graphicsSerialized.FindProperty("displayInfoText").objectReferenceValue = displayInfo;
        graphicsSerialized.ApplyModifiedPropertiesWithoutUndo();

        var advancedRoot = new GameObject("Advanced Graphics Settings Panel");
        advancedRoot.transform.SetParent(settingsRoot.transform, false);
        var advancedRect = advancedRoot.AddComponent<RectTransform>();
        advancedRect.anchorMin = Vector2.zero;
        advancedRect.anchorMax = Vector2.one;
        advancedRect.offsetMin = advancedRect.offsetMax = Vector2.zero;
        var advancedBackground = advancedRoot.AddComponent<Image>();
        advancedBackground.color = new Color(0.018f, 0.026f, 0.03f, 0.99f);
        CreateText(advancedRoot.transform, "إعدادات الرسوم المتقدمة", new Vector2(0f, 260f), 46, Color.white);
        var textureValue = CreateText(advancedRoot.transform, "مرتفع", new Vector2(0f, 165f), 24, Color.white);
        CreateText(advancedRoot.transform, "جودة الخامات", new Vector2(0f, 205f), 25, Color.white);
        var viewValue = CreateText(advancedRoot.transform, "بعيد", new Vector2(0f, 35f), 24, Color.white);
        CreateText(advancedRoot.transform, "مسافة الرؤية والتفاصيل", new Vector2(0f, 75f), 25, Color.white);
        var shadowValue = CreateText(advancedRoot.transform, "متوسط", new Vector2(0f, -95f), 24, Color.white);
        CreateText(advancedRoot.transform, "الظلال والمؤثرات", new Vector2(0f, -55f), 25, Color.white);
        var foliageValue = CreateText(advancedRoot.transform, "كثيف", new Vector2(0f, -225f), 24, Color.white);
        CreateText(advancedRoot.transform, "العشب والأشجار", new Vector2(0f, -185f), 25, Color.white);
        var advancedSerialized = new SerializedObject(graphicsSettings);
        advancedSerialized.FindProperty("textureValueText").objectReferenceValue = textureValue;
        advancedSerialized.FindProperty("viewValueText").objectReferenceValue = viewValue;
        advancedSerialized.FindProperty("shadowValueText").objectReferenceValue = shadowValue;
        advancedSerialized.FindProperty("foliageValueText").objectReferenceValue = foliageValue;
        advancedSerialized.ApplyModifiedPropertiesWithoutUndo();

        var previousGraphics = CreateButton(canvas, "السابق", new Vector2(-235f, -255f), graphicsSettings.PreviousGraphicsPreset);
        previousGraphics.transform.SetParent(settingsRoot.transform, false);
        var nextGraphics = CreateButton(canvas, "التالي", new Vector2(235f, -255f), graphicsSettings.NextGraphicsPreset);
        nextGraphics.transform.SetParent(settingsRoot.transform, false);
        var previousFrameRate = CreateButton(canvas, "السابق", new Vector2(-235f, -375f), graphicsSettings.PreviousFrameRate);
        previousFrameRate.transform.SetParent(settingsRoot.transform, false);
        var nextFrameRate = CreateButton(canvas, "التالي", new Vector2(235f, -375f), graphicsSettings.NextFrameRate);
        nextFrameRate.transform.SetParent(settingsRoot.transform, false);

        var openAdvanced = CreateButton(canvas, "إعدادات الرسوم المتقدمة", new Vector2(0f, -455f), () => advancedRoot.SetActive(true));
        openAdvanced.transform.SetParent(settingsRoot.transform, false);
        var autoGraphics = CreateButton(canvas, "ضبط الرسوم تلقائياً حسب الجهاز", new Vector2(0f, -525f), graphicsSettings.AutoDetectAndApply);
        autoGraphics.transform.SetParent(settingsRoot.transform, false);
        var closeSettings = CreateButton(canvas, "إغلاق الإعدادات", new Vector2(0f, -595f), () => settingsRoot.SetActive(false));
        closeSettings.transform.SetParent(settingsRoot.transform, false);

        Action bindAdvancedButton = null;
        var advancedRows = new[]
        {
            new { Y = 165f, Previous = (UnityEngine.Events.UnityAction)graphicsSettings.PreviousTextureQuality, Next = (UnityEngine.Events.UnityAction)graphicsSettings.NextTextureQuality },
            new { Y = 35f, Previous = (UnityEngine.Events.UnityAction)graphicsSettings.PreviousViewDistance, Next = (UnityEngine.Events.UnityAction)graphicsSettings.NextViewDistance },
            new { Y = -95f, Previous = (UnityEngine.Events.UnityAction)graphicsSettings.PreviousShadowDetail, Next = (UnityEngine.Events.UnityAction)graphicsSettings.NextShadowDetail },
            new { Y = -225f, Previous = (UnityEngine.Events.UnityAction)graphicsSettings.PreviousFoliageDensity, Next = (UnityEngine.Events.UnityAction)graphicsSettings.NextFoliageDensity }
        };
        foreach (var row in advancedRows)
        {
            var previous = CreateButton(canvas, "−", new Vector2(-235f, row.Y), row.Previous);
            previous.transform.SetParent(advancedRoot.transform, false);
            var next = CreateButton(canvas, "+", new Vector2(235f, row.Y), row.Next);
            next.transform.SetParent(advancedRoot.transform, false);
        }
        var closeAdvanced = CreateButton(canvas, "رجوع للإعدادات", new Vector2(0f, -340f), () => advancedRoot.SetActive(false));
        closeAdvanced.transform.SetParent(advancedRoot.transform, false);
        advancedRoot.SetActive(false);
        settingsRoot.SetActive(false);
        CreateButton(canvas, "الإعدادات", new Vector2(0f, -250f), () => settingsRoot.SetActive(true));
        Save("MainMenu");
    }

    private static void BuildLobby()
    {
        Begin("Lobby");
        CreateCamera(new Vector3(0f, 4.5f, -13f), new Vector3(0f, 1.8f, 0f), 55f);
        CreateGround(100f);
        Cube("Hangar rear wall", new Vector3(0f, 5f, 12f), new Vector3(35f, 10f, 1f),
            new Color(0.16f, 0.18f, 0.20f));
        var saqr = CreateLobbyCharacter("Saqr", "الصقر - greybox hero placeholder",
            new Vector3(-2.2f, 0f, 1f));
        var barq = CreateLobbyCharacter("Barq", "البرق - greybox hero placeholder",
            new Vector3(2.2f, 0f, 1f));
        var rosterGo = new GameObject("Omega Character Roster");
        var roster = rosterGo.AddComponent<OmegaCharacterRoster>();
        roster.showAllCharactersInLobby = true;
        roster.characters[0].characterRoot = saqr;
        roster.characters[1].characterRoot = barq;
        var canvas = CreateCanvas();
        CreateText(canvas, "ساحة انتظار PROJECT OMEGA", new Vector2(0f, 390f), 54, Color.white);
        CreateText(canvas, "الصقر — قائد الفريق          البرق — مساعد القائد",
            new Vector2(0f, 310f), 32, new Color(0.88f, 0.82f, 0.68f));
        CreateButton(canvas, "اختيار الصقر", new Vector2(-260f, -350f), roster.SelectSaqr);
        CreateButton(canvas, "اختيار البرق", new Vector2(260f, -350f), roster.SelectBarq);
        CreateButton(canvas, "ابدأ المهمة", new Vector2(0f, -350f),
            () => SceneManager.LoadScene("Mission_01"));
        Save("Lobby");
    }

    private static void BuildMission()
    {
        Begin("Mission_01");
        CreateGround(300f);
        CreateCamera(new Vector3(0f, 5f, -9f), new Vector3(0f, 1.5f, 0f), 65f);

        // Greybox urban block: road, sidewalks, buildings, cover and objective marker.
        Cube("Main asphalt road", new Vector3(0f, 0.01f, 25f), new Vector3(18f, 0.12f, 150f),
            new Color(0.10f, 0.11f, 0.12f));
        for (int i = 0; i < 12; i++)
        {
            float z = -45f + i * 13f;
            Cube("Road centre marking " + i, new Vector3(0f, 0.09f, z),
                new Vector3(0.22f, 0.02f, 5f), new Color(0.78f, 0.72f, 0.50f));
        }
        for (int i = 0; i < 14; i++)
        {
            float z = -55f + (i / 2) * 18f;
            float x = (i % 2 == 0) ? -19f : 19f;
            float height = 7f + (i % 4) * 2.5f;
            Cube("Urban building block " + i, new Vector3(x, height * 0.5f, z),
                new Vector3(16f, height, 14f), new Color(0.34f, 0.32f, 0.28f));
            Cube("Building roof " + i, new Vector3(x, height + 0.12f, z),
                new Vector3(16.4f, 0.25f, 14.4f), new Color(0.20f, 0.21f, 0.21f));
        }
        for (int i = 0; i < 8; i++)
        {
            float z = -24f + i * 12f;
            var coverBlock = Cube("Concrete cover " + i,
                new Vector3((i % 2 == 0) ? -7f : 7f, 1.1f, z),
                new Vector3(2.4f, 2.2f, 1.1f), new Color(0.38f, 0.39f, 0.38f));

            // Every concrete obstacle receives a reserved stand point on its
            // far side, giving both hostile AI and squad members real cover.
            var standPoint = new GameObject("Cover stand position " + i).transform;
            standPoint.SetParent(coverBlock.transform, false);
            standPoint.localPosition = new Vector3(0f, -0.1f, 1.45f);
            var coverPoint = coverBlock.AddComponent<CoverPoint>();
            var coverData = new SerializedObject(coverPoint);
            coverData.FindProperty("standPosition").objectReferenceValue = standPoint;
            coverData.ApplyModifiedPropertiesWithoutUndo();
        }

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player - Saqr character rig";
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1.05f, -35f);
        var collider = player.GetComponent<CapsuleCollider>();
        Object.DestroyImmediate(collider);
        GameObject saqrPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ProjectOmega/Characters/Saqr_Character.prefab");
        if (saqrPrefab != null)
        {
            GameObject visual = PrefabUtility.InstantiatePrefab(saqrPrefab) as GameObject;
            if (visual != null)
            {
                visual.name = "Saqr - Humanoid Visual Rig";
                visual.transform.SetParent(player.transform, false);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
                visual.transform.localScale = Vector3.one;
                Object.DestroyImmediate(player.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(player.GetComponent<MeshFilter>());
            }
        }
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerMovement>();
        var playerHealth = player.AddComponent<SoldierHealth>();
        player.AddComponent<SoldierInjuryEffects>();
        AddSoldierDamageHitboxes(player, true);
        player.AddComponent<SoldierBleedout>();
        var reviveInteractor = player.AddComponent<SoldierReviveInteractor>();
        var radioVoice = player.AddComponent<OmegaRadioVoiceController>();
        ConfigureCommanderReadyVoice(radioVoice);
        player.AddComponent<OmegaRadioEventBridge>();
        var fieldMedic = player.AddComponent<SoldierFieldMedic>();
        var playerTeam = player.AddComponent<TeamMember>();
        playerTeam.teamId = 1;
        playerTeam.isPlayerControlled = true;

        // Barq joins Saqr as an actual squad member with health, team identity,
        // tactical orders and a target-directed weapon.
        var barq = new GameObject("البرق - Squad Companion");
        barq.transform.position = new Vector3(-1.5f, 0f, -36.5f);
        var barqController = barq.AddComponent<CharacterController>();
        barqController.center = new Vector3(0f, 0.9f, 0f);
        barqController.height = 1.8f;
        barqController.radius = 0.45f;
        barq.AddComponent<SoldierBleedout>();
        var barqTeam = barq.AddComponent<TeamMember>();
        barqTeam.teamId = 1;
        var barqHealth = barq.AddComponent<SoldierHealth>();
        barq.AddComponent<SoldierInjuryEffects>();
        AddSoldierDamageHitboxes(barq, false);
        var barqPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ProjectOmega/Characters/Barq_Character.prefab");
        if (barqPrefab != null)
        {
            GameObject barqVisual = PrefabUtility.InstantiatePrefab(barqPrefab) as GameObject;
            if (barqVisual != null)
            {
                barqVisual.name = "Barq - Humanoid Visual Rig";
                barqVisual.transform.SetParent(barq.transform, false);
                barqVisual.transform.localPosition = Vector3.zero;
                barqVisual.transform.localRotation = Quaternion.identity;
                barqVisual.transform.localScale = Vector3.one;
            }
        }
        else
        {
            var barqPlaceholder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            barqPlaceholder.name = "Barq visual placeholder";
            barqPlaceholder.transform.SetParent(barq.transform, false);
            barqPlaceholder.transform.localPosition = Vector3.zero;
            Object.DestroyImmediate(barqPlaceholder.GetComponent<Collider>());
        }

        var barqWeaponRoot = new GameObject("Barq Rifle");
        barqWeaponRoot.transform.SetParent(barq.transform, false);
        barqWeaponRoot.transform.localPosition = new Vector3(0.3f, 1.15f, 0.35f);
        var barqRifleVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        barqRifleVisual.name = "Barq rifle receiver";
        barqRifleVisual.transform.SetParent(barqWeaponRoot.transform, false);
        barqRifleVisual.transform.localPosition = new Vector3(0f, 0f, 0.25f);
        barqRifleVisual.transform.localScale = new Vector3(0.14f, 0.16f, 0.58f);
        Object.DestroyImmediate(barqRifleVisual.GetComponent<Collider>());
        var barqMuzzle = new GameObject("Muzzle").transform;
        barqMuzzle.SetParent(barqWeaponRoot.transform, false);
        barqMuzzle.localPosition = new Vector3(0f, 0f, 0.72f);
        var barqWeapon = barqWeaponRoot.AddComponent<WeaponController>();
        var barqWeaponData = new SerializedObject(barqWeapon);
        barqWeaponData.FindProperty("aimOrigin").objectReferenceValue = barq.transform;
        barqWeaponData.FindProperty("muzzle").objectReferenceValue = barqMuzzle;
        barqWeaponData.FindProperty("damage").floatValue = 7f;
        barqWeaponData.FindProperty("shotsPerSecond").floatValue = 1.4f;
        barqWeaponData.FindProperty("magazineSize").intValue = 30;
        barqWeaponData.FindProperty("startingReserveAmmo").intValue = 180;
        barqWeaponData.ApplyModifiedPropertiesWithoutUndo();
        barq.AddComponent<SquadTacticalMember>();
        barq.AddComponent<OmegaAnimationEventBridge>();

        var squadOrders = player.AddComponent<SquadOrderController>();
        var squadData = new SerializedObject(squadOrders);
        squadData.FindProperty("squadLeader").objectReferenceValue = player.transform;
        var squadList = squadData.FindProperty("squadMembers");
        squadList.arraySize = 1;
        squadList.GetArrayElementAtIndex(0).objectReferenceValue = barq.transform;
        squadData.ApplyModifiedPropertiesWithoutUndo();

        var pivot = new GameObject("Camera Pivot").transform;
        pivot.SetParent(player.transform, false);
        pivot.localPosition = new Vector3(0f, 1.45f, 0f);
        var normalAnchor = new GameObject("Camera Normal Anchor").transform;
        normalAnchor.SetParent(player.transform, false);
        normalAnchor.localPosition = new Vector3(0f, 2.1f, -5.6f);
        normalAnchor.localRotation = Quaternion.Euler(10f, 0f, 0f);
        var aimAnchor = new GameObject("Camera Aim Anchor").transform;
        aimAnchor.SetParent(player.transform, false);
        aimAnchor.localPosition = new Vector3(0f, 1.75f, -2.8f);
        aimAnchor.localRotation = Quaternion.Euler(7f, 0f, 0f);
        var movement = player.GetComponent<PlayerMovement>();
        var movementSerialized = new SerializedObject(movement);
        movementSerialized.FindProperty("cameraPivot").objectReferenceValue = pivot;
        movementSerialized.ApplyModifiedPropertiesWithoutUndo();

        var camera = Camera.main;
        camera.transform.position = player.transform.position + new Vector3(0f, 2.1f, -5.6f);
        camera.transform.LookAt(player.transform.position + Vector3.up * 1.5f);
        var aim = camera.gameObject.AddComponent<ThirdPersonAimCamera>();
        aim.playerCamera = camera;
        aim.normalViewAnchor = normalAnchor;
        aim.aimViewAnchor = aimAnchor;

        // A separate vehicle camera driver takes over only while seated.
        var vehicleCamera = camera.gameObject.AddComponent<VehicleCameraRig>();
        vehicleCamera.enabled = false;
        var seatInteractor = player.AddComponent<VehicleSeatInteractor>();
        var seatControlRouter = player.AddComponent<VehicleSeatControlRouter>();
        var routerData = new SerializedObject(seatControlRouter);
        routerData.FindProperty("seatInteractor").objectReferenceValue = seatInteractor;
        routerData.ApplyModifiedPropertiesWithoutUndo();
        var interactorData = new SerializedObject(seatInteractor);
        interactorData.FindProperty("playerCamera").objectReferenceValue = null;
        interactorData.FindProperty("playerAimCamera").objectReferenceValue = aim;
        interactorData.ApplyModifiedPropertiesWithoutUndo();

        // Drivable 6x6 support truck: use the imported GLB when its importer is
        // available; keep a clearly named greybox fallback for structural tests.
        var truck = new GameObject("OMEGA 6x6 Support Truck");
        var truckTeam = truck.AddComponent<TeamMember>();
        truckTeam.teamId = 1;
        truck.transform.position = new Vector3(2.7f, 0.9f, -32f);
        var truckBody = truck.AddComponent<BoxCollider>();
        truckBody.center = new Vector3(0f, 0.15f, 0f);
        truckBody.size = new Vector3(2.5f, 1.8f, 4.8f);
        var truckRigidbody = truck.AddComponent<Rigidbody>();
        truckRigidbody.mass = 4200f;
        truckRigidbody.drag = 0.12f;
        truckRigidbody.angularDrag = 1.8f;
        var truckHealth = truck.AddComponent<VehicleHealth>();
        var truckController = truck.AddComponent<VehicleController>();
        var truckInput = truck.AddComponent<VehicleMobileInput>();
        var truckVisual = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ProjectOmega/Models/cargo-truck-6x6.glb");
        if (truckVisual != null)
        {
            GameObject model = PrefabUtility.InstantiatePrefab(truckVisual) as GameObject;
            if (model != null)
            {
                model.name = "Imported cargo-truck-6x6 visual";
                model.transform.SetParent(truck.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;
            }
        }
        else
        {
            var fallback = Cube("Truck visual placeholder - replace with imported 6x6 model",
                truck.transform.position + new Vector3(0f, 0.35f, 0f),
                new Vector3(2.3f, 1.25f, 4.3f), new Color(0.22f, 0.27f, 0.20f));
            fallback.transform.SetParent(truck.transform, true);
            Object.DestroyImmediate(fallback.GetComponent<Collider>());
        }

        var seatAnchor = new GameObject("Driver Seat Anchor").transform;
        seatAnchor.SetParent(truck.transform, false);
        seatAnchor.localPosition = new Vector3(0f, 0.8f, 0.35f);
        var exitAnchor = new GameObject("Driver Exit Anchor").transform;
        exitAnchor.SetParent(truck.transform, false);
        exitAnchor.localPosition = new Vector3(-2f, 0.15f, 0f);
        var truckSeat = truck.AddComponent<VehicleSeat>();
        var seatData = new SerializedObject(truckSeat);
        seatData.FindProperty("seatAnchor").objectReferenceValue = seatAnchor;
        seatData.FindProperty("exitAnchor").objectReferenceValue = exitAnchor;
        seatData.FindProperty("vehicleController").objectReferenceValue = truckController;
        seatData.FindProperty("mobileInput").objectReferenceValue = truckInput;
        seatData.FindProperty("vehicleCamera").objectReferenceValue = vehicleCamera;
        seatData.ApplyModifiedPropertiesWithoutUndo();

        var truckInteract = new SerializedObject(seatInteractor);
        truckInteract.FindProperty("interactionRadius").floatValue = 4.5f;
        truckInteract.FindProperty("vehicleLayers").intValue = ~0;
        truckInteract.FindProperty("requireLineOfSight").boolValue = false;
        truckInteract.ApplyModifiedPropertiesWithoutUndo();

        // Add the main battle tank, attack helicopter and jet fighter using
        // the repository's imported models, mobile flight/weapon controls and
        // the same safe seat-claim lifecycle as the support truck.
        RocketProjectile sharedRocket = EnsureRocketProjectilePrefab();
        CreateTankVehicle("OMEGA Main Battle Tank", "battle-tank.glb",
            new Vector3(-18f, 0.95f, -16f), vehicleCamera, sharedRocket);
        CreateAirVehicle("OMEGA Attack Helicopter", "attack-helicopter.glb",
            new Vector3(24f, 1.2f, 2f), true, vehicleCamera, sharedRocket);
        CreateAirVehicle("OMEGA Jet Fighter", "jet-fighter.glb",
            new Vector3(-30f, 1.0f, 28f), false, vehicleCamera, sharedRocket);

        // A starter rifle is wired into the weapon inventory and mobile HUD controls.
        var weaponRoot = new GameObject("Starter Rifle - greybox");
        weaponRoot.transform.SetParent(player.transform, false);
        weaponRoot.transform.localPosition = new Vector3(0.35f, 1.15f, 0.45f);
        var rifleBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
        rifleBody.name = "Rifle receiver";
        rifleBody.transform.SetParent(weaponRoot.transform, false);
        rifleBody.transform.localPosition = new Vector3(0f, 0f, 0.25f);
        rifleBody.transform.localScale = new Vector3(0.16f, 0.18f, 0.62f);
        var rifleBarrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rifleBarrel.name = "Rifle barrel";
        rifleBarrel.transform.SetParent(weaponRoot.transform, false);
        rifleBarrel.transform.localPosition = new Vector3(0f, 0.02f, 0.72f);
        rifleBarrel.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        rifleBarrel.transform.localScale = new Vector3(0.035f, 0.28f, 0.035f);
        var muzzle = new GameObject("Muzzle").transform;
        muzzle.SetParent(weaponRoot.transform, false);
        muzzle.localPosition = new Vector3(0f, 0f, 0.85f);

        // Authored grip frames let the runtime mount align the rifle to the
        // right palm and place the support-hand IK target on the foregrip.
        var rightGrip = new GameObject("RightHandGrip").transform;
        rightGrip.SetParent(weaponRoot.transform, false);
        rightGrip.localPosition = new Vector3(0f, -0.035f, 0.055f);
        var leftGrip = new GameObject("LeftHandGrip").transform;
        leftGrip.SetParent(weaponRoot.transform, false);
        leftGrip.localPosition = new Vector3(0f, -0.015f, 0.48f);
        var weapon = weaponRoot.AddComponent<WeaponController>();
        var weaponSerialized = new SerializedObject(weapon);
        weaponSerialized.FindProperty("aimOrigin").objectReferenceValue = pivot;
        weaponSerialized.FindProperty("muzzle").objectReferenceValue = muzzle;
        weaponSerialized.FindProperty("aimCamera").objectReferenceValue = camera;
        weaponSerialized.ApplyModifiedPropertiesWithoutUndo();
        Animator soldierAnimator = player.GetComponentInChildren<Animator>(true);
        if (soldierAnimator != null && soldierAnimator.isHuman)
        {
            OmegaWeaponMount weaponMount = soldierAnimator.GetComponent<OmegaWeaponMount>();
            if (weaponMount == null) weaponMount = soldierAnimator.gameObject.AddComponent<OmegaWeaponMount>();
            SerializedObject mountData = new SerializedObject(weaponMount);
            mountData.FindProperty("animator").objectReferenceValue = soldierAnimator;
            mountData.FindProperty("weaponRoot").objectReferenceValue = weaponRoot.transform;
            mountData.ApplyModifiedPropertiesWithoutUndo();

            OmegaAnimationEventBridge animationBridge =
                soldierAnimator.GetComponentInParent<OmegaAnimationEventBridge>();
            if (animationBridge != null)
            {
                SerializedObject bridgeData = new SerializedObject(animationBridge);
                bridgeData.FindProperty("animationDriver").objectReferenceValue =
                    soldierAnimator.GetComponent<OmegaAnimationDriver>();
                bridgeData.FindProperty("aimCamera").objectReferenceValue = aim;
                bridgeData.FindProperty("playerMovement").objectReferenceValue = movement;
                bridgeData.FindProperty("weaponController").objectReferenceValue = weapon;
                bridgeData.FindProperty("soldierHealth").objectReferenceValue = player.GetComponent<SoldierHealth>();
                bridgeData.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        var inventory = player.AddComponent<WeaponInventory>();
        var inventorySerialized = new SerializedObject(inventory);
        var weaponList = inventorySerialized.FindProperty("weapons");
        weaponList.arraySize = 1;
        weaponList.GetArrayElementAtIndex(0).objectReferenceValue = weapon;
        inventorySerialized.ApplyModifiedPropertiesWithoutUndo();

        var mobileInput = player.AddComponent<MobileCombatInput>();
        mobileInput.playerMovement = movement;
        mobileInput.aimCamera = aim;
        mobileInput.weaponController = weapon;
        mobileInput.weaponInventory = inventory;
        mobileInput.fieldMedic = fieldMedic;
        var mobileInputData = new SerializedObject(mobileInput);
        mobileInputData.FindProperty("reviveInteractor").objectReferenceValue = reviveInteractor;
        mobileInputData.ApplyModifiedPropertiesWithoutUndo();

        // A nearby medical supply pickup exercises the field-medic inventory loop.
        var medicalPickup = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        medicalPickup.name = "Medical supply pickup";
        medicalPickup.transform.position = new Vector3(-2.5f, 0.45f, -29f);
        medicalPickup.transform.localScale = new Vector3(0.65f, 0.45f, 0.65f);
        medicalPickup.GetComponent<Collider>().isTrigger = true;
        medicalPickup.AddComponent<CombatSupplyPickup>();

        var missionRoot = new GameObject("Mission Director");
        var director = missionRoot.AddComponent<MissionDirector>();
        var directorSerialized = new SerializedObject(director);
        directorSerialized.FindProperty("missionKey").stringValue = "mission_01";
        directorSerialized.FindProperty("requiredObjectives").intValue = 2;
        directorSerialized.FindProperty("restoreProgressOnStart").boolValue = false;
        directorSerialized.ApplyModifiedPropertiesWithoutUndo();

        // Unified environment stack: the day/night cycle owns sun intensity,
        // while weather blends ambient light and controls precipitation/audio.
        GameObject sunObject = GameObject.Find("OMEGA - Directional Sun");
        var sun = sunObject != null
            ? sunObject.GetComponent<Light>()
            : Object.FindObjectOfType<Light>();
        var dayNight = missionRoot.AddComponent<DayNightCycle>();
        dayNight.sun = sun;
        dayNight.timeOfDay = 9.5f;
        dayNight.fullDayLengthMinutes = 24f;
        dayNight.runCycle = true;

        var weather = missionRoot.AddComponent<WorldWeatherController>();
        weather.sun = sun;
        weather.controlSunLighting = false;
        var weatherAudio = missionRoot.AddComponent<AudioSource>();
        weatherAudio.playOnAwake = false;
        weather.weatherAudio = weatherAudio;

        var rainObject = new GameObject("Weather - Rain Volume");
        rainObject.transform.SetParent(player.transform, false);
        rainObject.transform.localPosition = new Vector3(0f, 18f, 0f);
        rainObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var rainParticles = rainObject.AddComponent<ParticleSystem>();
        var rainMain = rainParticles.main;
        rainMain.loop = true;
        rainMain.startLifetime = 1.2f;
        rainMain.startSpeed = 22f;
        rainMain.startSize = 0.035f;
        rainMain.maxParticles = 1600;
        rainMain.simulationSpace = ParticleSystemSimulationSpace.World;
        var rainEmission = rainParticles.emission;
        rainEmission.rateOverTime = 650f;
        var rainShape = rainParticles.shape;
        rainShape.shapeType = ParticleSystemShapeType.Box;
        rainShape.scale = new Vector3(120f, 1f, 120f);
        weather.rainParticles = rainParticles;

        var snowObject = new GameObject("Weather - Snow Volume");
        snowObject.transform.SetParent(player.transform, false);
        snowObject.transform.localPosition = new Vector3(0f, 16f, 0f);
        snowObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var snowParticles = snowObject.AddComponent<ParticleSystem>();
        var snowMain = snowParticles.main;
        snowMain.loop = true;
        snowMain.startLifetime = 5f;
        snowMain.startSpeed = 2.5f;
        snowMain.startSize = 0.08f;
        snowMain.gravityModifier = 0.35f;
        snowMain.maxParticles = 900;
        snowMain.simulationSpace = ParticleSystemSimulationSpace.World;
        var snowEmission = snowParticles.emission;
        snowEmission.rateOverTime = 75f;
        var snowShape = snowParticles.shape;
        snowShape.shapeType = ParticleSystemShapeType.Box;
        snowShape.scale = new Vector3(120f, 1f, 120f);
        weather.snowParticles = snowParticles;

        var objective = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        objective.name = "Mission objective - capture zone";
        objective.transform.position = new Vector3(0f, 0.12f, 45f);
        objective.transform.localScale = new Vector3(5f, 0.12f, 5f);
        var objectiveCollider = objective.GetComponent<Collider>();
        objectiveCollider.isTrigger = true;
        var capture = objective.AddComponent<MissionCaptureZone>();
        var captureSerialized = new SerializedObject(capture);
        captureSerialized.FindProperty("missionDirector").objectReferenceValue = director;
        captureSerialized.FindProperty("objectiveId").stringValue = "secure_sector_alpha";
        captureSerialized.ApplyModifiedPropertiesWithoutUndo();

        // One hostile target validates the damage pipeline in the greybox mission.
        var hostile = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hostile.name = "Hostile target - combat test dummy";
        Object.DestroyImmediate(hostile.GetComponent<CapsuleCollider>());
        hostile.AddComponent<CharacterController>();
        hostile.transform.position = new Vector3(2.5f, 1f, -3f);
        hostile.AddComponent<SoldierHealth>();
        hostile.AddComponent<SoldierInjuryEffects>();
        AddSoldierDamageHitboxes(hostile, true);
        var hostileTeam = hostile.AddComponent<TeamMember>();
        hostileTeam.teamId = 2;
        var hostileWeaponRoot = new GameObject("Hostile Rifle");
        hostileWeaponRoot.transform.SetParent(hostile.transform, false);
        hostileWeaponRoot.transform.localPosition = new Vector3(0.25f, 1.1f, 0.4f);
        var hostileRifleBody = GameObject.CreatePrimitive(PrimitiveType.Cube);
        hostileRifleBody.name = "Hostile rifle receiver";
        hostileRifleBody.transform.SetParent(hostileWeaponRoot.transform, false);
        hostileRifleBody.transform.localPosition = new Vector3(0f, 0f, 0.25f);
        hostileRifleBody.transform.localScale = new Vector3(0.15f, 0.16f, 0.6f);
        var hostileMuzzle = new GameObject("Muzzle").transform;
        hostileMuzzle.SetParent(hostileWeaponRoot.transform, false);
        hostileMuzzle.localPosition = new Vector3(0f, 0f, 0.75f);
        var hostileWeapon = hostileWeaponRoot.AddComponent<WeaponController>();
        var hostileWeaponSerialized = new SerializedObject(hostileWeapon);
        hostileWeaponSerialized.FindProperty("aimOrigin").objectReferenceValue = hostile.transform;
        hostileWeaponSerialized.FindProperty("muzzle").objectReferenceValue = hostileMuzzle;
        hostileWeaponSerialized.FindProperty("damage").floatValue = 8f;
        hostileWeaponSerialized.FindProperty("shotsPerSecond").floatValue = 0.8f;
        hostileWeaponSerialized.FindProperty("magazineSize").intValue = 60;
        hostileWeaponSerialized.FindProperty("startingReserveAmmo").intValue = 240;
        hostileWeaponSerialized.ApplyModifiedPropertiesWithoutUndo();
        hostile.AddComponent<SoldierCoverController>();
        var hostileAI = hostile.AddComponent<EnemyAI>();
        var hostileAISerialized = new SerializedObject(hostileAI);
        hostileAISerialized.FindProperty("rangedWeapon").objectReferenceValue = hostileWeapon;
        hostileAISerialized.FindProperty("detectionRange").floatValue = 38f;
        hostileAISerialized.FindProperty("attackRange").floatValue = 16f;
        hostileAISerialized.ApplyModifiedPropertiesWithoutUndo();
        // Add two additional riflemen so the shared-alert logic operates
        // across a real three-soldier hostile fireteam rather than one dummy.
        GameObject hostileBravo = CreateHostileRifleman("Hostile Squad - Bravo",
            "infantry-soldier.glb", new Vector3(-5f, 1f, 2f), 2, 9f, 1.05f);
        GameObject hostileCharlie = CreateHostileRifleman("Hostile Squad - Charlie",
            "combat-engineer.glb", new Vector3(7f, 1f, 8f), 2, 7f, 0.85f);

        // Two distant spawn lanes deliver a single reinforcement wave after
        // the hostile fireteam confirms the player's position.
        WorldSpawnPoint reinforcementWest = CreateEnemySpawnPoint(
            "Enemy Reinforcement West", new Vector3(-48f, 1f, 25f), 2);
        WorldSpawnPoint reinforcementEast = CreateEnemySpawnPoint(
            "Enemy Reinforcement East", new Vector3(48f, 1f, 25f), 2);

        GameObject reinforcementPrefabA = EnsureHostileReinforcementPrefab(
            "Enemy_Reinforcement_Infantry", "infantry-soldier.glb", 8f, 1f);
        GameObject reinforcementPrefabB = EnsureHostileReinforcementPrefab(
            "Enemy_Reinforcement_Engineer", "combat-engineer.glb", 7f, 0.9f);

        var reinforcementSpawner = missionRoot.AddComponent<MissionWaveSpawner>();
        var waveData = new SerializedObject(reinforcementSpawner);
        waveData.FindProperty("startFirstWaveOnEnable").boolValue = false;
        waveData.FindProperty("requireAllEnemiesDefeated").boolValue = true;
        var spawnPointsData = waveData.FindProperty("spawnPoints");
        spawnPointsData.arraySize = 2;
        spawnPointsData.GetArrayElementAtIndex(0).objectReferenceValue = reinforcementWest;
        spawnPointsData.GetArrayElementAtIndex(1).objectReferenceValue = reinforcementEast;
        var waves = waveData.FindProperty("waves");
        waves.arraySize = 1;
        var firstWave = waves.GetArrayElementAtIndex(0);
        firstWave.FindPropertyRelative("enemyCount").intValue = 2;
        firstWave.FindPropertyRelative("spawnInterval").floatValue = 2f;
        firstWave.FindPropertyRelative("delayBeforeWave").floatValue = 4f;
        var enemyPrefabs = firstWave.FindPropertyRelative("enemyPrefabs");
        enemyPrefabs.arraySize = 2;
        enemyPrefabs.GetArrayElementAtIndex(0).objectReferenceValue = reinforcementPrefabA;
        enemyPrefabs.GetArrayElementAtIndex(1).objectReferenceValue = reinforcementPrefabB;
        waveData.ApplyModifiedPropertiesWithoutUndo();

        var enemyAwareness = missionRoot.AddComponent<EnemySquadAwareness>();
        enemyAwareness.SetReinforcementSpawner(reinforcementSpawner);
        var awarenessData = new SerializedObject(enemyAwareness);
        awarenessData.FindProperty("reinforcementSpawner").objectReferenceValue = reinforcementSpawner;
        awarenessData.ApplyModifiedPropertiesWithoutUndo();

        // The objective includes the original fireteam and dynamically adds
        // reinforcement soldiers; it cannot complete before the wave is cleared.
        var squadElimination = missionRoot.AddComponent<MissionEnemySquadEliminationObjective>();
        squadElimination.Configure(new[]
        {
            hostile.GetComponent<SoldierHealth>(),
            hostileBravo.GetComponent<SoldierHealth>(),
            hostileCharlie.GetComponent<SoldierHealth>()
        }, director, "eliminate_hostile_fireteam");
        squadElimination.SetReinforcementSpawner(reinforcementSpawner);
        var eliminationData = new SerializedObject(squadElimination);
        eliminationData.FindProperty("reinforcementSpawner").objectReferenceValue = reinforcementSpawner;
        eliminationData.ApplyModifiedPropertiesWithoutUndo();

        var canvas = CreateCanvas();
        CreateRadioSubtitleUI(canvas, radioVoice);
        CreateVehicleSeatStatusUI(canvas, seatInteractor);
        CreateButton(canvas, "الفريق: اتبعني", new Vector2(-430f, 335f),
            squadOrders.OrderFollow);
        CreateButton(canvas, "الفريق: تمركز", new Vector2(-430f, 270f),
            squadOrders.OrderDefendCurrentPositions);
        CreateButton(canvas, "الفريق: هاجم", new Vector2(-430f, 205f),
            squadOrders.OrderAttackNearestEnemy);
        CreateButton(canvas, "دخول / خروج المركبة", new Vector2(-430f, -340f),
            seatInteractor.EnterOrExit);
        CreateMissionTouchControls(canvas, mobileInput, pivot, player.transform, seatInteractor, seatControlRouter);

        var deathRoot = new GameObject("Player Defeated Overlay");
        deathRoot.transform.SetParent(canvas.transform, false);
        var deathRect = deathRoot.AddComponent<RectTransform>();
        deathRect.anchorMin = Vector2.zero;
        deathRect.anchorMax = Vector2.one;
        deathRect.offsetMin = deathRect.offsetMax = Vector2.zero;
        var deathBackground = deathRoot.AddComponent<Image>();
        deathBackground.color = new Color(0.04f, 0.015f, 0.015f, 0.94f);
        var deathTitle = CreateText(deathRoot.transform, "تم القضاء على الجندي",
            new Vector2(0f, 130f), 56, new Color(0.95f, 0.68f, 0.62f));
        var retryButton = CreateButton(canvas, "إعادة المحاولة", new Vector2(0f, 35f), () => { });
        var deathMenuButton = CreateButton(canvas, "القائمة الرئيسية", new Vector2(0f, -75f), () => { });
        retryButton.transform.SetParent(deathRoot.transform, false);
        deathMenuButton.transform.SetParent(deathRoot.transform, false);
        var deathController = player.AddComponent<OmegaPlayerDeathController>();
        deathController.enabled = false;
        var deathSerialized = new SerializedObject(deathController);
        deathSerialized.FindProperty("playerHealth").objectReferenceValue = player.GetComponent<SoldierHealth>();
        deathSerialized.FindProperty("deathRoot").objectReferenceValue = deathRoot;
        deathSerialized.FindProperty("deathText").objectReferenceValue = deathTitle;
        var controls = deathSerialized.FindProperty("controlsToDisable");
        controls.arraySize = 2;
        controls.GetArrayElementAtIndex(0).objectReferenceValue = movement;
        controls.GetArrayElementAtIndex(1).objectReferenceValue = mobileInput;
        deathSerialized.ApplyModifiedPropertiesWithoutUndo();
        retryButton.onClick.AddListener(deathController.RetryMission);
        deathMenuButton.onClick.AddListener(deathController.ReturnToMainMenu);
        deathController.enabled = true;
        deathRoot.SetActive(false);

        CreateText(canvas, "المهمة 01 — تأمين القطاع", new Vector2(0f, 380f), 48, Color.white);
        CreateText(canvas, "اقضِ على المقاتل المعادي ثم أمّن منطقة القطاع",
            new Vector2(0f, -370f), 22, new Color(1f, 0.82f, 0.62f));

        var healthLabel = CreateCompactText(canvas, "الصحة: 100", new Vector2(-760f, 380f), 28, Color.white);
        var magazineLabel = CreateCompactText(canvas, "الذخيرة: 30", new Vector2(760f, 380f), 28, Color.white);
        var reserveLabel = CreateCompactText(canvas, "احتياطي: 90", new Vector2(760f, 335f), 24, Color.white);
        var progressLabel = CreateCompactText(canvas, "الأهداف: 0 / 2", new Vector2(0f, 285f), 28, Color.white, 520f);
        var hudRoot = new GameObject("Omega HUD Controller");
        var hud = hudRoot.AddComponent<OmegaHUDController>();
        hud.enabled = false;
        var hudSerialized = new SerializedObject(hud);
        hudSerialized.FindProperty("soldierHealth").objectReferenceValue = player.GetComponent<SoldierHealth>();
        hudSerialized.FindProperty("weapon").objectReferenceValue = weapon;
        hudSerialized.FindProperty("weaponInventory").objectReferenceValue = inventory;
        hudSerialized.FindProperty("mission").objectReferenceValue = director;
        hudSerialized.FindProperty("healthText").objectReferenceValue = healthLabel;
        hudSerialized.FindProperty("magazineText").objectReferenceValue = magazineLabel;
        hudSerialized.FindProperty("reserveAmmoText").objectReferenceValue = reserveLabel;
        hudSerialized.FindProperty("missionProgressText").objectReferenceValue = progressLabel;
        hudSerialized.ApplyModifiedPropertiesWithoutUndo();
        hud.enabled = true;

        // Pause overlay and touch-friendly pause/resume navigation.
        var pauseRoot = new GameObject("Pause Overlay");
        pauseRoot.transform.SetParent(canvas.transform, false);
        var pauseRect = pauseRoot.AddComponent<RectTransform>();
        pauseRect.anchorMin = Vector2.zero;
        pauseRect.anchorMax = Vector2.one;
        pauseRect.offsetMin = pauseRect.offsetMax = Vector2.zero;
        var pauseBackground = pauseRoot.AddComponent<Image>();
        pauseBackground.color = new Color(0.015f, 0.02f, 0.025f, 0.92f);
        CreateText(pauseRoot.transform, "إيقاف مؤقت", new Vector2(0f, 180f), 54, Color.white);

        // Quick environment presets are available from the pause overlay for
        // mission testing and replay variation.
        var clearWeatherButton = CreateButton(canvas, "صحو", new Vector2(-400f, -170f),
            () => weather.SetWeather(WorldWeatherController.WeatherType.Clear, 0f));
        var rainWeatherButton = CreateButton(canvas, "مطر", new Vector2(-200f, -170f),
            () => weather.SetWeather(WorldWeatherController.WeatherType.Rain, 0.65f));
        var stormWeatherButton = CreateButton(canvas, "عاصفة", new Vector2(0f, -170f),
            () => weather.SetWeather(WorldWeatherController.WeatherType.Storm, 0.9f));
        var fogWeatherButton = CreateButton(canvas, "ضباب", new Vector2(200f, -170f),
            () => weather.SetWeather(WorldWeatherController.WeatherType.Fog, 0.75f));
        var snowWeatherButton = CreateButton(canvas, "ثلج", new Vector2(400f, -170f),
            () => weather.SetWeather(WorldWeatherController.WeatherType.Snow, 0.7f));
        var morningButton = CreateButton(canvas, "الصباح", new Vector2(-180f, -250f),
            () => dayNight.SetTime(8f));
        var nightButton = CreateButton(canvas, "الليل", new Vector2(180f, -250f),
            () => dayNight.SetTime(21f));
        foreach (Button environmentButton in new[] { clearWeatherButton, rainWeatherButton,
                     stormWeatherButton, fogWeatherButton, snowWeatherButton, morningButton, nightButton })
            environmentButton.transform.SetParent(pauseRoot.transform, false);

        CreateText(pauseRoot.transform, "لغة الاتصالات اللاسلكية",
            new Vector2(0f, -315f), 26, Color.white);
        var arabicVoiceButton = CreateButton(canvas, "العربية", new Vector2(-220f, -390f),
            () => { radioVoice.SetArabic(); radioVoice.PlayCommanderReady(); });
        var turkishVoiceButton = CreateButton(canvas, "Türkçe", new Vector2(0f, -390f),
            () => { radioVoice.SetTurkish(); radioVoice.PlayCommanderReady(); });
        var englishVoiceButton = CreateButton(canvas, "English", new Vector2(220f, -390f),
            () => { radioVoice.SetEnglish(); radioVoice.PlayCommanderReady(); });
        arabicVoiceButton.transform.SetParent(pauseRoot.transform, false);
        turkishVoiceButton.transform.SetParent(pauseRoot.transform, false);
        englishVoiceButton.transform.SetParent(pauseRoot.transform, false);

        var pauseController = new GameObject("Omega Pause Controller").AddComponent<OmegaPauseController>();
        var pauseSerialized = new SerializedObject(pauseController);
        pauseSerialized.FindProperty("pauseRoot").objectReferenceValue = pauseRoot;
        pauseSerialized.FindProperty("allowEscapeKey").boolValue = false;
        pauseSerialized.ApplyModifiedPropertiesWithoutUndo();
        var resumeButton = CreateButton(canvas, "متابعة اللعب", new Vector2(0f, 60f), pauseController.Resume);
        var returnButton = CreateButton(canvas, "القائمة الرئيسية", new Vector2(0f, -60f),
            () => pauseController.QuitToMainMenu("MainMenu"));
        resumeButton.transform.SetParent(pauseRoot.transform, false);
        returnButton.transform.SetParent(pauseRoot.transform, false);
        pauseRoot.SetActive(false);
        CreateButton(canvas, "إيقاف", new Vector2(-760f, 360f), pauseController.Pause);

        var completionRoot = new GameObject("Mission Complete Overlay");
        completionRoot.transform.SetParent(canvas.transform, false);
        var completionRect = completionRoot.AddComponent<RectTransform>();
        completionRect.anchorMin = Vector2.zero;
        completionRect.anchorMax = Vector2.one;
        completionRect.offsetMin = completionRect.offsetMax = Vector2.zero;
        var completionBackground = completionRoot.AddComponent<Image>();
        completionBackground.color = new Color(0.015f, 0.035f, 0.025f, 0.94f);
        var completionTitle = CreateText(completionRoot.transform,
            "تم تأمين القطاع بنجاح", new Vector2(0f, 130f), 58, new Color(0.88f, 0.82f, 0.62f));
        var completionButton = CreateButton(canvas, "العودة إلى القائمة الرئيسية",
            new Vector2(0f, -40f), () => { });
        completionButton.transform.SetParent(completionRoot.transform, false);
        var completionController = new GameObject("Omega Mission Completion UI")
            .AddComponent<OmegaMissionCompletionUI>();
        completionController.enabled = false;
        var completionSerialized = new SerializedObject(completionController);
        completionSerialized.FindProperty("missionDirector").objectReferenceValue = director;
        completionSerialized.FindProperty("completionRoot").objectReferenceValue = completionRoot;
        completionSerialized.FindProperty("completionText").objectReferenceValue = completionTitle;
        completionSerialized.ApplyModifiedPropertiesWithoutUndo();
        completionButton.onClick.AddListener(completionController.ReturnToMainMenu);
        completionController.enabled = true;
        completionRoot.SetActive(false);

        Save("Mission_01");
    }

    private static WorldSpawnPoint CreateEnemySpawnPoint(string spawnName,
        Vector3 position, int teamId)
    {
        var spawnRoot = new GameObject(spawnName);
        spawnRoot.transform.position = position;
        var point = spawnRoot.AddComponent<WorldSpawnPoint>();
        point.kind = WorldSpawnPoint.SpawnKind.Enemy;
        point.spawnId = spawnName.Replace(" ", "_").ToLowerInvariant();
        point.teamId = teamId;
        point.available = true;
        return point;
    }

    private static GameObject EnsureHostileReinforcementPrefab(string prefabName,
        string modelFile, float damage, float shotsPerSecond)
    {
        const string folder = "Assets/ProjectOmega/Prefabs";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/ProjectOmega", "Prefabs");

        string path = folder + "/" + prefabName + ".prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        GameObject preview = CreateHostileRifleman(prefabName, modelFile,
            Vector3.zero, 2, damage, shotsPerSecond);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(preview, path);
        Object.DestroyImmediate(preview);
        AssetDatabase.Refresh();

        if (prefab == null)
            Debug.LogError("PROJECT OMEGA failed to create reinforcement prefab: " + path);
        return prefab;
    }

    private static GameObject CreateHostileRifleman(string objectName, string modelFile,
        Vector3 position, int teamId, float damage, float shotsPerSecond)
    {
        var hostile = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hostile.name = objectName;
        Object.DestroyImmediate(hostile.GetComponent<CapsuleCollider>());
        hostile.AddComponent<CharacterController>();
        hostile.transform.position = position;

        hostile.AddComponent<SoldierHealth>();
        hostile.AddComponent<SoldierInjuryEffects>();
        AddSoldierDamageHitboxes(hostile, true);

        var team = hostile.AddComponent<TeamMember>();
        team.teamId = teamId;
        team.callSign = objectName;

        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ProjectOmega/Models/" + modelFile);
        if (modelAsset != null)
        {
            GameObject visual = PrefabUtility.InstantiatePrefab(modelAsset) as GameObject;
            if (visual != null)
            {
                visual.name = "Imported hostile soldier visual";
                visual.transform.SetParent(hostile.transform, false);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
                visual.transform.localScale = Vector3.one;
                Object.DestroyImmediate(hostile.GetComponent<MeshRenderer>());
                Object.DestroyImmediate(hostile.GetComponent<MeshFilter>());
            }
        }

        var weaponRoot = new GameObject("Hostile Rifle");
        weaponRoot.transform.SetParent(hostile.transform, false);
        weaponRoot.transform.localPosition = new Vector3(0.25f, 1.1f, 0.4f);

        var receiver = GameObject.CreatePrimitive(PrimitiveType.Cube);
        receiver.name = "Hostile rifle receiver";
        receiver.transform.SetParent(weaponRoot.transform, false);
        receiver.transform.localPosition = new Vector3(0f, 0f, 0.25f);
        receiver.transform.localScale = new Vector3(0.15f, 0.16f, 0.6f);
        Object.DestroyImmediate(receiver.GetComponent<Collider>());

        var muzzle = new GameObject("Muzzle").transform;
        muzzle.SetParent(weaponRoot.transform, false);
        muzzle.localPosition = new Vector3(0f, 0f, 0.75f);

        var weapon = weaponRoot.AddComponent<WeaponController>();
        var weaponData = new SerializedObject(weapon);
        weaponData.FindProperty("aimOrigin").objectReferenceValue = hostile.transform;
        weaponData.FindProperty("muzzle").objectReferenceValue = muzzle;
        weaponData.FindProperty("damage").floatValue = damage;
        weaponData.FindProperty("shotsPerSecond").floatValue = shotsPerSecond;
        weaponData.FindProperty("magazineSize").intValue = 45;
        weaponData.FindProperty("startingReserveAmmo").intValue = 225;
        weaponData.ApplyModifiedPropertiesWithoutUndo();

        hostile.AddComponent<SoldierCoverController>();
        var ai = hostile.AddComponent<EnemyAI>();
        var aiData = new SerializedObject(ai);
        aiData.FindProperty("rangedWeapon").objectReferenceValue = weapon;
        aiData.FindProperty("detectionRange").floatValue = 52f;
        aiData.FindProperty("attackRange").floatValue = 18f;
        aiData.FindProperty("stopDistance").floatValue = 11f;
        aiData.FindProperty("moveSpeed").floatValue = 1.9f;
        aiData.FindProperty("attackInterval").floatValue = 1.8f;
        aiData.ApplyModifiedPropertiesWithoutUndo();

        return hostile;
    }

    private static RocketProjectile EnsureRocketProjectilePrefab()
    {
        const string folder = "Assets/ProjectOmega/Prefabs";
        const string path = folder + "/Omega_Rocket.prefab";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/ProjectOmega", "Prefabs");

        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null)
        {
            RocketProjectile existingProjectile = existing.GetComponent<RocketProjectile>();
            if (existingProjectile != null) return existingProjectile;
        }

        GameObject rocket = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        rocket.name = "OMEGA Guided Rocket";
        rocket.transform.localScale = Vector3.one * 0.28f;
        var body = rocket.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.mass = 12f;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        var projectile = rocket.AddComponent<RocketProjectile>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(rocket, path);
        Object.DestroyImmediate(rocket);
        AssetDatabase.Refresh();
        return prefab != null ? prefab.GetComponent<RocketProjectile>() : projectile;
    }

    private static void CreateTankVehicle(string objectName, string modelFile,
        Vector3 position, VehicleCameraRig cameraRig, RocketProjectile projectilePrefab)
    {
        var tank = new GameObject(objectName);
        var tankTeam = tank.AddComponent<TeamMember>();
        tankTeam.teamId = 1;
        tank.transform.position = position;

        var collider = tank.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.65f, 0f);
        collider.size = new Vector3(3.5f, 1.7f, 7.2f);

        var body = tank.AddComponent<Rigidbody>();
        body.mass = 32000f;
        body.drag = 0.18f;
        body.angularDrag = 2.2f;

        var health = tank.AddComponent<VehicleHealth>();
        var healthData = new SerializedObject(health);
        healthData.FindProperty("maximumHealth").floatValue = 1800f;
        healthData.ApplyModifiedPropertiesWithoutUndo();

        var vehicle = tank.AddComponent<VehicleController>();
        var vehicleData = new SerializedObject(vehicle);
        vehicleData.FindProperty("acceleration").floatValue = 11f;
        vehicleData.FindProperty("maxSpeed").floatValue = 15f;
        vehicleData.FindProperty("steeringSpeed").floatValue = 30f;
        vehicleData.FindProperty("braking").floatValue = 38f;
        vehicleData.ApplyModifiedPropertiesWithoutUndo();

        var mobileInput = tank.AddComponent<VehicleMobileInput>();

        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ProjectOmega/Models/" + modelFile);
        GameObject model = null;
        if (modelAsset != null)
        {
            model = PrefabUtility.InstantiatePrefab(modelAsset) as GameObject;
            if (model != null)
            {
                model.name = "Imported battle tank visual";
                model.transform.SetParent(tank.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;
            }
        }

        Transform searchRoot = model != null ? model.transform : tank.transform;
        Transform turret = FindNamedDescendant(searchRoot, "turret", "tower");
        if (turret == null)
        {
            turret = new GameObject("Turret Yaw Pivot").transform;
            turret.SetParent(searchRoot, false);
            turret.localPosition = new Vector3(0f, 1.25f, 0f);
        }

        Transform barrel = FindNamedDescendant(turret, "barrel", "cannon", "main_gun");
        if (barrel == null)
        {
            barrel = new GameObject("Cannon Barrel Pitch Pivot").transform;
            barrel.SetParent(turret, false);
            barrel.localPosition = new Vector3(0f, 0.35f, 1.1f);
        }

        Transform muzzle = FindNamedDescendant(barrel, "muzzle", "barrel_end");
        if (muzzle == null)
        {
            muzzle = new GameObject("Cannon Muzzle").transform;
            muzzle.SetParent(barrel, false);
            muzzle.localPosition = new Vector3(0f, 0f, 3.2f);
        }

        var turretController = tank.AddComponent<TankTurretController>();
        var turretData = new SerializedObject(turretController);
        turretData.FindProperty("turretYawPivot").objectReferenceValue = turret;
        turretData.FindProperty("barrelPitchPivot").objectReferenceValue = barrel;
        turretData.FindProperty("muzzle").objectReferenceValue = muzzle;
        turretData.FindProperty("projectilePrefab").objectReferenceValue = projectilePrefab;
        turretData.ApplyModifiedPropertiesWithoutUndo();

        var combatInput = tank.AddComponent<VehicleCombatInput>();
        var combatData = new SerializedObject(combatInput);
        combatData.FindProperty("tankCannon").objectReferenceValue = turretController;
        combatData.ApplyModifiedPropertiesWithoutUndo();
        combatInput.SetControlsEnabled(false);
        combatInput.enabled = false;

        var seatAnchor = new GameObject("Tank Driver Seat Anchor").transform;
        seatAnchor.SetParent(tank.transform, false);
        seatAnchor.localPosition = new Vector3(0f, 1.45f, -0.55f);
        var exitAnchor = new GameObject("Tank Driver Exit Anchor").transform;
        exitAnchor.SetParent(tank.transform, false);
        exitAnchor.localPosition = new Vector3(-2.6f, 0.1f, 0f);

        var seat = tank.AddComponent<VehicleSeat>();
        var seatData = new SerializedObject(seat);
        seatData.FindProperty("seatAnchor").objectReferenceValue = seatAnchor;
        seatData.FindProperty("exitAnchor").objectReferenceValue = exitAnchor;
        seatData.FindProperty("vehicleController").objectReferenceValue = vehicle;
        seatData.FindProperty("mobileInput").objectReferenceValue = mobileInput;
        seatData.FindProperty("combatInput").objectReferenceValue = combatInput;
        seatData.FindProperty("vehicleCamera").objectReferenceValue = cameraRig;
        seatData.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateAirVehicle(string objectName, string modelFile, Vector3 position,
        bool helicopter, VehicleCameraRig cameraRig, RocketProjectile missilePrefab)
    {
        var aircraft = new GameObject(objectName);
        var aircraftTeam = aircraft.AddComponent<TeamMember>();
        aircraftTeam.teamId = 1;
        aircraft.transform.position = position;

        var collider = aircraft.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.5f, 0f);
        collider.size = helicopter
            ? new Vector3(3.5f, 2.2f, 8.5f)
            : new Vector3(4.5f, 1.5f, 10f);

        var body = aircraft.AddComponent<Rigidbody>();
        body.mass = helicopter ? 7800f : 12500f;
        body.drag = 0.08f;
        body.angularDrag = 1.8f;

        var health = aircraft.AddComponent<VehicleHealth>();
        var healthData = new SerializedObject(health);
        healthData.FindProperty("maximumHealth").floatValue = helicopter ? 1500f : 1300f;
        healthData.ApplyModifiedPropertiesWithoutUndo();

        HelicopterFlightController helicopterController = null;
        AircraftFlightController aircraftController = null;
        FlightMobileInput flightInput = aircraft.AddComponent<FlightMobileInput>();
        if (helicopter)
            helicopterController = aircraft.AddComponent<HelicopterFlightController>();
        else
        {
            aircraftController = aircraft.AddComponent<AircraftFlightController>();
            if (modelFile == "jet-fighter.glb")
            {
                // Dedicated jet tuning: higher lift-off speed, faster cruise and
                // a finite afterburner reserve that can recharge when released.
                var jetData = new SerializedObject(aircraftController);
                jetData.FindProperty("thrustAcceleration").floatValue = 48f;
                jetData.FindProperty("maximumSpeed").floatValue = 185f;
                jetData.FindProperty("minimumLiftSpeed").floatValue = 32f;
                jetData.FindProperty("liftAcceleration").floatValue = 0.018f;
                jetData.FindProperty("pitchTorque").floatValue = 16f;
                jetData.FindProperty("rollTorque").floatValue = 22f;
                jetData.FindProperty("yawTorque").floatValue = 6f;
                jetData.FindProperty("afterburnerAcceleration").floatValue = 32f;
                jetData.FindProperty("afterburnerMaximumSpeed").floatValue = 235f;
                jetData.FindProperty("afterburnerFuelCapacity").floatValue = 16f;
                jetData.FindProperty("afterburnerRechargePerSecond").floatValue = 3.2f;
                jetData.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        var flightData = new SerializedObject(flightInput);
        flightData.FindProperty("aircraftType").enumValueIndex =
            helicopter ? (int)FlightMobileInput.AircraftType.Helicopter :
                         (int)FlightMobileInput.AircraftType.FixedWing;
        flightData.FindProperty("helicopter").objectReferenceValue = helicopterController;
        flightData.FindProperty("fixedWing").objectReferenceValue = aircraftController;
        flightData.ApplyModifiedPropertiesWithoutUndo();
        flightInput.SetControlsEnabled(false);
        flightInput.enabled = false;

        GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/ProjectOmega/Models/" + modelFile);
        GameObject model = null;
        if (modelAsset != null)
        {
            model = PrefabUtility.InstantiatePrefab(modelAsset) as GameObject;
            if (model != null)
            {
                model.name = "Imported " + (helicopter ? "helicopter" : "jet fighter") + " visual";
                model.transform.SetParent(aircraft.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                model.transform.localScale = Vector3.one;
            }
        }

        if (helicopter && model != null)
        {
            Transform rotor = FindNamedDescendant(model.transform, "main_rotor", "rotor", "propeller");
            if (rotor != null)
            {
                var rotorAnimator = aircraft.AddComponent<RotorVisualAnimator>();
                var rotorData = new SerializedObject(rotorAnimator);
                var rotors = rotorData.FindProperty("rotors");
                rotors.arraySize = 1;
                var rotorEntry = rotors.GetArrayElementAtIndex(0);
                rotorEntry.FindPropertyRelative("transform").objectReferenceValue = rotor;
                rotorEntry.FindPropertyRelative("localAxis").vector3Value = Vector3.up;
                rotorEntry.FindPropertyRelative("degreesPerSecond").floatValue = 1450f;
                rotorData.FindProperty("aircraftBody").objectReferenceValue = body;
                rotorData.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        var muzzleLeft = new GameObject("Missile Muzzle Left").transform;
        muzzleLeft.SetParent(aircraft.transform, false);
        muzzleLeft.localPosition = new Vector3(-1.25f, 0.25f, 2f);
        var muzzleRight = new GameObject("Missile Muzzle Right").transform;
        muzzleRight.SetParent(aircraft.transform, false);
        muzzleRight.localPosition = new Vector3(1.25f, 0.25f, 2f);

        var weaponBay = aircraft.AddComponent<AircraftWeaponBay>();
        var weaponData = new SerializedObject(weaponBay);
        weaponData.FindProperty("missilePrefab").objectReferenceValue = missilePrefab;
        var muzzles = weaponData.FindProperty("missileMuzzles");
        muzzles.arraySize = 2;
        muzzles.GetArrayElementAtIndex(0).objectReferenceValue = muzzleLeft;
        muzzles.GetArrayElementAtIndex(1).objectReferenceValue = muzzleRight;
        weaponData.ApplyModifiedPropertiesWithoutUndo();

        var combatInput = aircraft.AddComponent<VehicleCombatInput>();
        var combatData = new SerializedObject(combatInput);
        combatData.FindProperty("aircraftWeaponBay").objectReferenceValue = weaponBay;
        combatData.ApplyModifiedPropertiesWithoutUndo();
        combatInput.SetControlsEnabled(false);
        combatInput.enabled = false;

        var seatAnchor = new GameObject("Aircraft Pilot Seat Anchor").transform;
        seatAnchor.SetParent(aircraft.transform, false);
        seatAnchor.localPosition = new Vector3(0f, 0.8f, -0.2f);
        var exitAnchor = new GameObject("Aircraft Pilot Exit Anchor").transform;
        exitAnchor.SetParent(aircraft.transform, false);
        exitAnchor.localPosition = new Vector3(-3f, 0f, 0f);

        var seat = aircraft.AddComponent<VehicleSeat>();
        var seatData = new SerializedObject(seat);
        seatData.FindProperty("seatAnchor").objectReferenceValue = seatAnchor;
        seatData.FindProperty("exitAnchor").objectReferenceValue = exitAnchor;
        seatData.FindProperty(helicopter ? "helicopterController" : "aircraftController")
            .objectReferenceValue = helicopter ? (Object)helicopterController : aircraftController;
        seatData.FindProperty("flightInput").objectReferenceValue = flightInput;
        seatData.FindProperty("combatInput").objectReferenceValue = combatInput;
        seatData.FindProperty("vehicleCamera").objectReferenceValue = cameraRig;
        seatData.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Transform FindNamedDescendant(Transform root, params string[] nameFragments)
    {
        if (root == null || nameFragments == null) return null;
        Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
        foreach (Transform candidate in transforms)
        {
            string candidateName = candidate.name.ToLowerInvariant();
            foreach (string fragment in nameFragments)
            {
                if (!string.IsNullOrEmpty(fragment) &&
                    candidateName.Contains(fragment.ToLowerInvariant()))
                    return candidate;
            }
        }
        return null;
    }

    private static void AddSoldierDamageHitboxes(GameObject soldier, bool centeredPivot)
    {
        if (soldier == null) return;

        float headY = centeredPivot ? 0.72f : 1.78f;
        float torsoY = centeredPivot ? 0.05f : 1.12f;
        float armY = centeredPivot ? 0.10f : 1.20f;
        float legY = centeredPivot ? -0.52f : 0.48f;

        AddDamageHitbox(soldier, "Hitbox - Head", new Vector3(0f, headY, 0f),
            0.22f, SoldierDamageZone.BodyZone.Head, 2.2f);
        AddDamageHitbox(soldier, "Hitbox - Torso", new Vector3(0f, torsoY, 0f),
            0.34f, SoldierDamageZone.BodyZone.Torso, 1f);
        AddDamageHitbox(soldier, "Hitbox - Left Arm", new Vector3(-0.49f, armY, 0f),
            0.18f, SoldierDamageZone.BodyZone.Arm, 0.85f);
        AddDamageHitbox(soldier, "Hitbox - Right Arm", new Vector3(0.49f, armY, 0f),
            0.18f, SoldierDamageZone.BodyZone.Arm, 0.85f);
        AddDamageHitbox(soldier, "Hitbox - Left Leg", new Vector3(-0.15f, legY, 0f),
            0.19f, SoldierDamageZone.BodyZone.Leg, 0.75f);
        AddDamageHitbox(soldier, "Hitbox - Right Leg", new Vector3(0.15f, legY, 0f),
            0.19f, SoldierDamageZone.BodyZone.Leg, 0.75f);
    }

    private static void AddDamageHitbox(GameObject soldier, string objectName,
        Vector3 localPosition, float radius, SoldierDamageZone.BodyZone zone, float multiplier)
    {
        var hitbox = new GameObject(objectName);
        hitbox.transform.SetParent(soldier.transform, false);
        hitbox.transform.localPosition = localPosition;

        var collider = hitbox.AddComponent<SphereCollider>();
        collider.radius = radius;
        collider.isTrigger = true;

        var damageZone = hitbox.AddComponent<SoldierDamageZone>();
        var data = new SerializedObject(damageZone);
        data.FindProperty("bodyZone").enumValueIndex = (int)zone;
        data.FindProperty("damageMultiplier").floatValue = multiplier;
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigureCommanderReadyVoice(OmegaRadioVoiceController radio)
    {
        if (radio == null) return;

        AudioClip arabic = AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/ProjectOmega/Audio/Voice/Omega Commander Arabic Clean.wav");
        AudioClip turkish = AssetDatabase.LoadAssetAtPath<AudioClip>(
            "Assets/ProjectOmega/Audio/Voice/Omega Commander Turkish Clean.wav");

        var serialized = new SerializedObject(radio);
        var lines = serialized.FindProperty("voiceLines");
        lines.arraySize = 8;

        SetRadioVoiceLine(lines, 0, OmegaRadioVoiceController.RadioCue.CommanderReady,
            "أسمعك بوضوح. الفريق جاهز، وننتظر الإشارة.",
            "Seni net duyuyorum. Ekip hazır, işareti bekliyoruz.",
            "Loud and clear. The team is ready and standing by.", arabic, turkish, null);
        SetRadioVoiceLine(lines, 1, OmegaRadioVoiceController.RadioCue.EnemySpotted,
            "رُصدت عناصر معادية أمامنا. استعدوا.",
            "Önümüzde düşman unsurları tespit edildi. Hazır olun.",
            "Hostile units spotted ahead. Stay alert.");
        SetRadioVoiceLine(lines, 2, OmegaRadioVoiceController.RadioCue.TakingFire,
            "نتعرض لإطلاق نار! اتخذوا ساتراً.",
            "Ateş altındayız! Siper alın.",
            "We're taking fire! Get to cover.");
        SetRadioVoiceLine(lines, 3, OmegaRadioVoiceController.RadioCue.NeedMedic,
            "أحتاج إلى مسعف. أنا مصاب.",
            "Sıhhi destek lazım. Yaralandım.",
            "I need a medic. I'm wounded.");
        SetRadioVoiceLine(lines, 4, OmegaRadioVoiceController.RadioCue.Revive,
            "عدت إلى القتال. شكراً.",
            "Tekrar savaşa döndüm. Teşekkürler.",
            "I'm back in the fight. Thank you.");
        SetRadioVoiceLine(lines, 5, OmegaRadioVoiceController.RadioCue.ObjectiveUpdated,
            "تم تحديث هدف المهمة. تابعوا التقدم.",
            "Görev hedefi güncellendi. İlerlemeye devam edin.",
            "Mission objective updated. Keep moving.");
        SetRadioVoiceLine(lines, 6, OmegaRadioVoiceController.RadioCue.MissionComplete,
            "تم تأمين القطاع بنجاح.",
            "Bölge başarıyla güvence altına alındı.",
            "Sector secured successfully.");
        SetRadioVoiceLine(lines, 7, OmegaRadioVoiceController.RadioCue.ReinforcementsRequested,
            "تم طلب التعزيزات. اصمدوا حتى وصولها.",
            "Takviye istendi. Gelene kadar dayanın.",
            "Reinforcements requested. Hold until they arrive.");

        serialized.ApplyModifiedPropertiesWithoutUndo();

        if (arabic == null || turkish == null)
            Debug.LogWarning("PROJECT OMEGA: Commander opening WAVs were not imported; run Prepare Source Assets and rebuild scenes.");
    }

    private static void SetRadioVoiceLine(SerializedProperty lines, int index,
        OmegaRadioVoiceController.RadioCue cue, string arabic, string turkish, string english,
        AudioClip arabicClip = null, AudioClip turkishClip = null, AudioClip englishClip = null)
    {
        var line = lines.GetArrayElementAtIndex(index);
        line.FindPropertyRelative("cue").enumValueIndex = (int)cue;
        line.FindPropertyRelative("arabicSubtitle").stringValue = arabic;
        line.FindPropertyRelative("turkishSubtitle").stringValue = turkish;
        line.FindPropertyRelative("englishSubtitle").stringValue = english;
        line.FindPropertyRelative("arabic").objectReferenceValue = arabicClip;
        line.FindPropertyRelative("turkish").objectReferenceValue = turkishClip;
        line.FindPropertyRelative("english").objectReferenceValue = englishClip;
    }

    private static void CreateVehicleSeatStatusUI(Canvas canvas,
        VehicleSeatInteractor seatInteractor)
    {
        var root = new GameObject("OMEGA Vehicle Status Panel");
        root.transform.SetParent(canvas.transform, false);

        var rect = root.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.88f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(960f, 74f);

        var background = root.AddComponent<Image>();
        background.color = new Color(0.015f, 0.025f, 0.03f, 0.88f);
        background.raycastTarget = false;

        var group = root.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        Text status = CreateText(root.transform, string.Empty, Vector2.zero,
            25, Color.white);
        status.rectTransform.sizeDelta = new Vector2(920f, 64f);
        status.raycastTarget = false;

        var controller = root.AddComponent<VehicleSeatStatusUI>();
        var serialized = new SerializedObject(controller);
        serialized.FindProperty("seatInteractor").objectReferenceValue = seatInteractor;
        serialized.FindProperty("statusText").objectReferenceValue = status;
        serialized.FindProperty("panel").objectReferenceValue = group;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateRadioSubtitleUI(Canvas canvas, OmegaRadioVoiceController radio)
    {
        var root = new GameObject("Omega Radio Subtitle Panel");
        root.transform.SetParent(canvas.transform, false);
        var rect = root.AddComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.08f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(1040f, 112f);

        var background = root.AddComponent<Image>();
        background.color = new Color(0.015f, 0.025f, 0.03f, 0.82f);
        background.raycastTarget = false;

        var group = root.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        Text subtitle = CreateText(root.transform, string.Empty, Vector2.zero,
            30, Color.white);
        subtitle.rectTransform.sizeDelta = new Vector2(980f, 96f);
        subtitle.raycastTarget = false;

        var controller = root.AddComponent<OmegaRadioSubtitleUI>();
        var serialized = new SerializedObject(controller);
        serialized.FindProperty("radio").objectReferenceValue = radio;
        serialized.FindProperty("subtitleText").objectReferenceValue = subtitle;
        serialized.FindProperty("panel").objectReferenceValue = group;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Button CreateHoldButton(Canvas canvas, string label, Vector2 position,
        UnityAction pressed, UnityAction released)
    {
        Button button = CreateButton(canvas, label, position, () => { });
        OmegaUIHoldAction hold = button.gameObject.AddComponent<OmegaUIHoldAction>();
        hold.onPressed.AddListener(pressed);
        hold.onReleased.AddListener(released);
        return button;
    }

    private static void CreateVehicleHoldButton(Canvas canvas, Transform parent,
        string label, Vector2 position, UnityAction pressed, UnityAction released)
    {
        Button button = CreateHoldButton(canvas, label, position, pressed, released);
        button.transform.SetParent(parent, true);
    }

    private static void CreateMissionTouchControls(Canvas canvas, MobileCombatInput input,
        Transform cameraPivot, Transform playerBody, VehicleSeatInteractor seatInteractor,
        VehicleSeatControlRouter vehicleRouter)
    {
        // Left-side movement pad.
        var pad = new GameObject("Touch Joystick Area");
        pad.transform.SetParent(canvas.transform, false);
        var padRect = pad.AddComponent<RectTransform>();
        padRect.anchorMin = padRect.anchorMax = new Vector2(0f, 0f);
        padRect.pivot = new Vector2(0f, 0f);
        padRect.anchoredPosition = new Vector2(90f, 85f);
        padRect.sizeDelta = new Vector2(230f, 230f);
        var padImage = pad.AddComponent<Image>();
        padImage.color = new Color(0.1f, 0.12f, 0.13f, 0.45f);
        var joystick = pad.AddComponent<MobileVirtualJoystick>();
        joystick.combatInput = input;

        var handle = new GameObject("Joystick Handle");
        handle.transform.SetParent(pad.transform, false);
        var handleRect = handle.AddComponent<RectTransform>();
        handleRect.anchorMin = handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(90f, 90f);
        var handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(0.75f, 0.78f, 0.78f, 0.85f);
        var joystickSerialized = new SerializedObject(joystick);
        joystickSerialized.FindProperty("joystickArea").objectReferenceValue = padRect;
        joystickSerialized.FindProperty("handle").objectReferenceValue = handleRect;
        joystickSerialized.ApplyModifiedPropertiesWithoutUndo();

        // Right half of the screen controls camera look; action buttons remain separate.
        var look = new GameObject("Touch Look Area");
        look.transform.SetParent(canvas.transform, false);
        var lookRect = look.AddComponent<RectTransform>();
        lookRect.anchorMin = new Vector2(0.48f, 0.12f);
        lookRect.anchorMax = new Vector2(0.98f, 0.88f);
        lookRect.offsetMin = lookRect.offsetMax = Vector2.zero;
        var lookImage = look.AddComponent<Image>();
        lookImage.color = new Color(0f, 0f, 0f, 0.015f);
        lookImage.raycastTarget = true;
        var lookDrag = look.AddComponent<MobileLookDrag>();
        var lookSerialized = new SerializedObject(lookDrag);
        lookSerialized.FindProperty("cameraPivot").objectReferenceValue = cameraPivot;
        lookSerialized.FindProperty("playerBody").objectReferenceValue = playerBody;
        lookSerialized.FindProperty("vehicleSeatInteractor").objectReferenceValue = seatInteractor;
        lookSerialized.ApplyModifiedPropertiesWithoutUndo();

        // Bring controls above the transparent look surface.
        look.transform.SetAsFirstSibling();
        var fireButton = CreateButton(canvas, "إطلاق", new Vector2(760f, -300f), () => { });
        var fireHold = fireButton.gameObject.AddComponent<OmegaUIHoldAction>();
        fireHold.onPressed.AddListener(input.FireDown);
        fireHold.onReleased.AddListener(input.FireUp);
        var aimButton = CreateButton(canvas, "تصويب", new Vector2(760f, -190f), () => { });
        var aimHold = aimButton.gameObject.AddComponent<OmegaUIHoldAction>();
        aimHold.onPressed.AddListener(input.AimDown);
        aimHold.onReleased.AddListener(input.AimUp);
        CreateButton(canvas, "تلقيم", new Vector2(760f, -340f), input.ReloadPressed);
        CreateButton(canvas, "قفز", new Vector2(520f, -340f), input.JumpPressed);
        var crouchButton = CreateButton(canvas, "انحناء", new Vector2(520f, -300f), () => { });
        var crouchHold = crouchButton.gameObject.AddComponent<OmegaUIHoldAction>();
        crouchHold.onPressed.AddListener(input.CrouchDown);
        crouchHold.onReleased.AddListener(input.CrouchUp);
        var sprintButton = CreateButton(canvas, "ركض", new Vector2(760f, -80f), () => { });
        var sprintHold = sprintButton.gameObject.AddComponent<OmegaUIHoldAction>();
        sprintHold.onPressed.AddListener(() => input.SetSprint(true));
        sprintHold.onReleased.AddListener(() => input.SetSprint(false));
        CreateButton(canvas, "تغيير المنظار", new Vector2(520f, -80f), input.NextOpticPressed);
        CreateButton(canvas, "تبديل سلاح", new Vector2(520f, -190f), input.NextWeaponPressed);
        CreateButton(canvas, "إسعاف", new Vector2(520f, -250f), input.UseMedicalKit);
        CreateHoldButton(canvas, "إنعاش", new Vector2(300f, -250f),
            input.RevivePressed, input.CancelRevive);

        // Vehicle controls are grouped and hidden until a seat is occupied,
        // so they never overlap the on-foot movement/combat touch interface.
        var vehicleControlRoot = new GameObject("Vehicle Control Overlay");
        vehicleControlRoot.transform.SetParent(canvas.transform, false);
        var vehicleControlRect = vehicleControlRoot.AddComponent<RectTransform>();
        vehicleControlRect.anchorMin = Vector2.zero;
        vehicleControlRect.anchorMax = Vector2.one;
        vehicleControlRect.offsetMin = vehicleControlRect.offsetMax = Vector2.zero;

        var vehicleVisibility = canvas.gameObject.AddComponent<VehicleControlsVisibility>();
        var visibilityData = new SerializedObject(vehicleVisibility);
        visibilityData.FindProperty("seatInteractor").objectReferenceValue = seatInteractor;
        visibilityData.FindProperty("controlRoot").objectReferenceValue = vehicleControlRoot;
        visibilityData.ApplyModifiedPropertiesWithoutUndo();
        vehicleControlRoot.SetActive(false);

        // One adaptive vehicle pad routes to the currently occupied seat.
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "تسارع", new Vector2(-430f, -245f),
            vehicleRouter.AccelerateDown, vehicleRouter.AccelerateUp);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "رجوع", new Vector2(-250f, -245f),
            vehicleRouter.ReverseDown, vehicleRouter.ReverseUp);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "يسار المركبة", new Vector2(-430f, -155f),
            vehicleRouter.SteerLeftDown, vehicleRouter.SteerLeftUp);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "يمين المركبة", new Vector2(-250f, -155f),
            vehicleRouter.SteerRightDown, vehicleRouter.SteerRightUp);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "فرامل", new Vector2(-340f, -65f),
            vehicleRouter.BrakeDown, vehicleRouter.BrakeUp);
        var fireVehicleButton = CreateButton(canvas, "إطلاق مركبة", new Vector2(-70f, -245f),
            vehicleRouter.FireSecondary);
        fireVehicleButton.transform.SetParent(vehicleControlRoot.transform, true);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "ارتفاع", new Vector2(-430f, 20f),
            vehicleRouter.HoldAscend, vehicleRouter.ReleaseFlightVerticalOrThrottle);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "انخفاض", new Vector2(-250f, 20f),
            vehicleRouter.HoldDescend, vehicleRouter.ReleaseFlightVerticalOrThrottle);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "دفع الطائرة", new Vector2(-430f, 105f),
            vehicleRouter.HoldThrottle, vehicleRouter.ReleaseFlightVerticalOrThrottle);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "حارق لاحق", new Vector2(-70f, 20f),
            vehicleRouter.HoldAfterburner, vehicleRouter.ReleaseAfterburner);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "دوران يسار", new Vector2(-250f, 105f),
            vehicleRouter.YawLeftDown, vehicleRouter.YawRelease);
        CreateVehicleHoldButton(canvas, vehicleControlRoot.transform, "دوران يمين", new Vector2(-70f, 105f),
            vehicleRouter.YawRightDown, vehicleRouter.YawRelease);
    }

    private static GameObject CreateLobbyCharacter(string role, string placeholderName, Vector3 position)
    {
        string prefabPath = role == "Saqr" ? SaqrCharacterPrefabPath : BarqCharacterPrefabPath;
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        GameObject instance = prefab != null
            ? PrefabUtility.InstantiatePrefab(prefab) as GameObject
            : GameObject.CreatePrimitive(PrimitiveType.Capsule);
        if (instance == null) instance = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        instance.name = prefab != null ? (role == "Saqr" ? "الصقر" : "البرق") : placeholderName;
        instance.transform.position = position;
        if (prefab == null)
            instance.transform.localScale = new Vector3(1.05f, 1.15f, 1.05f);

        // Lobby heroes should enter their presentation state immediately rather
        // than waiting for a gameplay movement/health event to touch the driver.
        Animator heroAnimator = instance.GetComponentInChildren<Animator>(true);
        if (heroAnimator != null)
        {
            heroAnimator.applyRootMotion = false;
            OmegaAnimationDriver animationDriver =
                heroAnimator.GetComponent<OmegaAnimationDriver>();
            if (animationDriver == null)
                animationDriver = heroAnimator.gameObject.AddComponent<OmegaAnimationDriver>();
            if (instance.GetComponent<OmegaLobbyCharacterPresentation>() == null)
                instance.AddComponent<OmegaLobbyCharacterPresentation>();
        }

        return instance;
    }

    private static void AddScenesToBuildSettings()
    {
        var scenes = new[]
        {
            new EditorBuildSettingsScene(Root + "Intro.unity", true),
            new EditorBuildSettingsScene(Root + "MainMenu.unity", true),
            new EditorBuildSettingsScene(Root + "Lobby.unity", true),
            new EditorBuildSettingsScene(Root + "Mission_01.unity", true)
        };
        EditorBuildSettings.scenes = scenes;
    }
}
#endif