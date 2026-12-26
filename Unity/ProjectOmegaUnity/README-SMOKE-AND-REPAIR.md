# Smoke concealment and field vehicle repair

## Smoke grenade setup
1. Create a grenade prefab with Rigidbody, Collider and SmokeGrenadeProjectile. Assign a SmokeScreenVolume prefab to the projectile.
2. Create the smoke volume prefab with SmokeScreenVolume and its required SphereCollider. Add a looping ParticleSystem and assign it to smokeParticles for visible cloud rendering.
3. Add SmokeGrenadeThrower to the player. Assign the grenade prefab, throw origin and optional aim camera.
4. Add a UI button OnClick binding to MobileCombatInput.ThrowSmokeGrenadePressed.
5. Optional: place SmokeChargePickup objects with trigger colliders to restore charges.
6. SmokeScreenVolume.IsObscured is checked by EnemyAI, so active clouds interrupt AI line of sight. Smoke is concealment only and does not apply damage.

## Vehicle field repair
1. Add VehicleFieldRepair to the player and assign a vehicle layer mask that includes vehicle colliders.
2. Ensure every repairable vehicle has VehicleHealth on its root or a parent of the colliders.
3. Add a UI button OnClick binding to MobileCombatInput.RepairVehiclePressed. Bind Pointer Up to CancelVehicleRepair if you want the player to cancel manually; movement away from the start point also cancels the repair.
4. Set repair radius, repair amount, repair duration and kit counts in the Inspector.
5. Place VehicleRepairKitPickup trigger objects to replenish repair kits.
6. A disabled vehicle can be recovered by field repair once its health rises above zero.

## Mobile input references
Assign SmokeGrenadeThrower and VehicleFieldRepair on MobileCombatInput. The script exposes ThrowSmokeGrenadePressed, RepairVehiclePressed and CancelVehicleRepair for UI wiring.

## Validation checklist
- Verify grenade Rigidbody collision, fuse timing, and prefab references.
- Verify smoke particle size/duration and ensure the sphere volume is not on a layer that blocks ordinary physics queries.
- Verify AI sight is blocked when the segment crosses the smoke sphere and resumes after it expires.
- Verify repair only targets the nearest damaged vehicle in range, consumes one kit on completion, and cancels without consuming a kit if the player moves away.
- Verify repair can recover a disabled vehicle and pickups respect configured kit capacities.
- Compile in the selected Unity version and test on Android. These systems have been committed as source code but have not been compiled or device-tested here.
