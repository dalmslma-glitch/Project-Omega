# OMEGA Garage Selection and Unlocks

**Status:** Save-backed garage data and selection API added. UI, vehicle gameplay, Unreal compile, and Android QA remain pending.

## Vehicle catalog setup
Create a `UOmegaVehicleCatalog` Data Asset. Add one `FOmegaVehicleDefinition` per vehicle with:
- Stable unique `VehicleId`.
- Localized `DisplayName`, category, and control mode.
- Seat count, fictional gameplay durability, and squad-carry capability.
- `bUnlockedByDefault` for the starter vehicle only.
- Optional static or skeletal visual mesh, animation class, component meshes, and a configured `VehiclePawnClass`.

Do not mark a vehicle playable just because it has a display name or a mesh. The garage API exposes separate `bHasVehicleVisual` and `bHasPlayablePawnClass` flags so the UI can show incomplete prototypes honestly.

## Blueprint API
- `GetGarageEntries(Catalog)` returns authored vehicles in catalog order with unlock and selected state plus visual/Pawn readiness.
- `SelectVehicle(VehicleId, Catalog)` succeeds only for an authored, unlocked vehicle and persists its ID.
- `SetVehicleUnlocked(VehicleId, bUnlocked)` grants or revokes a vehicle unlock.

The Garage widget should disable selection for locked entries. It should show a distinct prototype/incomplete state when no mesh or Pawn class is configured. Do not spawn or enter a vehicle until a valid Pawn class and the corresponding vehicle implementation are available.

## Save data
Save schema advances to version 6 and stores `SelectedVehicleId`. Existing v5 saves should retain their previous progression fields and initialize the new ID to `None`; verify migration with real save files before release.

## Acceptance tests
- Add one starter vehicle, one locked vehicle, and one unlocked vehicle with missing assets.
- Confirm the garage returns correct lock/selection/readiness flags.
- Confirm selecting a locked or unknown vehicle fails without changing the save.
- Unlock and select a vehicle, force-close, relaunch, and verify the selection persists.
- Revoke an equipped vehicle and define the desired fallback behavior before shipping.
- Compile with Unreal 5.6 and test the garage on physical Android hardware.
