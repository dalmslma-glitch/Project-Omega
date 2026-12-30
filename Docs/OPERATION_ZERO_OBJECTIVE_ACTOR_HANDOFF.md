# Operation Zero — Objective Actor and Mission Director

## Added source
- `AOmegaMissionObjectiveActor`: reusable box-trigger objective with a stable editable ID and completion event.
- `AOmegaOperationZeroMissionDirector`: ordered objective coordinator with campaign-save persistence and objective gating.
- `AOmegaTrainingTargetActor`: damageable range target. It accepts damage only when the instigating pawn is the player character, then reports destruction to the mission director.
- `UOmegaSaveGame`: stores the completed objective sequence.

## Default objective order
1. `OZ_REACH_COMMAND_CAMP`
2. `OZ_COMPLETE_INFANTRY_RANGE` — destroy three training targets.
3. `OZ_REACH_VEHICLE_PAD`
4. `OZ_RESCUE_OUTPOST`
5. `OZ_REACH_EXTRACTION`

## Required level setup
Place one mission director and five objective actors in the Operation Zero level. Set their IDs exactly as listed above. Set `bCompleteOnPlayerOverlap=false` on the infantry-range objective; the mission director completes it after three training targets are destroyed. Place at least three `AOmegaTrainingTargetActor` instances inside the range and assign each a visible static mesh in Unreal. Bind the director's progress and mission-finished events to the mission HUD / completion flow.

## Training target behavior
The target uses its assigned static mesh as the hit surface. Player weapon point-damage traces can damage it. Each target is removed when its health reaches zero; the director counts destroyed targets only while the infantry-range objective is active. The default requirement is three and is editable on the director.

## Save behavior
The director stores accepted objective IDs and restores the longest completed prefix of the configured sequence. A completed training-range objective restores its target counter to the required value. If the save cannot be written, the in-memory run continues but persistence is not guaranteed.

## Limitations
This is source-level gameplay logic, not a completed playable mission. Actor placement, target mesh assignment, map save, Unreal compile, collision / damage runtime validation, and Android testing remain outstanding. No Unreal map or Android package is claimed to exist.
