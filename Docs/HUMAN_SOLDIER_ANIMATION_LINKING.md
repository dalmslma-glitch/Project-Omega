# Human Soldier Animation Linking - Unreal Editor Procedure

## What is automated

Run `Tools/Unreal/FinalizeHumanSquadAnimationProfile.py` inside Unreal Editor 5.6 after the character has been imported and clips have been retargeted. It:

- Reads the character Skeleton from `/Game/Characters/HumanSquad/SK_HumanSoldier`.
- Scans only the approved target folder `/Game/Characters/HumanSquad/Animations`.
- Assigns known sequence slots only when the sequence uses the exact same Skeleton asset as the character.
- Creates or updates `DA_HumanSoldier_AnimationProfile`.
- Reports missing clips and rejects mismatched Skeletons rather than silently linking them.

## Required manual Unreal Editor work

1. Import `Military_Male_01 (1).glb` with the Interchange glTF pipeline. Confirm the resulting mesh path; if its name differs, update `CHARACTER_MESH_PATH` in the finalizer.
2. Run `ImportHumanSquadAssets.py` to import original FBX clips under `/Game/Characters/HumanSquad/SourceAnimations`.
3. Inspect source and target Skeleton hierarchies. Create source/target IK Rigs and an IK Retargeter as needed. Preview each retargeted clip and save only approved results to `/Game/Characters/HumanSquad/Animations`.
4. Create an Animation Blueprint derived from `UOmegaCharacterAnimInstance`. Build locomotion and stance state machines using GroundSpeed, Direction, bIsInAir, bIsCrouched, bSquadCrouchMode and bSquadProneMode. Add weapon action states only after weapon clips are approved.
5. Set `ANIMATION_BLUEPRINT_CLASS_PATH` in the finalizer to the generated class path, for example `/Game/Characters/HumanSquad/ABP_HumanSoldier.ABP_HumanSoldier_C`, then run the script again.
6. Assign the resulting Data Asset to the squad character Blueprint's `DefaultSquadAnimationProfile` and assign the imported Skeletal Mesh to its Mesh component.
7. Run `AuditSquadAnimationProfiles.py`, preview every state in a test map, then perform Android device QA.

## Current source coverage

The uploaded KinemIQ source set includes idle, walk, jog/sprint, crouch idle/walk, get-up, jump phases, hit reactions and death candidates. Filenames do not prove compatibility. Turn-left/right, prone idle/crawl, and sniper aim/fire/reload candidates are not confirmed in the supplied list. The finalizer leaves unavailable slots empty.

## Acceptance boundary

The finalizer is an Unreal Editor automation script, not an Unreal run performed by GitHub. The profile is not gameplay-ready until the script is run in the actual project, a valid Animation Blueprint is assigned, all required locomotion clips pass skeleton checks, and the AnimBP transitions are previewed and tested in a packaged Android build.
