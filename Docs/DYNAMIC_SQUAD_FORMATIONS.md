# Dynamic squad formations

## Supported formations

Each squad AI controller can be assigned one of five leader-relative formations using `SetSquadFormation`:

- **Wedge** (default): soldiers alternate left/right behind the leader, widening by row.
- **Column**: soldiers follow in a single file with unique depth slots.
- **Line**: soldiers spread left/right across the leader's rear line.
- **Echelon Left / Echelon Right**: soldiers form a diagonal line on the selected side.

The formation is calculated from the leader's actor transform, so it rotates with the leader. Slot indices are zero-based and should be unique within a squad. Set each soldier's `FormationSlotIndex` in the placed character instance or call `SetFormationSlotIndex` at spawn time.

## Runtime controls

- `SetSquadFormation(EOmegaSquadFormation)` changes the formation and forces an immediate target refresh.
- `SetFormationSlotIndex(int32)` changes the individual soldier's slot.
- `SetSquadLeader(APawn*, bool)` assigns the leader.
- `GetFormationTargetLocation()` exposes the computed world-space target for UI/debugging.
- `SetSquadOrder` retains Follow, Regroup, and Hold Position behavior.

Tune `FormationLateralSpacing`, `FormationDepthSpacing`, `FormationLineSpacing`, `FollowDistance`, and `FormationFollowTolerance` on the controller defaults or Blueprint subclass. The current follow update cadence remains throttled to reduce repeated path requests.

## Authoring and testing checklist

1. Give every soldier a distinct slot index starting at zero.
2. Assign the same formation type to every controller in the squad.
3. Assign the same leader pawn to every soldier.
4. Ensure the level has NavMesh coverage across the expected formation area.
5. Test turns, narrow doors, stairs, slopes, leader sprinting/stopping, and switching formations while moving.
6. Check that soldiers do not overlap; increase spacing for larger body/gear silhouettes.
7. Confirm animation Blueprint locomotion reacts to actual movement speed and crouch/run state.

This change computes formation targets and issues navigation requests; it does not add a squad-wide manager that automatically discovers/spawns squad members, auto-assign slot indices, or broadcasts formation changes to every controller. Those remain gameplay orchestration responsibilities. No Unreal 5.6 compile, visual editor test, or Android APK build was performed for this source change.
