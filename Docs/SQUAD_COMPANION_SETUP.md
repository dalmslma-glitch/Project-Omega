# Squad Companion Setup

## Add companions to a test level

1. Open the Unreal project and create a Blueprint child of `AOmegaSquadCharacter` (for example, `BP_OmegaSquadCharacter`).
2. Add a skeletal mesh and animation Blueprint to the character Blueprint. The native class intentionally does not invent or bundle character art.
3. Place one or more companion Blueprints in a test level.
4. Add a `NavMeshBoundsVolume` covering the walkable area and build navigation.
5. Ensure the player character is spawned by the active GameMode.
6. In a keyboard test build, press **1** for Follow, **2** for Hold Position, and **3** for Regroup. The player character dispatches the selected order to all placed `AOmegaSquadAIController` instances.

## Current limits

- This is a basic navigation/order foundation, not a finished squad combat system.
- Companions need authored meshes, animations, audio, and level placement.
- Commands are keyboard test bindings only; Android touch command UI is not implemented.
- No automatic squad spawning, formation slots, cover system, revive behavior, or companion combat is implemented.
- Requires a valid NavMesh and has not been compiled or tested in Unreal Editor or on Android.
