# Operation Zero — Objective Actor and Mission Director

## Added source
- `AOmegaMissionObjectiveActor`: reusable box-trigger objective with an editable stable `ObjectiveId`, display name, and completion event.
- `AOmegaOperationZeroMissionDirector`: ordered objective coordinator. It accepts only the next expected ID, reports progress, and saves the accepted sequence through the existing campaign save library.
- `UOmegaSaveGame` now includes `OperationZeroCompletedObjectiveIds`.

## Default objective order
1. `OZ_REACH_COMMAND_CAMP`
2. `OZ_COMPLETE_INFANTRY_RANGE`
3. `OZ_REACH_VEHICLE_PAD`
4. `OZ_RESCUE_OUTPOST`
5. `OZ_REACH_EXTRACTION`

## Required level setup
Place one mission director and five objective actors in the Operation Zero level. Set each objective actor's ID to the exact corresponding ID above. Bind the director's `OnProgressChanged` and `OnMissionFinished` delegates to the mission HUD / completion flow.

## Save behavior
The director stores accepted objective IDs in the campaign save slot and restores the longest completed prefix of the configured sequence. If the save cannot be written, the current in-memory run continues but persistence is not guaranteed.

## Limitations
This is source-level mission progression, not a completed playable mission. The trigger actor itself does not gate its overlap on prerequisite state; the director ignores out-of-order completion events, but a mistakenly entered out-of-order objective actor can still mark itself complete locally. The mobile HUD now polls the mission director and displays the next objective / completion count. Actor placement, Blueprint delegate reactions, map save, Unreal compile, and runtime test remain outstanding.
