# PROJECT OMEGA — Squad Tactical Orders

## Member setup
1. Add `TeamMember` to the player and every squad member. Use the same teamId for allies.
2. Add `SquadTacticalMember` to each controllable companion.
3. Assign a `NavMeshAgent` if the scene has a baked NavMesh. Without one, the member uses simple direct movement.
4. Assign a `WeaponController` to each armed companion and configure aim origin, muzzle, layers and damage.
5. Give enemies a different TeamMember teamId and a damageable health component.

## Squad controller
1. Add `SquadOrderController` to a squad manager object.
2. Assign squadLeader and squadMembers.
3. Connect mobile UI buttons:
   - Follow -> OrderFollow
   - Hold -> OrderHold
   - Regroup -> OrderRegroup
   - Defend -> OrderDefendCurrentPositions
   - Attack nearest -> OrderAttackNearestEnemy
4. For a selected mission target, call OrderAttackTarget(Transform).

## Behaviour
- Attack orders reject targets identified as friendly when both actors have TeamMember.
- Members approach engagement range, check line of sight, face the target and fire at a configured cadence.
- This is a first-pass tactical foundation, not full cover-seeking or coordinated path planning. Bake NavMesh surfaces and validate movement and weapon aim in a real scene.
