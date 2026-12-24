# Tactical Mobile Squad Commands

## Runtime controls

The Android mobile HUD exposes the squad command controls alongside the existing combat buttons:

- **FORM** cycles Wedge, Column, Line, Echelon Left, and Echelon Right.
- **FOLLOW**, **HOLD**, and **REGROUP** issue the corresponding squad order.
- **COVER** asks each registered squad controller to reserve and move to its nearest available `AOmegaCoverAnchor` within the controller's configured search radius.
- **MOVE** arms destination selection. The next touch on the world surface is deprojected through the owning player camera and visibility-traced; registered soldiers receive staggered destinations around the selected point.

The squad status line reports the manager's registered soldier count and current formation. **ROLE** assigns a specialist to the next registered soldier in sequence, cycling Medic, Sniper, Support, and Rifleman. On initial discovery, the manager assigns Medic to slot 1, Sniper to slot 2, Support to slot 3, and Rifleman to remaining slots. Role profiles adjust formation depth/lateral spacing and movement speed. The MEDIC +30 action checks for a registered Medic and restores up to 30 health to the living player, with a 20-second manager cooldown. The SUPPLY +30 action checks for a registered Support soldier and adds up to 30 reserve rounds to the player’s active weapon, respecting that weapon’s reserve cap, with a 25-second manager cooldown. Both actions fail safely when the required specialist is absent, the player does not need the resource, or the cooldown has not expired. The mobile HUD reports success or a concise unavailable reason; no Blueprint widget asset is required. A registered Sniper scans for living `AOmegaEnemyCharacter` enemies within its configured range and forward arc, confirms a clear Visibility trace, then applies a precision hit using the player controller for elimination credit. Sniper fire has configurable damage/cooldown, a five-round magazine, 20 reserve rounds, and a three-second reload. The character exposes aiming, firing, and reloading state flags for an AnimBP. **OVERWATCH** sends registered snipers to the best authored sniper anchor: place an `AOmegaCoverAnchor` above the squad leader, enable **Sniper Overwatch Position**, and ensure it is reachable by NavMesh. At arrival, the sniper uses the anchor crouch preference.

## Level setup

1. On Android, `AOmegaMobilePlayerController` creates one `AOmegaSquadManager` automatically when the level does not already contain one. For non-Android gameplay, place one manager in the level.
2. The manager resolves the player pawn automatically when possible; an explicitly assigned `SquadLeader` may be used in placed-manager setups.
3. Ensure squad characters are possessed by `AOmegaSquadAIController` and have navigation enabled.
4. Place `AOmegaCoverAnchor` actors at intended cover positions. These are authored cover points, not automatically detected geometry.
5. Ensure the ground/world surfaces intended for MOVE selection block the Visibility trace channel.
6. Provide a valid NavMesh covering squad routes and destinations.

## Limits and verification

- MOVE is a point-order helper, not a full tactical map, minimap, drag-to-place formation editor, or obstacle-aware squad planner. Individual destinations are staggered in a simple row pattern; narrow passages can still cause crowding. The AI controller holds the MoveToPoint order until it reaches its assigned destination, then changes to HoldPosition.
- COVER selects the nearest available authored anchor, not the safest anchor by threat, line-of-sight, or ballistic exposure.
- Sniper support only recognizes `AOmegaEnemyCharacter` as hostile. It requires the enemy to be inside the sniper forward arc and a clear Visibility-channel trace. High-ground overwatch requires manually placed and flagged anchors plus valid NavMesh. The character exposes aiming/firing/reloading state flags, but actual aim/fire/reload clips and an AnimBP state machine still need to be authored and assigned; source code does not create animation assets. The current low stance is crouching, not a true prone pose.
- The manager only commands soldiers successfully registered with it. Runtime-spawned soldiers must be registered after AI possession.
- If no manager is placed, the legacy Follow/Hold/Regroup path remains available, while FORM/COVER/MOVE and specialist abilities require the manager.
- These source changes have not been compiled in Unreal Engine or tested in an Android APK/device in this environment. Validate UMG touch routing, screen-space deprojection, Visibility collision, NavMesh pathing, and squad spacing in UE 5.6 before release.
