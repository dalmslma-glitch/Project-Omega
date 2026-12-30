# Operation Zero — Objective Actor and Mission Director

## Added source
- `AOmegaMissionObjectiveActor`: reusable box-trigger objective with a stable editable ID and completion event.
- `AOmegaOperationZeroMissionDirector`: ordered objective coordinator with campaign-save persistence and objective gating.
- `AOmegaTrainingTargetActor`: damageable range target. It accepts point damage only when the instigating pawn is the player character, then reports destruction to the mission director.
- `UOmegaSaveGame`: stores the completed objective sequence.

## Generated level setup
The project descriptor enables `PythonScriptPlugin` and `EditorScriptingUtilities`. Run `Tools/Unreal/GenerateOperationZeroTrainingGreybox.py` inside Unreal Editor 5.6 after compiling the Editor target. The generator now creates:
- One `AOmegaOperationZeroMissionDirector`, configured for three range targets.
- Five objective actors with the exact ordered IDs below.
- Three `AOmegaTrainingTargetActor` instances in the infantry range, each assigned the Engine BasicShapes Cylinder mesh with blocking collision.
- Ground-level objective triggers and a reduced-height range backstop so the player can approach and hit the targets.
- The existing greybox floor, ridges shifted clear of the rescue and extraction pads, routes, ground-level POI markers, PlayerStart, NavMesh bounds, and basic lights.

The script stops with an explicit error if the C++ mission classes or Engine Cylinder mesh are unavailable. It saves the level only when Unreal confirms the save. Re-running it creates a fresh level and replaces the prior generated level content.

## Default objective order
1. `OZ_REACH_COMMAND_CAMP`
2. `OZ_COMPLETE_INFANTRY_RANGE` — destroy three training targets.
3. `OZ_REACH_VEHICLE_PAD`
4. `OZ_RESCUE_OUTPOST`
5. `OZ_REACH_EXTRACTION`

The infantry-range objective is configured with `bCompleteOnPlayerOverlap=false`; walking into the range cannot skip the shooting task.

## Training target behavior
Each target has 60 health by default. The existing player weapon trace uses the Visibility channel and applies point damage, while the target's mesh blocks that channel. The default rifle therefore requires multiple hits per target; a higher-damage weapon can destroy it faster. Each target is removed when health reaches zero. The mission director counts destroyed targets only while the infantry-range objective is active. The target actor also rejects player damage before that objective unlocks, preventing the player from clearing the range early.

## Save behavior
The director stores accepted objective IDs and restores the longest completed prefix of the configured sequence. A completed training-range objective restores its target counter to the required value. If the save cannot be written, the in-memory run continues but persistence is not guaranteed.

## Required Unreal verification
1. Regenerate project files if required after enabling the editor plugins, then compile the ProjectOmega Editor target in Unreal Engine 5.6.
2. Run the generator in the editor and confirm the saved level appears at `/Game/Worlds/OperationZero/L_OperationZero_Training`.
3. Build navigation and inspect PlayerStart, all objective triggers, target mesh collision, and target heights.
4. Play in Editor: complete the camp trigger, shoot all three range targets, confirm the HUD changes from `RANGE TARGETS 0/3` to `3/3`, and verify the next objective unlocks.
5. Save, restart, and verify the objective prefix restores.
6. Only after desktop/editor checks, package and test the Android build.

## Limitations
This is still source and editor-generator work, not a completed playable mission. The generator has not been executed in Unreal in this environment; no `.umap` has been produced or verified, and no C++ compile, damage runtime test, or Android package is claimed.
