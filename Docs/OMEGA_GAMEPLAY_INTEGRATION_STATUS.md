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

## New runtime source wiring
- Added `UOmegaWeaponVisualComponent` and attached it to `AProjectOmegaCharacter`. It listens to the combat component's weapon-change delegate and loads the matching assault/sidearm/marksman static mesh onto the configured hand socket.
- This is source-level wiring only. The two OBJ assets must first be imported to `/Game/Combat/Props`; the player skeletal mesh must expose the configured socket; Unreal compilation and in-editor switching tests remain outstanding.
- Added `Tools/Unreal/PopulateOperationZeroGameplayActors.py`. Run it after the level generator and combat-prop importer. It places a transport prototype, Shahin-themed UAV visual, four enemy prototypes and three squad prototypes. It does not supply final character meshes, animation blueprints or mission progression.
