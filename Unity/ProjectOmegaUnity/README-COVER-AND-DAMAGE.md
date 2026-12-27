# PROJECT OMEGA — Cover, Hit Zones and Supplies

## Cover setup
1. Place a `CoverPoint` object behind each suitable wall, sandbag, rock or vehicle.
2. Put its position where the soldier should take cover; optionally assign a child standPosition.
3. Add `SoldierCoverController` to AI soldiers and assign a NavMeshAgent when the level uses a baked NavMesh.
4. Set `coverObstacleLayers` to solid level geometry only. Do not include soldier, target or trigger-only layers.
5. Add `SoldierCoverController` beside `EnemyAI`. The enemy requests cover when it loses line of sight, then leaves cover if it regains sight.
6. Active `CoverPoint` components register themselves automatically. Disabled points are removed from the shared registry and cannot be claimed.
7. Keep `pathFailureTimeout` long enough for the NavMesh to calculate a route on large maps. Partial or unreachable routes release their reservation so the soldier can try another point.

## Navigation and fallback behaviour
- Production city and military maps should use a baked NavMesh. The controller accepts a cover route only when the agent reports a complete path and confirms arrival.
- When a cover point is disabled, or its NavMesh route becomes unavailable, the controller releases or invalidates that assignment instead of remaining stuck on a stale destination.
- If no usable NavMeshAgent is available, the controller uses direct, straight-line fallback movement. This is intended for simple open test areas only; it does not route around buildings or walls.

## Hit zones
1. Add separate colliders for head, torso, arms and legs under the soldier root.
2. Put `SoldierDamageZone` on each hitbox child and set its damageMultiplier.
3. Example tuning: head 2.0, torso 1.0, arms 0.75, legs 0.8. These are starting values, not final balance.
4. Ensure each zone resolves the parent `SoldierHealth` and weapon hit layers include the hitbox layers.

## Medical kit and ammunition
1. Add `SoldierFieldMedic` to the soldier and connect it to `MobileCombatInput.fieldMedic`.
2. Connect the medical button to `UseMedicalKit`, and ally treatment to `HealNearestAlly`.
3. Add `CombatSupplyPickup` to a pickup object with a trigger collider.
4. Choose MedicalKit or Ammunition and set supplyAmount. Ammo pickups add reserve ammunition to the first weapon found on the entering soldier.
5. Configure each `WeaponController` startingReserveAmmo and maxReserveAmmo.

## Important configuration
- Use distinct layers for soldier hitboxes, world cover, and trigger-only objects.
- Cover checks require solid colliders between threat and cover point.
- These components are code foundations and require prefab wiring and in-engine testing.
