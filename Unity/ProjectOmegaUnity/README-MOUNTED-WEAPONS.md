# PROJECT OMEGA — Mounted Vehicle Weapons

## Aircraft and helicopter missile bay
1. Add `AircraftWeaponBay` to the aircraft or helicopter root.
2. Create child transforms at each missile rail / launcher muzzle and assign them to `missileMuzzles`.
3. Assign a prefab containing `RocketProjectile` (Rigidbody + Collider required).
4. Set starting missile count and launch interval.
5. Connect a secondary-fire UI button to `AircraftWeaponBay.FireMissile`, or use `VehicleCombatInput.FireSecondary`.

The launcher cycles through valid muzzle transforms, decrements ammunition, assigns the aircraft root as projectile owner, and exposes ammo/launch/empty events. `Rearm()` is intended for a mission rearm station or checkpoint.

## Shared vehicle weapon touch controls
1. Add `VehicleCombatInput` to the vehicle.
2. Assign the primary `WeaponController`, and whichever secondary system is used: `TankTurretController` or `AircraftWeaponBay`.
3. Connect primary fire, secondary fire and reload buttons to the matching public methods.
4. For tank turret aiming, feed normalized drag-pad values to `SetTurretAim(Vector2)` and send zero / call `ClearTurretAim` when touch ends.

## Damage and collision setup
- Put valid damageable targets on layers included by the projectile's damage mask.
- Ensure targets implement `IDamageable` (for example, `VehicleHealth`).
- Exclude the launching vehicle from its own projectile collision through owner assignment and suitable collision layers.
- Tune projectile speed, direct damage, blast damage and radius per weapon prefab.

This is a code foundation and setup guide, not a complete weapon balance pass. Prefabs, effects, audio, animations, scene references and Android testing remain to be supplied and validated in Unity.
