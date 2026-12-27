#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Copies the repository's existing source assets into Unity's Assets tree so
/// Unity's native FBX importer and an installed glTF importer can process them.
/// Does not replace any authored destination asset.
/// </summary>
public static class OmegaAssetBootstrap
{
    private const string ModelSource = "../../";
    private const string AnimationSource = "../../AssetsSource/HumanSquad/Animations";
    private const string CharacterSource = "../../AssetsSource/HumanSquad";
    private const string VoiceSource = "../../Content/Audio/Voice";
    private const string ModelDestination = "Assets/ProjectOmega/Models";
    private const string CharacterDestination = "Assets/ProjectOmega/Models/Characters";
    private const string AnimationDestination = "Assets/ProjectOmega/Animations";
    private const string VoiceDestination = "Assets/ProjectOmega/Audio/Voice";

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
        string characterSource = Path.GetFullPath(Path.Combine(projectRoot, CharacterSource));
        string voiceSource = Path.GetFullPath(Path.Combine(projectRoot, VoiceSource));

        Directory.CreateDirectory(ModelDestination);
        Directory.CreateDirectory(CharacterDestination);
        Directory.CreateDirectory(AnimationDestination);
        Directory.CreateDirectory(VoiceDestination);

        int copiedModels = CopyFiles(modelSource, ModelDestination, "*.glb");
        int copiedCharacters = CopyNamedFile(characterSource,
            "Military_Male_01 (1).glb", CharacterDestination);
        int copiedAnimations = CopyFiles(animationSource, AnimationDestination, "*.fbx");
        int copiedVoice = CopyFiles(voiceSource, VoiceDestination, "*.wav") +
                          CopyFiles(voiceSource, VoiceDestination, "*.mp3");

        if (copiedModels + copiedCharacters + copiedAnimations + copiedVoice > 0)
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        int unimportedGlb = 0;
        foreach (string file in Directory.GetFiles(ModelDestination, "*.glb", SearchOption.AllDirectories))
        {
            string assetPath = ToAssetPath(file);
            if (AssetImporter.GetAtPath(assetPath) == null)
                unimportedGlb++;
        }

        string[] requiredGameplayModels =
        {
            "battle-tank.glb",
            "cargo-truck-6x6.glb",
            "attack-helicopter.glb",
            "jet-fighter.glb",
            "infantry-soldier.glb",
            "combat-engineer.glb"
        };

        int unavailableGameplayModels = 0;
        foreach (string modelFile in requiredGameplayModels)
        {
            string assetPath = ModelDestination + "/" + modelFile;
            if (!File.Exists(assetPath))
            {
                unavailableGameplayModels++;
                Debug.LogError("PROJECT OMEGA required model source is missing: " + assetPath);
                continue;
            }

            if (AssetDatabase.LoadAssetAtPath<GameObject>(assetPath) == null)
            {
                unavailableGameplayModels++;
                Debug.LogWarning("PROJECT OMEGA model is present but did not import as a GameObject: " +
                    assetPath + ". Check the glTF importer and its console output.");
            }
        }

        Debug.Log($"PROJECT OMEGA asset preparation: {copiedModels} vehicle/prop GLB models, " +
                  $"{copiedCharacters} main soldier character model, " +
                  $"{copiedAnimations} FBX animations, and {copiedVoice} voice audio files copied. " +
                  $"{unimportedGlb} GLB files currently have no Unity importer; " +
                  $"{unavailableGameplayModels} required gameplay models are missing or unimported.");
    }

    private static int CopyNamedFile(string sourceDirectory, string fileName, string destinationDirectory)
    {
        if (!Directory.Exists(sourceDirectory))
        {
            Debug.LogWarning("PROJECT OMEGA character source directory not found: " + sourceDirectory);
            return 0;
        }

        string source = Path.Combine(sourceDirectory, fileName);
        if (!File.Exists(source))
        {
            Debug.LogWarning("PROJECT OMEGA main soldier model not found: " + source);
            return 0;
        }

        string destination = Path.Combine(destinationDirectory, fileName);
        if (File.Exists(destination) &&
            File.GetLastWriteTimeUtc(destination) >= File.GetLastWriteTimeUtc(source))
            return 0;

        File.Copy(source, destination, true);
        return 1;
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
        string project = Path.GetFullPath(Directory.GetCurrentDirectory()).Replace(Path.DirectorySeparatorChar, '/');
        return fullPath.StartsWith(project + "/")
            ? fullPath.Substring(project.Length + 1)
            : fullPath;
    }
}
#endif
