#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

/// <summary>
/// Applies the agreed Android player defaults for PROJECT OMEGA.
/// This configures Player Settings only; it does not install Android modules or build an APK.
/// </summary>
public static class OmegaAndroidBuildSetup
{
    private const string ApplicationId = "com.projectomega.game";

    [MenuItem("PROJECT OMEGA/Android/Apply Android Build Settings")]
    public static void ApplyAndroidSettings()
    {
        PlayerSettings.productName = "PROJECT OMEGA";
        PlayerSettings.companyName = "PROJECT OMEGA";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationId);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

        // Modern 64-bit Android devices use IL2CPP + ARM64.
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        // Keep a practical Android baseline while allowing Unity to use the
        // highest installed target SDK on the build machine.
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        EditorUtility.DisplayDialog(
            "PROJECT OMEGA - Android",
            "Android player settings applied.\n\n" +
            "Landscape orientation\nIL2CPP / ARM64\nMinimum API 26\nTarget API: Automatic\n" +
            "Application ID: " + ApplicationId + "\n\n" +
            "Install Android Build Support, SDK/NDK and OpenJDK in Unity Hub before building.",
            "OK");
        Debug.Log("PROJECT OMEGA: Android Player Settings configured. No APK was built.");
    }
}
#endif
