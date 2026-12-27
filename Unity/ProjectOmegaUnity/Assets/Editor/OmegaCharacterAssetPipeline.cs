#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Batch-imports the repository soldier animation pack, retargets FBX clips to
/// each available Humanoid Avatar, and creates named Saqr/Barq prefab assets.
/// It deliberately refuses to label a non-Humanoid model as fully rigged.
/// </summary>
public static class OmegaCharacterAssetPipeline
{
    private const string AnimationFolder = "Assets/ProjectOmega/Animations";
    private const string ModelFolder = "Assets/ProjectOmega/Models";
    private const string PrefabFolder = "Assets/ProjectOmega/Characters";
    private const string ControllerPath = "Assets/ProjectOmega/AnimationControllers/OmegaSoldier.controller";

    private static readonly string[] SaqrCandidates =
    {
        "field-officer.glb", "desert-soldier.glb", "Military_Male_01 (1).glb"
    };

    private static readonly string[] BarqCandidates =
    {
        "infantry-soldier.glb", "combat-engineer.glb", "Military_Male_01 (1).glb"
    };

    [MenuItem("PROJECT OMEGA/Characters/Build Saqr and Barq Assets")]
    public static void BuildCharacterAssets()
    {
        if (!AssetDatabase.IsValidFolder(AnimationFolder) ||
            !AssetDatabase.IsValidFolder(ModelFolder))
        {
            EditorUtility.DisplayDialog("PROJECT OMEGA",
                "Run PROJECT OMEGA > Prepare Source Assets first, then wait for imports to finish.", "OK");
            return;
        }

        EnsureFolder("Assets/ProjectOmega");
        EnsureFolder(PrefabFolder);

        GameObject saqrModel = FindFirstHumanoidModel(SaqrCandidates, "Saqr");
        GameObject barqModel = FindFirstHumanoidModel(BarqCandidates, "Barq");

        if (saqrModel == null || barqModel == null)
        {
            string missing = (saqrModel == null ? "Saqr" : "") +
                             (saqrModel == null && barqModel == null ? " and " : "") +
                             (barqModel == null ? "Barq" : "");
            EditorUtility.DisplayDialog("PROJECT OMEGA",
                "Could not create fully rigged prefabs for " + missing + ".\n\n" +
                "A model must import with a valid Humanoid Avatar. The source GLB files are present, " +
                "but the current importer may not expose a Unity Humanoid Avatar for them. " +
                "No fake rig or incorrect retargeting was applied. Check the model Rig tab or provide Humanoid FBX versions.",
                "OK");
            Debug.LogWarning("PROJECT OMEGA: character prefab generation stopped; missing Humanoid Avatar for " + missing);
            return;
        }

        Animator saqrAnimator = saqrModel.GetComponentInChildren<Animator>(true);
        Animator barqAnimator = barqModel.GetComponentInChildren<Animator>(true);
        int saqrClips = RetargetAnimationPack(saqrAnimator.avatar);
        int barqClips = RetargetAnimationPack(barqAnimator.avatar);

        RuntimeAnimatorController controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        if (controller == null)
        {
            OmegaAnimationControllerBuilder.Build();
            AssetDatabase.Refresh();
            controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
        }

        if (controller == null)
        {
            Debug.LogError("PROJECT OMEGA: Animator Controller was not generated; prefabs were not created.");
            return;
        }

        bool saqrSaved = CreateCharacterPrefab("Saqr", saqrModel, controller);
        bool barqSaved = CreateCharacterPrefab("Barq", barqModel, controller);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("PROJECT OMEGA",
            "Character asset pipeline finished.\n" +
            "Saqr prefab: " + (saqrSaved ? "created" : "failed") + "\n" +
            "Barq prefab: " + (barqSaved ? "created" : "failed") + "\n" +
            "Retargeted animation FBX files: Saqr " + saqrClips + ", Barq " + barqClips + "\n\n" +
            "Verify Avatar mapping, clip preview, and weapon grip markers in Unity before release.",
            "OK");
    }

    private static GameObject FindFirstHumanoidModel(string[] candidates, string role)
    {
        foreach (string candidate in candidates)
        {
            string[] paths = AssetDatabase.FindAssets(Path.GetFileNameWithoutExtension(candidate) + " t:Model")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => path.EndsWith(candidate, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (string path in paths)
            {
                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (model == null) continue;
                Animator animator = model.GetComponentInChildren<Animator>(true);
                if (animator != null && animator.avatar != null && animator.isHuman)
                {
                    Debug.Log("PROJECT OMEGA: " + role + " Humanoid model selected: " + path);
                    return model;
                }
                Debug.LogWarning("PROJECT OMEGA: " + role + " candidate has no Humanoid Avatar: " + path);
            }
        }
        return null;
    }

    private static int RetargetAnimationPack(Avatar targetAvatar)
    {
        if (targetAvatar == null || !targetAvatar.isHuman) return 0;
        string[] paths = AssetDatabase.FindAssets("t:Model", new[] { AnimationFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        int configured = 0;
        foreach (string path in paths)
        {
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) continue;
            bool changed = importer.animationType != ModelImporterAnimationType.Human ||
                           importer.avatarSetup != ModelImporterAvatarSetup.CopyFromOther ||
                           importer.sourceAvatar != targetAvatar ||
                           !importer.importAnimation ||
                           importer.optimizeGameObjects;
            if (!changed) continue;

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
            importer.sourceAvatar = targetAvatar;
            importer.importAnimation = true;
            importer.optimizeGameObjects = false;
            importer.SaveAndReimport();
            configured++;
        }
        return configured;
    }

    private static bool CreateCharacterPrefab(string role, GameObject source,
        RuntimeAnimatorController controller)
    {
        string path = PrefabFolder + "/" + role + "_Character.prefab";
        GameObject instance = PrefabUtility.InstantiatePrefab(source) as GameObject;
        if (instance == null) return false;

        instance.name = role;
        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator == null || animator.avatar == null || !animator.isHuman)
        {
            UnityEngine.Object.DestroyImmediate(instance);
            Debug.LogError("PROJECT OMEGA: " + role + " lost its Humanoid Avatar during prefab instantiation.");
            return false;
        }

        animator.runtimeAnimatorController = controller;
        animator.applyRootMotion = false;
        OmegaAnimationDriver driver = animator.GetComponent<OmegaAnimationDriver>();
        if (driver == null) driver = Undo.AddComponent<OmegaAnimationDriver>(animator.gameObject);
        OmegaAnimationEventBridge bridge = instance.GetComponent<OmegaAnimationEventBridge>();
        if (bridge == null) bridge = Undo.AddComponent<OmegaAnimationEventBridge>(instance);
        SerializedObject bridgeData = new SerializedObject(bridge);
        bridgeData.FindProperty("animationDriver").objectReferenceValue = driver;
        bridgeData.ApplyModifiedPropertiesWithoutUndo();

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, path);
        UnityEngine.Object.DestroyImmediate(instance);
        if (saved == null) return false;
        Debug.Log("PROJECT OMEGA: saved " + role + " prefab at " + path);
        return true;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string folder = Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif