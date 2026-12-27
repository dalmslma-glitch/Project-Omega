#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Batch-imports the repository soldier animation pack as Humanoid clips and
/// creates named Saqr/Barq prefabs from two distinct Humanoid character models.
/// It deliberately refuses to label a non-Humanoid model as fully rigged.
/// </summary>
public static class OmegaCharacterAssetPipeline
{
    private const string AnimationFolder = "Assets/ProjectOmega/Animations";
    private const string ModelFolder = "Assets/ProjectOmega/Models";
    private const string PrefabFolder = "Assets/ProjectOmega/Characters";
    private const string ControllerPath = "Assets/ProjectOmega/AnimationControllers/OmegaSoldier.controller";
    private const string SaqrPrefabPath = PrefabFolder + "/Saqr_Character.prefab";
    private const string BarqPrefabPath = PrefabFolder + "/Barq_Character.prefab";

    private static readonly string[] SaqrCandidates =
    {
        "field-officer.glb", "desert-soldier.glb", "Military_Male_01 (1).glb"
    };

    private static readonly string[] BarqCandidates =
    {
        "infantry-soldier.glb", "combat-engineer.glb"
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

        if (saqrModel == null || barqModel == null ||
            AssetDatabase.GetAssetPath(saqrModel) == AssetDatabase.GetAssetPath(barqModel))
        {
            string missing = (saqrModel == null ? "Saqr" : "") +
                             (saqrModel == null && barqModel == null ? " and " : "") +
                             (barqModel == null ? "Barq" : "") +
                             (saqrModel != null && barqModel != null ? "two distinct character models" : "");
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
        int configuredAnimationClips = PrepareHumanoidAnimationPack();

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

        bool saqrSaved = CreateCharacterPrefab("Saqr", saqrModel, controller, SaqrPrefabPath);
        bool barqSaved = CreateCharacterPrefab("Barq", barqModel, controller, BarqPrefabPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("PROJECT OMEGA",
            "Character asset pipeline finished.\n" +
            "Saqr prefab: " + (saqrSaved ? "created" : "failed") + "\n" +
            "Barq prefab: " + (barqSaved ? "created" : "failed") + "\n" +
            "Humanoid FBX animation imports configured: " + configuredAnimationClips + "\n\n" +
            "Verify Avatar mapping, clip preview, and weapon grip markers in Unity before release.",
            "OK");
    }

    private static GameObject FindFirstHumanoidModel(string[] candidates, string role)
    {
        foreach (string candidate in candidates)
        {
            string[] paths = AssetDatabase.GetAllAssetPaths()
                .Where(path => path.StartsWith(ModelFolder + "/", StringComparison.OrdinalIgnoreCase) &&
                               Path.GetFileName(path).Equals(candidate, StringComparison.OrdinalIgnoreCase))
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

                GameObject generatedRig = TryGenerateHumanoidSourcePrefab(model, role);
                if (generatedRig != null)
                {
                    Debug.Log("PROJECT OMEGA: generated Humanoid Avatar for " + role + " from skeleton names in " + path);
                    return generatedRig;
                }
                Debug.LogWarning("PROJECT OMEGA: " + role + " candidate could not produce a valid Humanoid Avatar: " + path);
            }
        }
        return null;
    }

    private static GameObject TryGenerateHumanoidSourcePrefab(GameObject model, string role)
    {
        GameObject instance = PrefabUtility.InstantiatePrefab(model) as GameObject;
        if (instance == null) instance = UnityEngine.Object.Instantiate(model);
        if (instance == null) return null;
        instance.name = role + "_RigSource";

        Animator animator = instance.GetComponentInChildren<Animator>(true);
        if (animator == null) animator = Undo.AddComponent<Animator>(instance);

        HumanDescription description;
        if (!TryBuildHumanDescription(instance.transform, out description))
        {
            UnityEngine.Object.DestroyImmediate(instance);
            return null;
        }

        Avatar generatedAvatar = null;
        try
        {
            generatedAvatar = AvatarBuilder.BuildHumanAvatar(instance, description);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("PROJECT OMEGA: AvatarBuilder rejected " + role + " skeleton: " + exception.Message);
        }

        if (generatedAvatar == null || !generatedAvatar.isValid || !generatedAvatar.isHuman)
        {
            if (generatedAvatar != null) UnityEngine.Object.DestroyImmediate(generatedAvatar);
            UnityEngine.Object.DestroyImmediate(instance);
            return null;
        }

        string avatarPath = PrefabFolder + "/" + role + "_Avatar.asset";
        if (AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath) != null)
            AssetDatabase.DeleteAsset(avatarPath);
        AssetDatabase.CreateAsset(generatedAvatar, avatarPath);
        AssetDatabase.SaveAssets();
        animator.avatar = AssetDatabase.LoadAssetAtPath<Avatar>(avatarPath);
        animator.applyRootMotion = false;

        string sourcePrefabPath = PrefabFolder + "/" + role + "_RigSource.prefab";
        GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, sourcePrefabPath);
        UnityEngine.Object.DestroyImmediate(instance);
        return saved != null ? AssetDatabase.LoadAssetAtPath<GameObject>(sourcePrefabPath) : null;
    }

    private static bool TryBuildHumanDescription(Transform root, out HumanDescription description)
    {
        description = new HumanDescription();
        Transform hips = FindBone(root, "hips", "hip", "pelvis");
        Transform spine = FindBone(root, "spine", "spine1", "spine_01");
        Transform head = FindBone(root, "head");
        Transform leftUpperArm = FindBone(root, "leftarm", "leftupperarm", "upperarm_l", "left_arm");
        Transform leftLowerArm = FindBone(root, "leftforearm", "leftlowerarm", "lowerarm_l", "forearm_l");
        Transform leftHand = FindBone(root, "lefthand", "hand_l", "left_hand");
        Transform rightUpperArm = FindBone(root, "rightarm", "rightupperarm", "upperarm_r", "right_arm");
        Transform rightLowerArm = FindBone(root, "rightforearm", "rightlowerarm", "lowerarm_r", "forearm_r");
        Transform rightHand = FindBone(root, "righthand", "hand_r", "right_hand");
        Transform leftUpperLeg = FindBone(root, "leftupleg", "leftthigh", "thigh_l", "upperleg_l", "leftupperleg");
        Transform leftLowerLeg = FindBone(root, "leftleg", "leftcalf", "calf_l", "shin_l", "lowerleg_l");
        Transform leftFoot = FindBone(root, "leftfoot", "foot_l", "left_foot");
        Transform rightUpperLeg = FindBone(root, "rightupleg", "rightthigh", "thigh_r", "upperleg_r", "rightupperleg");
        Transform rightLowerLeg = FindBone(root, "rightleg", "rightcalf", "calf_r", "shin_r", "lowerleg_r");
        Transform rightFoot = FindBone(root, "rightfoot", "foot_r", "right_foot");

        Transform[] required =
        {
            hips, spine, head, leftUpperArm, leftLowerArm, leftHand,
            rightUpperArm, rightLowerArm, rightHand, leftUpperLeg,
            leftLowerLeg, leftFoot, rightUpperLeg, rightLowerLeg, rightFoot
        };
        if (required.Any(bone => bone == null))
        {
            string[] requiredNames =
            {
                "Hips", "Spine", "Head", "LeftUpperArm", "LeftLowerArm", "LeftHand",
                "RightUpperArm", "RightLowerArm", "RightHand", "LeftUpperLeg",
                "LeftLowerLeg", "LeftFoot", "RightUpperLeg", "RightLowerLeg", "RightFoot"
            };
            var missingNames = new List<string>();
            for (int i = 0; i < required.Length; i++)
                if (required[i] == null) missingNames.Add(requiredNames[i]);

            Debug.LogWarning("PROJECT OMEGA: Humanoid mapping rejected. Missing required bones: " +
                             string.Join(", ", missingNames.ToArray()));
            return false;
        }

        // A Humanoid mapping must never assign one Transform to two different
        // anatomical roles. Reject ambiguous source rigs instead of producing
        // a technically-valid Avatar with crossed limbs or unstable IK.
        if (required.Distinct().Count() != required.Length)
        {
            Debug.LogWarning("PROJECT OMEGA: duplicate Transform detected in required Humanoid bone mapping.");
            return false;
        }

        if (!IsValidHumanoidHierarchy(hips, spine, head,
                leftUpperArm, leftLowerArm, leftHand,
                rightUpperArm, rightLowerArm, rightHand,
                leftUpperLeg, leftLowerLeg, leftFoot,
                rightUpperLeg, rightLowerLeg, rightFoot))
        {
            Debug.LogWarning("PROJECT OMEGA: required Humanoid bones do not form valid parent-child chains.");
            return false;
        }

        var humanBones = new System.Collections.Generic.List<HumanBone>();
        AddHumanBone(humanBones, "Hips", hips);
        AddHumanBone(humanBones, "Spine", spine);
        AddHumanBone(humanBones, "Head", head);
        AddHumanBone(humanBones, "LeftUpperArm", leftUpperArm);
        AddHumanBone(humanBones, "LeftLowerArm", leftLowerArm);
        AddHumanBone(humanBones, "LeftHand", leftHand);
        AddHumanBone(humanBones, "RightUpperArm", rightUpperArm);
        AddHumanBone(humanBones, "RightLowerArm", rightLowerArm);
        AddHumanBone(humanBones, "RightHand", rightHand);
        AddHumanBone(humanBones, "LeftUpperLeg", leftUpperLeg);
        AddHumanBone(humanBones, "LeftLowerLeg", leftLowerLeg);
        AddHumanBone(humanBones, "LeftFoot", leftFoot);
        AddHumanBone(humanBones, "RightUpperLeg", rightUpperLeg);
        AddHumanBone(humanBones, "RightLowerLeg", rightLowerLeg);
        AddHumanBone(humanBones, "RightFoot", rightFoot);

        AddHumanBoneIfFound(humanBones, "Chest", FindBone(root, "chest", "spine2", "spine_02"));
        AddHumanBoneIfFound(humanBones, "Neck", FindBone(root, "neck"));
        AddHumanBoneIfFound(humanBones, "LeftShoulder", FindBone(root, "leftshoulder", "clavicle_l", "shoulder_l"));
        AddHumanBoneIfFound(humanBones, "RightShoulder", FindBone(root, "rightshoulder", "clavicle_r", "shoulder_r"));
        AddHumanBoneIfFound(humanBones, "LeftToes", FindBone(root, "lefttoes", "toe_l", "lefttoe"));
        AddHumanBoneIfFound(humanBones, "RightToes", FindBone(root, "righttoes", "toe_r", "righttoe"));

        Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
        var skeleton = transforms.Select(transform => new SkeletonBone
        {
            name = transform.name,
            position = transform.localPosition,
            rotation = transform.localRotation,
            scale = transform.localScale
        }).ToArray();

        description.human = humanBones.ToArray();
        description.skeleton = skeleton;
        description.upperArmTwist = 0.5f;
        description.lowerArmTwist = 0.5f;
        description.upperLegTwist = 0.5f;
        description.lowerLegTwist = 0.5f;
        description.armStretch = 0.05f;
        description.legStretch = 0.05f;
        description.feetSpacing = 0f;
        description.globalScale = 1f;
        description.hasTranslationDoF = false;
        return true;
    }

    private static bool IsValidHumanoidHierarchy(
        Transform hips, Transform spine, Transform head,
        Transform leftUpperArm, Transform leftLowerArm, Transform leftHand,
        Transform rightUpperArm, Transform rightLowerArm, Transform rightHand,
        Transform leftUpperLeg, Transform leftLowerLeg, Transform leftFoot,
        Transform rightUpperLeg, Transform rightLowerLeg, Transform rightFoot)
    {
        return IsDescendantOf(spine, hips) &&
               IsDescendantOf(head, spine) &&
               IsDescendantOf(leftUpperArm, spine) &&
               IsDescendantOf(leftLowerArm, leftUpperArm) &&
               IsDescendantOf(leftHand, leftLowerArm) &&
               IsDescendantOf(rightUpperArm, spine) &&
               IsDescendantOf(rightLowerArm, rightUpperArm) &&
               IsDescendantOf(rightHand, rightLowerArm) &&
               IsDescendantOf(leftUpperLeg, hips) &&
               IsDescendantOf(leftLowerLeg, leftUpperLeg) &&
               IsDescendantOf(leftFoot, leftLowerLeg) &&
               IsDescendantOf(rightUpperLeg, hips) &&
               IsDescendantOf(rightLowerLeg, rightUpperLeg) &&
               IsDescendantOf(rightFoot, rightLowerLeg);
    }

    private static bool IsDescendantOf(Transform child, Transform ancestor)
    {
        if (child == null || ancestor == null || child == ancestor) return false;
        Transform current = child.parent;
        while (current != null)
        {
            if (current == ancestor) return true;
            current = current.parent;
        }
        return false;
    }

    private static Transform FindBone(Transform root, params string[] aliases)
    {
        Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
        foreach (string alias in aliases)
        {
            string wanted = NormalizeBoneName(alias);
            Transform[] exactMatches = transforms.Where(transform =>
                NormalizeBoneName(transform.name) == wanted).ToArray();
            if (exactMatches.Length == 1) return exactMatches[0];
            if (exactMatches.Length > 1)
            {
                Debug.LogWarning("PROJECT OMEGA: ambiguous exact bone alias '" + alias +
                                 "' matched " + exactMatches.Length + " transforms.");
                continue;
            }

            // Names such as mixamorig:LeftArm are accepted only when the
            // suffix identifies exactly one Transform in the imported rig.
            Transform[] suffixMatches = transforms.Where(transform =>
            {
                string actual = NormalizeBoneName(transform.name);
                return actual.EndsWith(wanted, StringComparison.Ordinal);
            }).ToArray();
            if (suffixMatches.Length == 1) return suffixMatches[0];
            if (suffixMatches.Length > 1)
                Debug.LogWarning("PROJECT OMEGA: ambiguous bone alias '" + alias +
                                 "' matched " + suffixMatches.Length + " transforms.");
        }
        return null;
    }

    private static string NormalizeBoneName(string value)
    {
        return new string(value.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
    }

    private static void AddHumanBone(List<HumanBone> bones, string humanName, Transform transform)
    {
        bones.Add(new HumanBone
        {
            humanName = humanName,
            boneName = transform.name,
            limit = new HumanLimit { useDefaultValues = true }
        });
    }

    private static void AddHumanBoneIfFound(List<HumanBone> bones, string humanName, Transform transform)
    {
        if (transform != null) AddHumanBone(bones, humanName, transform);
    }

    private static int PrepareHumanoidAnimationPack()
    {
        string[] paths = AssetDatabase.GetAllAssetPaths()
            .Where(path => path.StartsWith(AnimationFolder + "/", StringComparison.OrdinalIgnoreCase) &&
                           path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        int configured = 0;
        foreach (string path in paths)
        {
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) continue;
            bool changed = importer.animationType != ModelImporterAnimationType.Human ||
                           importer.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel ||
                           !importer.importAnimation ||
                           importer.optimizeGameObjects;

            // Locomotion clips must loop continuously; action clips such as
            // jump, hit, reload and get-up remain one-shots.
            ModelImporterClipAnimation[] clipSettings = importer.clipAnimations;
            if (clipSettings == null || clipSettings.Length == 0)
                clipSettings = importer.defaultClipAnimations;
            bool hasLoopableClip = false;
            for (int i = 0; i < clipSettings.Length; i++)
            {
                ModelImporterClipAnimation clip = clipSettings[i];
                string clipName = clip.name ?? string.Empty;
                bool shouldLoop = clipName.IndexOf("idle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  clipName.IndexOf("walk", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  clipName.IndexOf("run", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  clipName.IndexOf("jog", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  clipName.IndexOf("crouch", StringComparison.OrdinalIgnoreCase) >= 0;
                if (shouldLoop) hasLoopableClip = true;
                if (clip.loopTime != shouldLoop || (shouldLoop && !clip.loopPose))
                {
                    clip.loopTime = shouldLoop;
                    clip.loopPose = shouldLoop;
                    clipSettings[i] = clip;
                    changed = true;
                }
            }

            if (!changed) continue;

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.importAnimation = true;
            importer.optimizeGameObjects = false;
            if (clipSettings.Length > 0)
                importer.clipAnimations = clipSettings;
            importer.SaveAndReimport();
            configured++;
        }
        return configured;
    }

    private static bool CreateCharacterPrefab(string role, GameObject source,
        RuntimeAnimatorController controller, string path)
    {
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