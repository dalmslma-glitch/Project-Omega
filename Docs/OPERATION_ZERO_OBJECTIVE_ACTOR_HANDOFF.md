# Operation Zero — Objective Actor Handoff

## Added source
- `AOmegaMissionObjectiveActor` is a reusable Unreal actor with a box overlap trigger.
- Each instance has an editable stable `ObjectiveId`, display name, and description.
- A player-character overlap completes the objective when `bCompleteOnPlayerOverlap` is enabled.
- Blueprints or a future mission director can call `CompleteObjective` and bind to `OnObjectiveCompleted`.
- Completion is one-shot for the lifetime of the actor; the trigger is disabled after completion.

## Suggested Operation Zero placement sequence
1. `OZ_REACH_COMMAND_CAMP`
2. `OZ_COMPLETE_INFANTRY_RANGE`
3. `OZ_REACH_VEHICLE_PAD`
4. `OZ_RESCUE_OUTPOST`
5. `OZ_REACH_EXTRACTION`

## Current limitations
This is a source-level objective trigger, not a complete mission director. It does not yet enforce prerequisites, persist objective state, award campaign rewards, or synchronize a HUD. Place instances and bind their completion delegates in a Blueprint/mission controller after compiling the module. No Unreal compile, level placement, or runtime test has been performed.
