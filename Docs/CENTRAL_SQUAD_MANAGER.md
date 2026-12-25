# Central squad manager

## Overview

`AOmegaSquadManager` centralizes registration and squad-wide commands for the leader's AI-controlled soldiers. Place one manager actor in the level and configure its leader, initial formation, and initial order.

## Placed soldiers

When `Discover Placed Soldiers On Begin Play` is enabled, the manager waits briefly for placed characters to complete `AutoPossessAI`, then discovers `AOmegaSquadCharacter` actors and registers those already possessed by `AOmegaSquadAIController`.

Discovered soldiers are sorted by actor name before slot assignment. This makes slot allocation deterministic for a stable level naming scheme. The manager assigns contiguous zero-based slots and writes each slot to both the character and its AI controller.

## Runtime-spawned soldiers

After spawning a soldier and confirming its AI controller has possessed it, call `RegisterSoldier(Soldier)`. Registration assigns the next free sequential slot and applies the manager's current leader, formation, and order. If spawning happens before AI possession, call registration after possession completes.

Call `UnregisterSoldier(Soldier)` before removing a member from the squad. The manager releases cover, stops movement, removes the controller, and compacts the remaining slot indices.

## Squad-wide commands

- `SetFormationForSquad(EOmegaSquadFormation)`: broadcasts Wedge, Column, Line, Echelon Left, or Echelon Right to all registered soldiers.
- `SetOrderForSquad(EOmegaSquadOrder)`: broadcasts Follow, Regroup, or Hold Position.
- `RefreshSquad()`: rediscovers placed squad characters and rebuilds registration.
- `GetRegisteredSoldierCount()`: returns the number of valid registered controllers.

The manager resolves the leader from its configured `SquadLeader`; if unset, it uses the first player controller's pawn at startup.

## Level setup

1. Place the player/commander pawn and the squad characters in the level.
2. Ensure each soldier uses `AOmegaSquadAIController` and has AI possession enabled.
3. Place one `AOmegaSquadManager` actor.
4. Assign the commander pawn to `Squad Leader`, or leave it unset to use the first player pawn.
5. Choose `Initial Formation` and `Initial Order`.
6. Ensure a NavMesh covers the playable formation area.
7. Test changing formations while moving and issuing Hold/Regroup/Follow.

## Scope and remaining validation

This is a manager actor and Blueprint-callable API, not a finished command HUD. It does not spawn soldiers, create maps or NavMesh, resolve tactical collision between close formation slots, or automatically detect later spawns; runtime spawns must call `RegisterSoldier`. Slot ordering is based on actor names for placed soldiers. Unreal 5.6 compilation, in-editor tests, animation review, and Android APK/device QA are still required.
