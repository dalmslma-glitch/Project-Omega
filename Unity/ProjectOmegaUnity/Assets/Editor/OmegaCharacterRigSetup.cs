#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// One-click setup for imported soldier models and selected soldier instances.
/// First configure the model asset as Humanoid, then run setup on its scene instance.
/// </summary>
public static class OmegaCharacterRigSetup
{
    [MenuItem("PROJECT OMEGA/Characters/Configure Selected Model as Humanoid")]
    private static void ConfigureSelectedModel()
    {
        GameObject selected = Selection.activeObject as GameObject;
        if (selected == null)
        {
            EditorUtility.DisplayDialog("PROJECT OMEGA", "Select an imported soldier model asset first.", "OK");
            return;
        }

        string path = AssetDatabase.GetAssetPath(selected);
        ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
        if (importer == null)
        {
            EditorUtility.DisplayDialog("PROJECT OMEGA",
                "The selected asset is not a ModelImporter asset. Select the FBX/model source in the Project window.", "OK");
            return;
        }

        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.optimizeGameObjects = false;
        importer.SaveAndReimport();

        Debug.Log("PROJECT OMEGA: Requested Humanoid Avatar generation for " + path +
                  ". Verify the Avatar mapping in the Rig tab after import.");
        EditorUtility.DisplayDialog("PROJECT OMEGA",
            "Humanoid import settings applied. Check the model's Rig tab and Avatar mapping after reimport.", "OK");
    }

    [MenuItem("PROJECT OMEGA/Characters/Prepare Selected Soldier Instance")]
    private static void PrepareSelectedSoldier()
    {
        GameObject root = Selection.activeGameObject;
        if (root == null)
        {
            EditorUtility.DisplayDialog("PROJECT OMEGA", "Select a soldier instance in the Hierarchy.", "OK");
            return;
        }

        Animator animator = root.GetComponentInChildren<Animator>(true);
        if (animator == null || animator.avatar == null || !animator.isHuman)
        {
            EditorUtility.DisplayDialog("PROJECT OMEGA",
                "No valid Humanoid Animator was found. Configure the model through Configure Selected Model as Humanoid, then place it in the scene.", "OK");
            return;
        }

        OmegaAnimationDriver driver = animator.GetComponent<OmegaAnimationDriver>();
        if (driver == null) driver = Undo.AddComponent<OmegaAnimationDriver>(animator.gameObject);

        OmegaAnimationEventBridge bridge = root.GetComponent<OmegaAnimationEventBridge>();
        if (bridge == null) bridge = Undo.AddComponent<OmegaAnimationEventBridge>(root);

        SerializedObject bridgeData = new SerializedObject(bridge);
        bridgeData.FindProperty("animationDriver").objectReferenceValue = driver;
        bridgeData.FindProperty("aimCamera").objectReferenceValue = Object.FindObjectOfType<ThirdPersonAimCamera>();
        bridgeData.FindProperty("playerMovement").objectReferenceValue =
            root.GetComponentInChildren<ProjectOmega.PlayerMovement>(true);
        bridgeData.FindProperty("weaponController").objectReferenceValue =
            root.GetComponentInChildren<WeaponController>(true);
        bridgeData.FindProperty("soldierHealth").objectReferenceValue =
            root.GetComponentInChildren<SoldierHealth>(true);
        bridgeData.ApplyModifiedProperties();

        WeaponController weapon = root.GetComponentInChildren<WeaponController>(true);
        if (weapon != null)
        {
            OmegaWeaponMount mount = animator.GetComponent<OmegaWeaponMount>();
            if (mount == null) mount = Undo.AddComponent<OmegaWeaponMount>(animator.gameObject);
            SerializedObject mountData = new SerializedObject(mount);
            mountData.FindProperty("animator").objectReferenceValue = animator;
            mountData.FindProperty("weaponRoot").objectReferenceValue = weapon.transform;
            mountData.ApplyModifiedProperties();
        }

        EditorUtility.SetDirty(root);
        EditorUtility.SetDirty(animator);
        EditorUtility.DisplayDialog("PROJECT OMEGA",
            "Soldier animation bridge and Humanoid hand-mount references are prepared. Calibrate weapon grip offsets and verify animations in Play Mode.", "OK");
    }
}
#endif