# Tactical Mobile Squad Commands

## Runtime controls

The Android mobile HUD exposes the squad command controls alongside the existing combat buttons:

- **FORM** cycles Wedge, Column, Line, Echelon Left, and Echelon Right.
- **FOLLOW**, **HOLD**, and **REGROUP** issue the corresponding squad order.
- **COVER** asks each registered squad controller to reserve and move to its nearest available `AOmegaCoverAnchor` within the controller's configured search radius.
- **MOVE** arms destination selection. The next touch on the world surface is deprojected through the owning player camera and visibility-traced; registered soldiers receive staggered destinations around the selected point.

The squad status line reports the manager's registered soldier count and current formation. **ROLE** assigns a specialist to the next registered soldier in sequence, cycling Medic, Sniper, Support, and Rifleman. On initial discovery, the manager assigns Medic to slot 1, Sniper to slot 2, Support to slot 3, and Rifleman to remaining slots. Role profiles adjust formation depth/lateral spacing and movement speed. The MEDIC +30 action checks for a registered Medic and restores up to 30 health to the living player, with a 20-second manager cooldown. The SUPPLY +30 action checks for a registered Support soldier and adds up to 30 reserve rounds to the player's active weapon, respecting that weapon's reserve cap, with a 25-second manager cooldown. Both actions fail safely when the required specialist is absent, the player does not need the resource, or the cooldown has not expired. The mobile HUD reports success or a concise unavailable reason; no Blueprint widget asset is required. A registered Sniper scans for living `AOmegaEnemyCharacter` enemies within its configured range and forward arc, confirms a clear Visibility trace, then applies a precision hit using the player controller for elimination credit. Sniper fire has configurable damage/cooldown, a five-round magazine, 20 reserve rounds, and a three-second reload. The character exposes aiming, firing, and reloading state flags for an AnimBP. **OVERWATCH** sends registered snipers to the best authored sniper anchor: place an `AOmegaCoverAnchor` above the squad leader, enable **Sniper Overwatch Position**, and ensure it is reachable by NavMesh. At arrival, the sniper uses the anchor stance preference.

## Animation Blueprint authoring contract

Create a `UOmegaSquadAnimationProfile` Data Asset for each compatible human skeleton and assign its Animation Blueprint class plus the required locomotion clips. Optional action references are exposed for content review:

- Locomotion: Idle, Walk, Run, Turn Left, Turn Right.
- Crouch: Crouch Idle, Crouch Walk.
- Prone: Prone Idle, Prone Crawl.
- Sniper: Sniper Aim, Sniper Fire, Sniper Reload.

The profile validation helpers report locomotion, crouch, prone, and sniper clip completeness independently. The runtime profile application currently requires the Animation Blueprint class and all five locomotion references; optional tactical clips do not block applying a basic locomotion profile.

Use the native `UOmegaCharacterAnimInstance` as the AnimBP parent class. Its native update publishes per-frame data, so the graph should consume these variables directly rather than repeating an owner cast:
- `GroundSpeed`, `Direction`, `bIsMoving`, `bIsInAir`, and `bIsAccelerating` provide locomotion inputs.
- `bIsSquadCharacter` identifies an `AOmegaSquadCharacter`; `SquadRole` is the underlying `EOmegaSquadRole` byte (Rifleman=0, Medic=1, Sniper=2, Support=3).
- `bWantsRun`, `bSquadCrouchMode`, and `bSquadProneMode` expose movement intent and tactical stance.
- `bSquadSniperAiming`, `bSquadSniperFiring`, and `bSquadSniperReloading` expose sniper action flags.
- For non-squad characters, squad-only values reset to safe defaults each update. Generic `bIsCrouched` remains available for ordinary Unreal character crouch.

Use these AnimInstance variables directly in the AnimBP Event Graph; avoid duplicating owner-cast logic in every state machine. `GroundSpeed` drives locomotion BlendSpaces, `Direction` drives strafing where supported, and `bIsMoving` selects idle versus movement.

### Recommended state-machine layout

Build a main locomotion state machine with these states and guarded transitions:

1. **Airborne** — enter when `bIsInAir`; leave when grounded. Keep this transition higher priority than ordinary locomotion, but do not interrupt a required gameplay action montage unless the design explicitly allows it.
2. **Prone** — enter when `bIsSquadCharacter && bSquadProneMode`; choose Prone Idle when `!bIsMoving`, otherwise Prone Crawl. Exit when `!bSquadProneMode`.
3. **Crouch** — enter when `bIsSquadCharacter && bSquadCrouchMode`; blend Crouch Idle/Walk using `GroundSpeed`. Exit when `!bSquadCrouchMode`.
4. **Standing Locomotion** — use a 1D BlendSpace (Idle/Walk/Run) driven by `GroundSpeed`, or a 2D BlendSpace with `GroundSpeed` and `Direction` if directional clips exist. Use `bWantsRun` as a run-speed selector only when the BlendSpace requires a discrete run threshold; prefer measured speed for continuous blending.

Keep stance conditions mutually exclusive: Prone takes precedence over Crouch, and both take precedence over standing locomotion. If the character becomes airborne, return to the appropriate stance state after landing rather than forcing a standing pose.

