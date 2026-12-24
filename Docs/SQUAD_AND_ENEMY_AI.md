# Enemy Health and Squad Orders — Initial Runtime Layer

## Enemy character
`AOmegaEnemyCharacter` receives Unreal damage events, tracks configurable health, disables movement/collision at zero health, and removes the actor after a short delay. It is a damage receiver, not a complete enemy combat AI.

## Squad controller
`AOmegaSquadAIController` supports three callable orders:
- Follow: maintain a configurable distance from the leader.
- Hold Position: stop movement.
- Regroup: move closer to the leader, then resume Follow.

The controller uses Unreal navigation MoveTo requests. A playable level must include a NavMeshBoundsVolume and a built navigation mesh. Companion pawns must be assigned this controller class and spawned/possessed by game logic or a Blueprint.

## Integration status
These are source-level building blocks. They are not yet wired into a squad spawn/command UI, do not provide combat tactics or cover behavior, and have not been compiled or tested in Unreal Engine 5.6 or on Android.
