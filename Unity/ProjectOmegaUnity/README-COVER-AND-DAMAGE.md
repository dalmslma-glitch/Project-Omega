# PROJECT OMEGA — Cover, Hit Zones and Supplies

## Cover setup
1. Place a `CoverPoint` object behind each suitable wall, sandbag, rock or vehicle.
2. Put its position where the soldier should crouch or take cover; optionally assign a child standPosition.
3. Add `SoldierCoverController` to AI soldiers and assign a NavMeshAgent when the level uses a baked NavMesh.
4. Set `coverObstacleLayers` to solid level geometry only. Do not include the soldier or target layers.
5. Add `SoldierCoverController` beside `EnemyAI`. The enemy will request cover when it loses line of sight, then leave cover if it regains sight.

## Hit zones
1. Add separate colliders for head, torso, arms and legs under the soldier root.
2. Put `SoldierDamageZone` on each hitbox child and set its damageMultiplier.
3. Example tuning: head 2.0, torso 1.0, arms 0.75, legs 0.8. These are starting values, not final balance.
4. Make sure each zone resolves the parent `SoldierHealth` and that the weapon hit layers include the hitbox layers.

## Medical kit and ammunition
1. Add `SoldierFieldMedic` to the soldier and connect it to `MobileCombatInput.fieldMedic`.
2. Connect the medical button to `UseMedicalKit`, and an ally treatment button to `HealNearestAlly`.
3. Add `CombatSupplyPickup` to a pickup object with a trigger collider.
4. Choose MedicalKit or Ammunition and set supplyAmount. Ammo pickups add reserve ammunition to the first weapon found on the entering soldier.
5. Configure each `WeaponController` startingReserveAmmo and maxReserveAmmo.

## Important configuration
- Use distinct layers for soldier hitboxes, world cover, and trigger-only objects.
- Cover checks are ray-based and require actual solid colliders between threat and cover point.
- NavMesh movement must be tested on a baked NavMesh. Without an agent, cover movement uses a simple direct fallback.
- These components are code foundations and still require prefab wiring and in-engine testing.
