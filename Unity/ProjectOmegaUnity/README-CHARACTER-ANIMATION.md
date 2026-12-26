# PROJECT OMEGA — Saqr & Barq character animation setup

This is the Unity wiring guide for the two approved hero slots:
- Saqr (الصقر), squad leader.
- Barq (البرق), deputy leader.

## Required model assets
Import one rigged humanoid FBX for each hero, with a compatible humanoid skeleton.
Keep the two distinct source appearances; do not duplicate one face over the other.
The reference photographs are design references, not rigged 3D assets. A model, skin weights,
materials, and animation clips still need to be supplied/imported before the heroes can animate.

## Per-character prefab
1. Create a root GameObject with Animator, CharacterController (for playable characters),
   CharacterIdentity, and OmegaAnimationDriver.
2. Assign the rig's Avatar to Animator and assign the Animator Controller.
3. Assign the same Animator and CharacterController references in OmegaAnimationDriver.
4. Set Animator.applyRootMotion off; movement is driven by PlayerMovement/CharacterController.
5. Add the prefab to the corresponding OmegaCharacterSlot in OmegaCharacterRoster.

## Animator parameters
Create these parameters with the exact types:
- Speed (Float): idle / walk / run blend.
- Grounded (Bool): grounded state.
- VerticalSpeed (Float): jump/fall blend.
- Crouch (Bool): crouch locomotion.
- Aiming (Bool): aim pose.
- LobbyIdle (Bool): lobby idle state.
- Jump (Trigger), Fire (Trigger), Reload (Trigger).

Build a locomotion Blend Tree using Speed and appropriate imported idle, walk, and run clips.
Use Grounded and VerticalSpeed for jump/fall transitions. Add crouch, aim, fire and reload
states using the corresponding clips. For lobby, use an idle loop with subtle breathing/weight-shift
animation and set LobbyIdle true.

## Mobile/gameplay wiring
- Call SetCrouching and SetAiming from the mobile input/controller.
- Call PlayJump, PlayFire, and PlayReload from the corresponding gameplay events.
- For the lobby showcase, set showAllCharactersInLobby true and assign both character roots.
  Selection events still identify the active hero; both showcase models remain visible.

## Current implementation boundary
The C# driver and roster wiring are committed. This repository update does not include rigged
FBX models, animation clips, an Animator Controller asset, facial rigs, or a tested Unity scene.
Those assets must be imported and assigned in Unity before visible animation can be verified.
No Unity compilation or Android build/device test has been performed yet.


## Additional animation event and lobby showcase components

- Add OmegaAnimationEventBridge to the character root (or a nearby gameplay bridge object).
- Connect WeaponController.onFire to OmegaAnimationEventBridge.OnWeaponFired.
- Connect WeaponController.onReloadStarted to OmegaAnimationEventBridge.OnReloadStarted.
- Connect the jump, aim, and crouch UI events to the matching public bridge methods.
- Add OmegaLobbyIdleMotion to each character's visual model root for subtle breathing and
  upper-body sway while displayed in the lobby. This is a transform-only placeholder motion;
  imported skeletal idle clips should replace or complement it for production quality.
- Keep the bridge and idle motion references assigned on both Saqr and Barq prefabs.

The two lobby character roots can remain enabled together by setting
OmegaCharacterRoster.showAllCharactersInLobby to true. The selection index still tracks
which hero is selected for gameplay.


## Mobile controls to animation bridge

On the player prefab, assign the OmegaAnimationEventBridge reference on MobileCombatInput.
The mobile input component now forwards:
- AimDown / AimUp to aiming animation state.
- JumpPressed to the jump animation trigger.
- CrouchDown / CrouchUp to crouch animation state.

For firing and reloading, connect WeaponController.onFire to
OmegaAnimationEventBridge.OnWeaponFired and WeaponController.onReloadStarted to
OmegaAnimationEventBridge.OnReloadStarted in the Inspector. This ensures the animation
plays only when the weapon actually fires or a reload really begins.
Connect the lobby/gameplay screen transitions to OnLobbyShowcaseEntered and
OnGameplayEntered respectively.

OmegaAnimationDriver now attempts to find a CharacterController in its parent hierarchy
when one is not assigned explicitly. Still verify the final prefab hierarchy in Unity.


## Actual crouch capsule and automatic gameplay event hookup

PlayerMovement now changes the CharacterController capsule height and center when crouch
is pressed, and reduces movement speed while crouched. It restores the standing capsule
when crouch is released. Jump is blocked while crouched and emits an onJump UnityEvent
only when a grounded jump actually starts.

OmegaAnimationEventBridge can auto-find PlayerMovement and WeaponController in its parent
hierarchy. It subscribes to the movement jump event and weapon fire/reload events while
enabled, then removes listeners when disabled. Put the bridge on the same player hierarchy
as those components or assign references in the Inspector. MobileCombatInput forwards
crouch to both PlayerMovement and the animation bridge.

Unity Inspector references, Animator Controller parameters, rigged models, animation clips,
and in-editor play testing are still required to validate the final assembled character.


## Crouch and jump gameplay behavior

The mobile crouch callbacks now change the actual CharacterController capsule and reduce
movement speed, then restore standing height only when the space above the character is
clear. The clearance query ignores colliders belonging to the player hierarchy.
Jump is blocked while crouched and raises an event only when a grounded jump starts.
The animation bridge listens to the actual jump event and the weapon fire/reload events,
so those animation triggers follow successful gameplay actions rather than button taps.


## Generated starter Animator Controller

After the source FBX files have been staged and imported, run:
`PROJECT OMEGA > Characters > Build Soldier Animator Controller`.

The editor utility scans imported clips under `Assets/ProjectOmega/Animations` and creates
`Assets/ProjectOmega/AnimationControllers/OmegaSoldier.controller`. It builds a Speed-based
idle/walk/run blend tree when matching clips exist and adds the driver parameters:
Speed, Grounded, VerticalSpeed, Crouch, Aiming, LobbyIdle, Fire, Reload, Jump, Hit and Death.
The event bridge now forwards SoldierHealth damage and death events to Hit and Death triggers.

This controller is a starting point, not a completed character rig. Assign the actual character
Avatar, inspect humanoid bone mapping, and verify every animation clip is compatible with that
Avatar. The available source FBX list does not include dedicated firearm fire/reload clips, so
those triggers remain without a matching motion until such clips are supplied. Do not force
Humanoid retargeting if Unity reports an incompatible skeleton.

Run the PROJECT OMEGA readiness audit after generation. It checks for the controller,
required parameters, and imported soldier animation clips. It cannot verify visual retargeting;
that still requires Play Mode testing with the actual model.
