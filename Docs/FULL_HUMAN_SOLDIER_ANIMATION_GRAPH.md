# PROJECT OMEGA - Full Human Soldier Animation Graph Specification

## Animation instance data

`UOmegaCharacterAnimInstance` now exposes the core runtime values for an Unreal Animation Blueprint:

- Locomotion: `GroundSpeed`, `Direction`, `bIsMoving`, `bIsAccelerating`, `bWantsRun`, `bIsSprinting`.
- Air movement: `bIsInAir`, `VerticalSpeed`.
- Aim offsets: `AimPitch`, `AimYaw` (clamped for a practical upper-body aim blend).
- Stances: `bIsCrouched`, `bSquadCrouchMode`, `bSquadProneMode`, `bIsProne`.
- Weapon action flags: `bIsWeaponAiming`, `bIsWeaponFiring`, `bIsWeaponReloading`. At present these mirror the squad sniper action flags; they are not yet a general weapon/equipment state system.

## Required Animation Blueprint graph

Create `ABP_HumanSoldier` derived from `UOmegaCharacterAnimInstance`, using the character's imported Skeleton.

### Locomotion
- Create a 2D Blend Space using Direction (-180..180) and GroundSpeed (0..SquadRunSpeed).
- Add idle at zero speed, forward/backward/left/right walk samples, and sprint samples only after each clip is approved and retargeted.
- Use separate Blend Spaces for crouched movement and prone crawling. Do not reuse standing clips for prone.
- Use a start/stop transition or inertial blend to avoid abrupt pose changes.
- Use turn-in-place assets only after real left/right clips are added; do not fake them by reversing an unrelated animation.

### Air movement
- State sequence: Grounded -> JumpStart -> JumpLoop while falling -> JumpLand when grounded.
- Use `bIsInAir` and `VerticalSpeed` to select ascent/descent poses and land transition.
- Do not trigger JumpStart on every frame; use a transition rule and a one-shot sequence.

### Stances and combat
- Route standing/crouch/prone to distinct locomotion sub-state machines.
- Use `AimPitch` and `AimYaw` for an upper-body Aim Offset only when compatible aim poses exist.
- Fire and reload must be montage/action states with weapon-specific clips and hand/weapon sockets aligned.
- HitReact and Death are one-shot full-body or layered actions, with gameplay interruption rules.
- GetUp is a one-shot transition from prone/grounded to standing only after collision/stance logic permits it.

## Current source clip candidates

The finalizer recognizes the following source names if they have already been retargeted and saved in the approved target folder:
- Idle: `Idle_relaxed`
- Walk: `Walk_forwards`
- Run: `Run_sprint` or `Run_jog_forwards`
- Crouch: `Idle_crouching`, `Walk_crouched_forwards`
- Jump: `Jump_take_off`, `Jump_in_the_air`, `Jump_landing`
- Get up: `Move_get_up_from_the_ground`
- Hit: `Hit_knockback`
- Death: `Death_fall_backwards`

Turn-left/right, prone idle/crawl and rifle aim/fire/reload are not confirmed in the uploaded inventory. Sniper flags exist in C++ but the current animation sources do not prove that matching weapon clips exist.

## Execution order in Unreal Editor 5.6

1. Import the GLB character and confirm the actual Skeletal Mesh and Skeleton asset paths.
2. Import original FBX files to `SourceAnimations`.
3. Compare skeletons and use IK Rig/IK Retargeter where needed. Preview and approve each retargeted clip.
4. Save approved target-skeleton AnimSequences in `/Game/Characters/HumanSquad/Animations`.
5. Run `FinalizeHumanSquadAnimationProfile.py` in Unreal Editor Python. It links only clips whose Skeleton object matches the character Skeleton.
6. Create the Animation Blueprint graph described above and set its generated class path in the finalizer.
7. Assign the Data Asset to the squad character Blueprint and assign the correct Skeletal Mesh.
8. Preview all states and transitions in a test map, then build and profile on Android.

## Honest status

C++ animation data and the profile's sequence slots are prepared in source. This repository change does not create Unreal's visual Animation Blueprint graph automatically, does not import FBX/GLB assets into a running Unreal project, and does not establish that any source clip is compatible. No Unreal compile, editor preview, packaged build, or Android test has been run as part of this change.
