# PROJECT OMEGA — Gameplay integration status

This manifest connects the existing Unreal C++ gameplay scaffolds to the source assets and the Operation Zero level-generation handoff. It intentionally distinguishes source code and source meshes from imported Unreal assets and tested runtime systems.

## Confirmed source foundations
- Player third-person movement and optional first-person camera are implemented in C++ source.
- Combat component has weapon slots, ammo, reload timers and visibility-trace damage. It does not yet attach the new OBJ visuals or implement a guided projectile system.
- Ground vehicle pawn supports entry/exit, seats and arcade movement; it is not a Chaos tire/track simulation.
- Air vehicle pawn is a floating-pawn prototype with remote control, battery, altitude hold and return-home logic; it is not yet a validated aircraft flight model.
- Enemy and squad AI controller source exists; actual level actors, navmesh and playtest are still required.

## Operation Zero
Run `Tools/Unreal/GenerateOperationZeroTrainingGreybox.py` in Unreal Editor 5.6 with the Python Editor Script Plugin enabled. The script creates a new fictional greybox level at `/Game/Worlds/OperationZero/L_OperationZero_Training`. It does not overwrite another level. It uses basic engine cubes and must be followed by NavMesh build, gameplay actor placement, art replacement, save verification and Android QA.

## Important limits
The source assets are blockouts. This manifest is not proof of a successful Unreal import, C++ compile, generated .umap, working vehicle/aircraft physics, or Android APK.
