# War Room Mission Board Data and Progression

**Status:** C++ data model and save-backed progression API added. Unreal compilation, Data Asset authoring, map launch wiring, and Android testing remain pending.

## Authoring
Create a `UOmegaMissionCatalog` Data Asset in Unreal Editor. Add one `FOmegaMissionDefinition` per mission and fill:
- Stable `MissionId` (for example, `OperationZero`).
- Localized display name and briefing text.
- Chapter index and difficulty label.
- Soft reference to the authored mission map.
- `bUnlockedByDefault` for the first mission only.
- Required completed mission IDs.
- Mission IDs to unlock after completion.

The first playable campaign entry should use `OperationZero` and be marked unlocked by default. Keep map references soft to avoid loading every mission map into memory.

## Blueprint API
- `GetMissionBoardEntries(Catalog)` returns all valid authored entries with `bIsUnlocked` and `bIsCompleted` derived from the local save.
- `CompleteMission(MissionId, Catalog)` validates that the mission exists and is currently unlocked, records completion, increments the existing completion count, unlocks authored follow-up missions, and writes once through the existing campaign save library.
- `SetMissionUnlocked` remains available for authored events and rewards.

The War Room widget should show locked entries as unavailable, display the briefing and difficulty for selected entries, and enable Start only when the entry is unlocked and has a valid map reference. The actual map travel and widget implementation must be wired in Unreal.

## Save compatibility
The SaveGame schema advances to version 5 and adds `CompletedMissionIds`. Existing saves load with an empty array for this new field; prior campaign counts and other fields are retained. Verify this migration against real version-3 and version-4 save files before release.

## Acceptance tests
- Build a catalog with one default mission, one prerequisite-locked mission, and one reward-unlocked mission.
- Confirm the board returns correct locked/unlocked/completed flags.
- Confirm locked or unknown missions cannot be completed.
- Complete the first mission, restart the app, and confirm completion and next-mission unlock persist.
- Confirm repeated completion does not increment the count again.
- Confirm empty map references cannot be launched by the eventual War Room UI.
- Compile and exercise on an actual Android device.
