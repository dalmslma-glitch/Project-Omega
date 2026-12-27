#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Builds a starter Humanoid Animator Controller from the imported HumanSquad FBX clips.
/// It creates the parameter names expected by OmegaAnimationDriver. It does not assign
/// a character Avatar. Humanoid clips are imported from their source FBX rigs;
/// firearm-specific shoot/reload clips are absent, so weapon feedback is procedural:
/// procedural weapon recoil is driven by firing events, and procedural bolt feedback
/// is available when a weapon prefab contains a bolt marker.
/// </summary>
public static class OmegaAnimationControllerBuilder
{
    private const string AnimationFolder = "Assets/ProjectOmega/Animations";
    private const string OutputFolder = "Assets/ProjectOmega/AnimationControllers";
    private const string ControllerPath = OutputFolder + "/OmegaSoldier.controller";

    [MenuItem("PROJECT OMEGA/Characters/Build Soldier Animator Controller")]
    public static void Build()
    {
        string[] modelPaths = AssetDatabase.GetAllAssetPaths()
            .Where(assetPath => assetPath.StartsWith(AnimationFolder + "/", StringComparison.OrdinalIgnoreCase) &&
                                assetPath.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        AnimationClip[] clips = modelPaths
            .SelectMany(assetPath => AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<AnimationClip>())
            .Where(clip => clip != null && !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
            .GroupBy(clip => clip.name, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .ToArray();

        if (clips.Length == 0)
        {
            EditorUtility.DisplayDialog("PROJECT OMEGA",
                "No imported animation clips were found. Run Prepare Source Assets and wait for FBX import first.",
                "OK");
            return;
        }

        AnimationClip FindClip(params string[] tokens)
        {
            // Preserve caller priority: an exact, descriptive clip family such as
            // Idle_relaxed must win over a broad fallback such as Idle_crouching.
            foreach (string token in tokens)
            {
                AnimationClip match = clips.FirstOrDefault(clip =>
                    clip.name.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0);
                if (match != null) return match;
            }
            return null;
        }

        AnimationClip idle = FindClip("Idle_relaxed", "Idle");
        AnimationClip walk = FindClip("Walk_forwards", "Walk_formal", "Walk");
        AnimationClip run = FindClip("Run_jog_forwards", "Run_sprint", "Run");
        AnimationClip crouch = FindClip("Idle_crouching", "Walk_crouched");
        AnimationClip jump = FindClip("Jump_in_the_air", "Jump_take_off");
        AnimationClip death = FindClip("Death_fall_backwards", "Death");
        AnimationClip hit = FindClip("Hit_knockback", "Hit_to_the_chest", "Hit");
        AnimationClip fire = FindClip("Rifle_Aiming_Shoot", "Rifle_Shoot", "Shoot", "Fire");
        AnimationClip reload = FindClip("Rifle_Reload", "Reload");
        AnimationClip downed = FindClip("Idle_prone", "Downed", "Fallen", "Prone");
        AnimationClip revive = FindClip("Move_get_up_from_the_ground", "Getting_up", "Get_up", "Stand_up", "Revive");

        // The source pack has a ground-get-up animation but no dedicated prone idle.
        // Reuse the backward-fall clip as a held downed pose when no prone idle exists.
        // The Death state still plays its own one-shot instance of the same source clip.
        bool usingDownedFallback = downed == null;
        if (downed == null) downed = death;

        if (idle == null) idle = clips[0];
        if (walk == null) walk = idle;
        if (run == null) run = walk;

        EnsureFolder("Assets/ProjectOmega");
        EnsureFolder(OutputFolder);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Crouch", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Downed", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Aiming", AnimatorControllerParameterType.Bool);
        controller.AddParameter("LobbyIdle", AnimatorControllerParameterType.Bool);
        controller.AddParameter("Fire", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Reload", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Death", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Revive", AnimatorControllerParameterType.Trigger);

        AnimatorControllerLayer[] controllerLayers = controller.layers;
        controllerLayers[0].iKPass = true;
        controller.layers = controllerLayers;
        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        BlendTree locomotion = new BlendTree
        {
            name = "Omega Locomotion",
            blendType = BlendTreeType.Simple1D,
            blendParameter = "Speed",
            useAutomaticThresholds = false
        };
        AssetDatabase.AddObjectToAsset(locomotion, controller);
        locomotion.AddChild(idle, 0f);
        if (walk != idle)
            locomotion.AddChild(walk, 5.5f);
        if (run != idle && run != walk)
            locomotion.AddChild(run, 8.25f);

        AnimatorState locomotionState = machine.AddState("Locomotion", new Vector3(280f, 80f, 0f));
        locomotionState.motion = locomotion;
        machine.defaultState = locomotionState;

        // Dedicated lobby presentation state: relaxed idle until gameplay begins.
        AnimatorState lobbyIdleState = machine.AddState("Lobby Idle", new Vector3(280f, -100f, 0f));
        lobbyIdleState.motion = idle;
        AnimatorStateTransition enterLobbyIdle = locomotionState.AddTransition(lobbyIdleState);
        enterLobbyIdle.hasExitTime = false;
        enterLobbyIdle.duration = 0.18f;
        enterLobbyIdle.AddCondition(AnimatorConditionMode.If, 0f, "LobbyIdle");
        AnimatorStateTransition leaveLobbyIdle = lobbyIdleState.AddTransition(locomotionState);
        leaveLobbyIdle.hasExitTime = false;
        leaveLobbyIdle.duration = 0.18f;
        leaveLobbyIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "LobbyIdle");

        if (crouch != null)
        {
            AnimatorState crouchState = machine.AddState("Crouch", new Vector3(280f, 240f, 0f));
            crouchState.motion = crouch;
            AnimatorStateTransition enterCrouch = locomotionState.AddTransition(crouchState);
            enterCrouch.hasExitTime = false;
            enterCrouch.AddCondition(AnimatorConditionMode.If, 0f, "Crouch");
            AnimatorStateTransition leaveCrouch = crouchState.AddTransition(locomotionState);
            leaveCrouch.hasExitTime = false;
            leaveCrouch.AddCondition(AnimatorConditionMode.IfNot, 0f, "Crouch");
        }

        AddOneShot(machine, "Jump", jump, new Vector3(560f, 40f, 0f), "Jump", locomotionState);
        AddOneShot(machine, "Hit", hit, new Vector3(560f, 170f, 0f), "Hit", locomotionState);
        AddOneShot(machine, "Fire", fire, new Vector3(560f, 430f, 0f), "Fire", locomotionState);
        AddOneShot(machine, "Reload", reload, new Vector3(560f, 550f, 0f), "Reload", locomotionState);
        AnimatorState downedState = null;
        if (downed != null)
        {
            downedState = machine.AddState("Downed", new Vector3(820f, 420f, 0f));
            downedState.motion = downed;
            AnimatorStateTransition enterDowned = machine.AddAnyStateTransition(downedState);
            enterDowned.hasExitTime = false;
            enterDowned.duration = 0.12f;
            enterDowned.AddCondition(AnimatorConditionMode.If, 0f, "Downed");
        }

        AnimatorState reviveState = AddOneShot(machine, "Revive", revive,
            new Vector3(820f, 170f, 0f), "Revive", locomotionState, false);
        if (downedState != null)
        {
            AnimatorStateTransition leaveDowned = downedState.AddTransition(
                reviveState != null ? reviveState : locomotionState);
            leaveDowned.hasExitTime = false;
            leaveDowned.duration = 0.15f;
            leaveDowned.AddCondition(reviveState != null
                ? AnimatorConditionMode.If
                : AnimatorConditionMode.IfNot, 0f,
                reviveState != null ? "Revive" : "Downed");
        }

        AddOneShot(machine, "Death", death, new Vector3(560f, 300f, 0f), "Death", null);

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("PROJECT OMEGA",
            "Soldier Animator Controller created.\n\n" +
            "Imported clips found: " + clips.Length + "\n" +
            "Idle: " + idle.name + "\nWalk: " + walk.name + "\nRun: " + run.name + "\n" +
            "Crouch: " + (crouch != null ? crouch.name : "not found") + "\n" +
            "Jump: " + (jump != null ? jump.name : "not found") + "\n" +
            "Hit: " + (hit != null ? hit.name : "not found") + "\n" +
            "Fire: " + (fire != null ? fire.name : "procedural weapon recoil (no firearm FBX clip)") + "\n" +
            "Reload: " + (reload != null ? reload.name : "procedural bolt feedback when a bolt marker exists") + "\n" +
            "Downed: " + (downed != null ? downed.name : "not found") +
                (usingDownedFallback ? " (fallback: held fall pose)" : "") + "\n" +
            "Revive: " + (revive != null ? revive.name : "not found") + "\n" +
            "Death: " + (death != null ? death.name : "not found") + "\n\n" +
            "Assign the imported character Avatar to the Animator and verify Humanoid retargeting.",
            "OK");
        Debug.Log("PROJECT OMEGA: Animator Controller generated at " + ControllerPath);
    }

    private static AnimatorState AddOneShot(AnimatorStateMachine machine, string stateName,
        AnimationClip clip, Vector3 position, string trigger, AnimatorState returnState,
        bool useAnyStateTransition = true)
    {
        if (clip == null) return null;
        AnimatorState state = machine.AddState(stateName, position);
        state.motion = clip;
        if (useAnyStateTransition)
        {
            AnimatorStateTransition enter = machine.AddAnyStateTransition(state);
            enter.hasExitTime = false;
            enter.duration = 0.08f;
            enter.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        }

        if (returnState != null)
        {
            AnimatorStateTransition exit = state.AddTransition(returnState);
            exit.hasExitTime = true;
            exit.exitTime = 0.9f;
            exit.duration = 0.12f;
        }
        return state;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string folder = System.IO.Path.GetFileName(path);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
