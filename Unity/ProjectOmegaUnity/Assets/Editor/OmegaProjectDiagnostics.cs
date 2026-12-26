#if UNITY_EDITOR
using System;
using System.Linq;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Read-only readiness audit for the Unity port. It deliberately does not guess
/// package versions or rewrite model rig settings without a confirmed Unity version.
/// </summary>
public static class OmegaProjectDiagnostics
{
    [MenuItem("PROJECT OMEGA/Diagnostics/Run Readiness Check")]
    public static void Run()
    {
        int blockers = 0;
        string manifestPath = "Packages/manifest.json";
        string manifest = File.Exists(manifestPath) ? File.ReadAllText(manifestPath) : string.Empty;

        Report("Unity Editor", Application.unityVersion, true, ref blockers);

        bool androidModule = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android);
        Report("Android Build Support", androidModule ? "Installed" : "Not installed in this Unity Editor.",
            androidModule, ref blockers);

        bool androidBackend = PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) ==
                              ScriptingImplementation.IL2CPP;
        Report("Android scripting backend", androidBackend ? "IL2CPP" : "Not configured for IL2CPP",
            androidBackend, ref blockers);

        bool arm64 = PlayerSettings.Android.targetArchitectures == AndroidArchitecture.ARM64;
        Report("Android architecture", arm64 ? "ARM64" : "Expected ARM64 only",
            arm64, ref blockers);

        bool landscape = PlayerSettings.defaultInterfaceOrientation == UIOrientation.LandscapeLeft ||
                         PlayerSettings.defaultInterfaceOrientation == UIOrientation.LandscapeRight;
        Report("Default orientation", landscape ? PlayerSettings.defaultInterfaceOrientation.ToString() :
            "Expected landscape orientation", landscape, ref blockers);
        bool projectVersionFile = File.Exists("ProjectSettings/ProjectVersion.txt");
        Report("ProjectVersion.txt", projectVersionFile ? "Present" : "Missing; open/create the project with the chosen Unity Editor first.",
            projectVersionFile, ref blockers);

        bool gltfPackage = manifest.Contains("com.unity.cloud.gltfast") ||
                           manifest.Contains("com.atteneder.gltfast");
        Report("GLB importer package",
            gltfPackage ? "Package declaration found; verify import results below." :
            "Missing. GLB files cannot be imported by the Unity Editor without a compatible importer.",
            gltfPackage, ref blockers);

        int glbCount = 0;
        int importedGlbCount = 0;
        int fbxCount = 0;
        int importedFbxCount = 0;
        string[] assetFiles = AssetDatabase.GetAllAssetPaths();

        foreach (string assetPath in assetFiles)
        {
            if (assetPath.EndsWith(".glb", StringComparison.OrdinalIgnoreCase))
            {
                glbCount++;
                if (AssetImporter.GetAtPath(assetPath) != null &&
                    AssetDatabase.LoadAssetAtPath<GameObject>(assetPath) != null)
                    importedGlbCount++;
            }
            else if (assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            {
                fbxCount++;
                if (AssetImporter.GetAtPath(assetPath) is ModelImporter)
                    importedFbxCount++;
            }
        }

        Report("GLB models", importedGlbCount + " imported / " + glbCount + " found",
            glbCount > 0 && importedGlbCount == glbCount, ref blockers);
        Report("FBX animation sources", importedFbxCount + " imported / " + fbxCount + " found",
            fbxCount > 0 && importedFbxCount == fbxCount, ref blockers);

        string[] controllers = AssetDatabase.FindAssets("t:AnimatorController");
        Report("Animator Controllers", controllers.Length.ToString(),
            controllers.Length > 0, ref blockers);

        const string soldierControllerPath =
            "Assets/ProjectOmega/AnimationControllers/OmegaSoldier.controller";
        AnimatorController soldierController =
            AssetDatabase.LoadAssetAtPath<AnimatorController>(soldierControllerPath);
        Report("PROJECT OMEGA soldier controller",
            soldierController != null ? "Generated" : "Run PROJECT OMEGA > Characters > Build Soldier Animator Controller",
            soldierController != null, ref blockers);

        if (soldierController != null)
        {
            string[] requiredParameters =
            {
                "Speed", "Grounded", "VerticalSpeed", "Crouch", "Aiming",
                "LobbyIdle", "Fire", "Reload", "Jump", "Hit", "Death"
            };
            int missingParameters = requiredParameters.Count(parameterName =>
                !soldierController.parameters.Any(parameter => parameter.name == parameterName));
            Report("Soldier Animator parameters",
                (requiredParameters.Length - missingParameters) + " / " + requiredParameters.Length,
                missingParameters == 0, ref blockers);
        }

        int importedAnimationClipCount = 0;
        foreach (string animationPath in AssetDatabase.GetAllAssetPaths())
        {
            if (!animationPath.StartsWith("Assets/ProjectOmega/Animations/", StringComparison.OrdinalIgnoreCase) ||
                !animationPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
                continue;
            importedAnimationClipCount += AssetDatabase.LoadAllAssetsAtPath(animationPath)
                .OfType<AnimationClip>().Count();
        }
        Report("Soldier animation clips", importedAnimationClipCount.ToString(),
            importedAnimationClipCount > 0, ref blockers);

        string[] clips = AssetDatabase.FindAssets("t:VideoClip");
        Report("Intro video clips", clips.Length.ToString(),
            clips.Length > 0, ref blockers);

        string[] audioClips = AssetDatabase.FindAssets("t:AudioClip");
        Report("Imported audio clips", audioClips.Length.ToString(),
            audioClips.Length > 0, ref blockers);

        bool englishVoicePresent = false;
        foreach (string guid in audioClips)
        {
            string audioPath = AssetDatabase.GUIDToAssetPath(guid);
            if (audioPath.IndexOf("english", StringComparison.OrdinalIgnoreCase) >= 0 ||
                audioPath.IndexOf("_en", StringComparison.OrdinalIgnoreCase) >= 0)
                englishVoicePresent = true;
        }
        if (!englishVoicePresent)
            Debug.LogWarning("[OMEGA WARNING] No English voice source is currently present; do not substitute another language.");

        string[] requiredScenes =
        {
            "Assets/Scenes/Intro.unity",
            "Assets/Scenes/MainMenu.unity",
            "Assets/Scenes/Lobby.unity",
            "Assets/Scenes/Mission_01.unity"
        };
        int scenesPresent = 0;
        foreach (string scene in requiredScenes)
            if (File.Exists(scene)) scenesPresent++;

        Report("Required Unity scenes", scenesPresent + " / " + requiredScenes.Length,
            scenesPresent == requiredScenes.Length, ref blockers);

        int enabledScenes = 0;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            if (scene.enabled) enabledScenes++;
        Report("Enabled Build Settings scenes", enabledScenes.ToString(),
            enabledScenes >= requiredScenes.Length, ref blockers);

        Debug.Log("PROJECT OMEGA READINESS: " + blockers +
                  " blocker(s). This audit does not compile or build the game.");
    }

    private static void Report(string label, string value, bool passed,
        ref int blockers)
    {
        if (passed)
        {
            Debug.Log("[OMEGA OK] " + label + ": " + value);
            return;
        }

        blockers++;
        Debug.LogError("[OMEGA BLOCKER] " + label + ": " + value);
    }
}
#endif
