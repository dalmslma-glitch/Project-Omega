# Enemy AI Setup

This source implementation is not a finished combatant or a verified gameplay feature. It provides a perception-driven movement state machine.

## Required Unreal Editor setup

1. Create a Blueprint subclass of `AOmegaEnemyAIController`, for example `BP_OmegaEnemyAIController`.
2. In the Blueprint defaults, assign an ordered array of Patrol Points. Each point is an Actor placed in the level.
3. Create or open an enemy Character Blueprint based on `AOmegaEnemyCharacter`. Its native constructor assigns `AOmegaEnemyAIController` as its AI controller class.
4. Place the enemy and patrol-point actors in a test level.
5. Add a `NavMeshBoundsVolume` covering the walkable test area and build navigation.
6. Confirm the player pawn is possessed by the player controller and that the enemy has line of sight to it.
7. In PIE, verify Patrol -> Engage when the player is seen -> Investigate at the last seen location after line of sight is lost -> Patrol again.

## Current behavior and limitations

- Sight perception uses a configurable sight radius, lose-sight radius, and peripheral vision angle.
- The controller pursues the player pawn and investigates its last known location.
- Patrol points are optional; without them the enemy remains stationary until it detects the player.
- At close range, the controller applies configurable gameplay damage to the player on an attack cooldown. This is a simple placeholder combat loop, not a weapon simulation.\n- It does not yet implement cover selection, squad coordination, hearing, damage reactions, difficulty scaling, or animation behavior.
- A valid navigation mesh and configured patrol actors are required for movement.
- C++ has not yet been compiled against Unreal Engine 5.6, and this behavior has not been tested in PIE or on Android.
