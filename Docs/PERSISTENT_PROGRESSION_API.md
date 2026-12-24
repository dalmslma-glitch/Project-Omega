# Persistent Progression API

**Status:** C++ source added; Unreal compilation and Android runtime validation are still pending.

`UOmegaProgressionLibrary` exposes Blueprint-callable functions for campaign systems and future Citadel UI. Each setter loads the existing campaign save, changes one value, and commits through `UOmegaSaveGameLibrary`, preserving the existing primary/backup save-slot behavior.

## Blueprint-callable setters

- `SetMissionUnlocked(MissionId, bUnlocked)`: add/remove a mission ID from the unlocked mission list.
- `SetVehicleUnlocked(VehicleId, bUnlocked)`: add/remove a vehicle ID from the garage unlock list.
- `SetMissionChoice(MissionId, ChoiceValue)`: store a mission-authored choice value.
- `SetEquippedCosmetic(SlotId, CosmeticId)`: store a cosmetic identifier per equipment slot; `None` clears the slot.
- `SetWorldPresentation(WeatherPresetId, TimeOfDayHours)`: store an authored weather preset and clamp time to 0–23.99 hours.
- `SetLastVisitedHubStation(StationId)`: remember the last Citadel station.
- `SetPhotoModeUnlocked(bUnlocked)`: store campaign Photo Mode unlock state.

## Data contract

The SaveGame schema advances from version 3 to version 4. New data includes unlocked mission and vehicle IDs, mission choice values, equipped cosmetic IDs, world presentation, last hub station, and Photo Mode unlock state. Existing campaign, checkpoint, survival, callsign, and voice-language fields remain.

IDs are content identifiers, not display strings. Use stable names such as `OperationZero`, `Utility4x4`, `CommanderHelmet`, and `WarRoom`; resolve display names and assets separately through authored Data Assets or localization tables.

## Integration example

In a Blueprint mission completion event, call `SetMissionUnlocked` for the next authored mission and `SetMissionChoice` with the mission's selected outcome. Use `UOmegaSaveGameLibrary::LoadCampaignProgress` to read saved state for UI and mission flow.

The functions return the result of the existing save operation. Callers must handle `false` and must not show a successful-save message unless the function returns true.

## Validation still required

- Compile with the project's configured Unreal Engine 5.6 toolchain.
- Confirm old version-3 save slots load with defaults for the new fields.
- Exercise every setter and verify values survive app restart.
- Test backup recovery and low-storage/write-failure handling on Android.
- Verify the hub, garage, mission board, cosmetics, weather, and Photo Mode consumers actually read these saved values.