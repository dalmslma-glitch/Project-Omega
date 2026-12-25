# Human Squad Formation Setup

## Human character foundation

AOmegaSquadCharacter derives from Unreal ACharacter and is intended for human skeletal characters. Each placed character exposes SquadCallsign, SquadRole, and an individual FormationSlotIndex. Assign a licensed humanoid skeletal mesh, compatible skeleton, Animation Blueprint, uniform, helmet, vest, and equipment on a Blueprint child. Native code does not fabricate or bundle art assets.

## Follow formation

The squad AI reads each character slot when possessed and follows a two-column wedge behind the current player pawn. Slots are instance-specific, so soldiers no longer all path toward the same actor point. Set unique slot indexes (0, 1, 2, 3...) on each placed squad member. A NavMeshBoundsVolume must cover the walkable area. Follow, Hold Position, and Regroup remain available through AOmegaSquadAIController::SetSquadOrder.

## Still required before production-ready

- Import and validate high-quality human meshes, facial rigs, uniforms, and equipment.
- Build locomotion, weapon-ready, crouch, cover, and squad interaction animations.
- Add touch command UI, spawning/respawn, cover behavior, companion combat, revive logic, and formation obstacle recovery.
- Test navigation and animation in Unreal Editor, then profile and test on Android.

This source change improves runtime formation behavior; it does not include finished 3D art or claim an Unreal/Android build passed.
