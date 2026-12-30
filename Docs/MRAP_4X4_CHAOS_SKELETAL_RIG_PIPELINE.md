# MRAP 4x4 Chaos skeletal asset preparation

## Source discovered
The existing source model is `Godot/ProjectOmegaGodot/Assets/mrap-4x4.glb`. The vehicle manifest identifies separate `Wheel_FL`, `Wheel_FR`, `Wheel_BL`, and `Wheel_BR` parts, alongside Hull/Turret/Gun.

## Pipeline added
1. `Tools/Blender/PrepareOmegaMrapChaosRig.py` imports the GLB, checks for four separate wheel mesh objects, assigns rigid vertex weights, creates a chassis root and four wheel bones, then exports `AssetsSource/Vehicles/omega_mrap_4x4/OmegaMRAP4x4_Chaos_Skeletal.fbx`.
2. `Tools/Unreal/ImportOmegaChaos4x4Skeletal.py` imports that FBX as a Skeletal Mesh and requests Physics Asset creation without overwriting an existing asset.
3. `Tools/World/ValidateOmegaMrapChaosRigPipeline.py` verifies that the source and conversion scripts exist.

## Important stop condition
The Blender converter intentionally stops if any of the four wheel mesh nodes are not separate. It will not pretend that a merged body mesh has been split correctly. If it stops, inspect the imported node list and split wheel geometry manually before continuing.

## Still required in Unreal Editor
- Verify FBX scale, forward axis, wheel bone pivots and wheel axle orientation.
- Inspect and simplify the generated Physics Asset; configure chassis collision and center of mass.
- Assign the skeletal mesh and Physics Asset to the Chaos vehicle Blueprint.
- Create a Wheel Controller Animation Blueprint that reads Chaos wheel state and drives the four wheel bones.
- Run suspension travel, steering, AWD, braking, handbrake, reverse, slope and rollover tests.
- Only after Editor QA should the pawn's soft mesh reference be assigned and Android tested.

**Status:** pipeline source added; Blender export, Unreal import, Physics Asset inspection, Animation Blueprint, compilation and runtime tests have not been executed.
