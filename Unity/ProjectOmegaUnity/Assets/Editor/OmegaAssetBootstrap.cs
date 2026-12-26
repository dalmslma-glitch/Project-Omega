#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Copies the repository's existing source assets into Unity's Assets tree so
/// Unity's native FBX importer and an installed glTF importer can process them.
/// Does not replace any authored destination asset.
/// </summary>
[InitializeOnLoad]
public static class OmegaAssetBootstrap
{
    private const string ModelSource = "../../";
    private const string AnimationSource = "../../AssetsSource/HumanSquad/Animations";
    private const string ModelDestination = "Assets/ProjectOmega/Models";
    private const string AnimationDestination = "Assets/ProjectOmega/Animations";

    static OmegaAssetBootstrap()
    {
        EditorApplication.delayCall += PrepareAssets;
    }

    [MenuItem("PROJECT OMEGA/Prepare Source Assets")]
    public static void PrepareAssets()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += PrepareAssets;
            return;
        }

        string projectRoot = Directory.GetCurrentDirectory();
        string modelSource = Path.GetFullPath(Path.Combine(projectRoot, ModelSource));
        string animationSource = Path.GetFullPath(Path.Combine(projectRoot, AnimationSource));

        Directory.CreateDirectory(ModelDestination);
        Directory.CreateDirectory(AnimationDestination);

        int copiedModels = CopyFiles(modelSource, ModelDestination, "*.glb");
        int copiedAnimations = CopyFiles(animationSource, AnimationDestination, "*.fbx");

        if (copiedModels + copiedAnimations > 0)
            AssetDatabase.Refresh();

        int unimportedGlb = 0;
        foreach (string file in Directory.GetFiles(ModelDestination, "*.glb"))
        {
            string assetPath = ToAssetPath(file);
            if (AssetImporter.GetAtPath(assetPath) == null)
                unimportedGlb++;
        }

        Debug.Log($"PROJECT OMEGA asset preparation: {copiedModels} GLB models and " +
                  $"{copiedAnimations} FBX animations copied. " +
                  $"{unimportedGlb} GLB files currently have no Unity importer. " +
                  "Install a Unity-compatible glTF importer before using those models.");
    }

    private static int CopyFiles(string sourceDirectory, string destinationDirectory, string pattern)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            Debug.LogWarning("PROJECT OMEGA asset source directory not found: " + sourceDirectory);
            return 0;
        }

        int copied = 0;
        foreach (string source in Directory.GetFiles(sourceDirectory, pattern))
        {
            string destination = Path.Combine(destinationDirectory, Path.GetFileName(source));
            if (File.Exists(destination) &&
                File.GetLastWriteTimeUtc(destination) >= File.GetLastWriteTimeUtc(source))
                continue;

            File.Copy(source, destination, true);
            copied++;
        }
        return copied;
    }

    private static string ToAssetPath(string absolutePath)
    {
        string fullPath = Path.GetFullPath(absolutePath).Replace(Path.DirectorySeparatorChar, '/');
        string project = Path.GetFullPath(Directory.GetCurrentDirectory()).Replace('\\\\', '/');
        return fullPath.StartsWith(project + "/")
            ? fullPath.Substring(project.Length + 1)
            : fullPath;
    }
}
#endif