For sniper actions, add an upper-body state machine or montage slot layered over the locomotion pose:
- Reload when `bSquadSniperReloading`.
- Fire when `!bSquadSniperReloading && bSquadSniperFiring`.
- Aim when `!bSquadSniperReloading && !bSquadSniperFiring && bSquadSniperAiming`.
- Otherwise use the locomotion pose without an upper-body sniper override.

Use transition priority **Reload > Fire > Aim > Locomotion**; return to Aim only while the aiming flag remains true. Clear the upper-body action pose when all three sniper flags are false. Add a role branch only if role-specific animation assets are authored; `SquadRole` alone does not create a role-specific pose.

Use a short upper-body slot or layered blend for sniper actions so lower-body locomotion can continue when appropriate. Keep reload montage completion and gameplay ammo timing synchronized; the authoritative ammo refill remains in the AI controller. The state machine is a recommended authoring layout, not an existing Blueprint asset.

For every state, configure the correct skeleton-compatible sequence, looping policy, blend duration, and root-motion policy. Test transitions while moving, crouching, changing targets, losing line of sight, and reloading. Do not assign clips from a different skeleton without retargeting and validating them first.

**Important scope:** these sequence references and state flags are an authoring contract, not animation assets. They do not create an AnimBP, retarget animations, or automatically play the listed sequences. Prone stance uses a shorter capsule while preserving the character's ground contact, checks clearance before standing, and requires a skeleton-compatible prone pose in the AnimBP to look correct. It is not a horizontal capsule and does not by itself create a crawl animation; tune and validate the pose, capsule dimensions, navmesh behavior, and transitions in Unreal.

## Animation profile asset audit

Run `Tools/Unreal/AuditSquadAnimationProfiles.py` inside Unreal Editor with the Python Editor Script Plugin enabled. It scans `/Game/Characters` for `OmegaSquadAnimationProfile` Data Assets, checks the Animation Blueprint class and required locomotion references, reports incomplete optional crouch/prone/sniper clip groups, and flags profiles whose referenced sequences use multiple skeletons. The audit is read-only and does not save or modify assets. It is a structural check only; it cannot certify AnimBP compatibility, retarget quality, transitions, or visual playback.

## Level setup

1. On Android, `AOmegaMobilePlayerController` creates one `AOmegaSquadManager` automatically when the level does not already contain one. For non-Android gameplay, place one manager in the level.
2. The manager resolves the player pawn automatically when possible; an explicitly assigned `SquadLeader` may be used in placed-manager setups.
3. Ensure squad characters are possessed by `AOmegaSquadAIController` and have navigation enabled.
4. Place `AOmegaCoverAnchor` actors at intended cover positions. These are authored cover points, not automatically detected geometry. Enable **Prone At Cover** on anchors where a low profile is appropriate; otherwise the existing crouch preference is used.
5. Ensure the ground/world surfaces intended for MOVE selection block the Visibility trace channel.
6. Provide a valid NavMesh covering squad routes and destinations.

## Limits and verification

- MOVE is a point-order helper, not a full tactical map, minimap, drag-to-place formation editor, or obstacle-aware squad planner. Individual destinations are staggered in a simple row pattern; narrow passages can still cause crowding. The AI controller holds the MoveToPoint order until it reaches its assigned destination, then changes to HoldPosition.
- COVER selects the nearest available authored anchor, not the safest anchor by threat, line-of-sight, or ballistic exposure.
- Sniper support only recognizes `AOmegaEnemyCharacter` as hostile. It requires the enemy to be inside the sniper forward arc and a clear Visibility-channel trace. High-ground overwatch requires manually placed and flagged anchors plus valid NavMesh. The character exposes aiming/firing/reloading state flags, but actual clips and an AnimBP state machine still need to be authored and assigned.
- The manager only commands soldiers successfully registered with it. Runtime-spawned soldiers must be registered after AI possession.
- If no manager is placed, the legacy Follow/Hold/Regroup path remains available, while FORM/COVER/MOVE and specialist abilities require the manager.
- These source changes have not been compiled in Unreal Engine or tested in an Android APK/device in this environment. Validate UMG touch routing, screen-space deprojection, Visibility collision, NavMesh pathing, animation transitions, and squad spacing in UE 5.6 before release.

## Prone stance validation checklist

Before enabling **Prone At Cover** in a shipping map, validate each supported squad skeletal mesh and capsule setup in Unreal Engine 5.6:

- Enter prone on flat ground, on a slope, beside a wall, and while close to another Pawn; confirm the capsule stays grounded and does not tunnel through blocking geometry.
- Attempt to stand under a low ceiling and beside overhangs; the character must remain fully prone when the standing capsule overlaps blocking geometry.
- Force a swept stand-up move to stop partway; the actor must return to its original prone location and retain its short capsule.
- Test prone-to-crouch, crouch-to-prone, cover exit, squad regroup, and possession loss; verify stance flags, capsule dimensions, mesh offset, and movement speed stay synchronized.
- Confirm the selected prone idle/crawl animations are retargeted to the exact squad skeleton and that the AnimBP reads `IsSquadProneMode()`.
- Repeat on target Android devices and inspect frame time, collision behavior, and NavMesh pathing. Source changes alone do not constitute a successful Unreal or Android test.
