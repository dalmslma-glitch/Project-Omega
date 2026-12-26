#if UNITY_EDITOR
using UnityEditor;

/// <summary>
/// Runs source-asset preparation before creating starter scenes. Keeping both
/// steps in one ordered bootstrap avoids racing two InitializeOnLoad callbacks.
/// </summary>
[InitializeOnLoad]
public static class OmegaSceneAutoBootstrap
{
    static OmegaSceneAutoBootstrap()
    {
        EditorApplication.delayCall += EnsureStarterScenes;
    }

    private static void EnsureStarterScenes()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureStarterScenes;
            return;
        }

        // Import source models/animations first. OmegaAssetBootstrap performs a
        // synchronous AssetDatabase refresh before this method creates scenes.
        OmegaAssetBootstrap.PrepareAssets();

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureStarterScenes;
            return;
        }

        OmegaSceneFactory.BuildIfMissing();
    }
}
#endif
