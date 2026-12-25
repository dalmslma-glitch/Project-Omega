# Human Squad Animation Inventory and Retargeting Plan

## Source inventory

The repository currently contains 35 FBX animation source files in this folder. They are source clips only: their presence does not mean Unreal imported them, that they match the Military Male 01 skeleton, or that they play correctly.

| Gameplay purpose | Available source FBX | Planned profile slot | Status |
|---|---|---|---|
| Idle | `Idle_relaxed.fbx` | `Idle` | Candidate; skeleton check required |
| Walk | `Walk_forwards.fbx` | `Walk` | Candidate; skeleton check required |
| Run | `Run_jog_forwards.fbx` or `Run_sprint.fbx` | `Run` | Candidate; choose speed after preview |
| Crouch idle | `Idle_crouching.fbx` | `CrouchIdle` | Candidate |
| Crouch walk | `Walk_crouched_forwards.fbx` | `CrouchWalk` | Candidate |
| Prone idle / crawl | None identified | `ProneIdle` / `ProneCrawl` | Missing; acquire or create |
| Turn left / right | None identified | `TurnLeft` / `TurnRight` | Missing; create from turn-in-place clips |
| Get up | `Move_get_up_from_the_ground.fbx` | Stand-up transition | Candidate |
| Climb | `Move_climb_up_1_m.fbx` | Climb action | Candidate |
| Jump | `Jump_take_off.fbx`, `Jump_in_the_air.fbx`, `Jump_landing.fbx` | Jump states | Candidate |
| Hit reactions | `Hit_to_the_chest.fbx`, `Hit_to_the_head.fbx`, `Hit_knockback.fbx` | Hit reactions | Candidate |
| Death | `Death_fall_backwards.fbx` | Death | Candidate |
| Dodge | `Dodge_roll.fbx` | Tactical dodge | Candidate |
| Weapon actions | `Punch_jab_left_2.fbx`, `Punch_cross_right_2.fbx`, `Punch_hook_right_2.fbx`, `Sword_slash.fbx` | Combat prototypes | Not rifle-ready; weapon-specific clips still needed |
| Interactions | `Action_interact.fbx`, `Action_pick_up_from_a_table.fbx` | Interaction | Candidate |
| Carry walk | `Walk_carrying.fbx` | Carry / wounded movement | Candidate; inspect meaning and pose |

Other supplied files include sitting, talking, sword and zombie-themed motions. Keep them as optional source clips until their suitability is reviewed.

## Required Unreal 5.6 retarget procedure

1. Import the character first and confirm that a Skeletal Mesh and Skeleton exist under `/Game/Characters/HumanSquad`.
2. Run `Tools/Unreal/ImportHumanSquadAssets.py`. It imports FBX clips into `/Game/Characters/HumanSquad/SourceAnimations` while retaining each FBX source skeleton; it deliberately does not force the Military Male 01 Skeleton onto unrelated clips.
3. Inspect the source Skeleton hierarchy, root bone, pelvis, spine, neck, head, arms, hands, legs, feet, and reference pose. Compare them with the target character Skeleton.
4. If skeletons differ, create an IK Rig for the source and target, define matching retarget chains, and create an IK Retargeter. Set retarget root carefully; preview the retargeted clips before saving production assets.
5. Check scale, facing direction, foot sliding, root motion, hand positions, weapon grip, shoulder deformation, and clipping. Fix retarget pose offsets where necessary.
6. Save approved retargeted sequences to `/Game/Characters/HumanSquad/Animations`. Keep original source imports in `SourceAnimations` unchanged.
7. Assign only approved target-skeleton clips to `UOmegaSquadAnimationProfile` / its Data Asset. The current C++ profile requires Idle, Walk, Run, TurnLeft, TurnRight and an Animation Blueprint class for its required-locomotion check.
8. Create or configure the Animation Blueprint state machine and test transitions for standing, walking, sprinting, crouching, prone, hit, death, weapon aiming, firing, and reload. A Data Asset alone does not create the state machine.
9. Run `Tools/Unreal/AuditSquadAnimationProfiles.py` and manually preview every approved animation in a test map.

## Acceptance gates

- [ ] All 35 source FBX files are present and readable.
- [ ] Character import produces a valid Skeletal Mesh and Skeleton.
- [ ] Source and target bone hierarchies have been compared.
- [ ] IK retargeting completed where required.
- [ ] No obvious pose distortion, foot sliding, scale or facing errors.
- [ ] Required locomotion clips and Animation Blueprint are assigned.
- [ ] Crouch, prone, combat and weapon actions are separately reviewed.
- [ ] Transitions are tested in Unreal Editor and in a playable build.
- [ ] Android performance and memory use are profiled.

## Important limitations

This repository inventory is based on filenames only. It cannot establish clip duration, skeleton identity, root-motion settings, frame rate, license provenance, or visual quality. The FBX files have not been imported or previewed in Unreal in this workflow. The importer now separates source clips from approved target-skeleton animations to avoid silently assuming skeleton compatibility. Do not mark animation integration complete until the acceptance gates above pass.

The source character and animation assets also need their original license/attribution records retained. Verify the source archive's license terms before redistribution or commercial shipping.
