#if UNITY_EDITOR
using UnityEditor;

/// <summary>Creates the starter scene set once when the Unity project is first opened.</summary>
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

        OmegaSceneFactory.BuildIfMissing();
    }
}
#endif