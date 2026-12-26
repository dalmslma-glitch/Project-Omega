# PROJECT OMEGA — Vehicle and Tank Setup

This guide wires the current arcade vehicle foundation into a Unity scene. It does not claim that vehicle models, wheel physics, tank tracks or finished vehicle scenes are already included.

## 1. Vehicle prefab
1. Create a vehicle root GameObject and add a Rigidbody.
2. Add one or more colliders that roughly match the chassis. Avoid using a very detailed mesh collider for a moving Rigidbody.
3. Add `VehicleController`, `VehicleMobileInput` and `ProjectOmega.VehicleHealth` to the root (or assign the vehicle reference manually on the input bridge).
4. Put the visible vehicle mesh and wheel/track meshes beneath the root.
5. Optionally create a child named `CenterOfMass`, position it low inside the chassis, and assign it to VehicleController.
6. Set Rigidbody mass and drag to suit the vehicle. A tank should be heavier than a light jeep; tune values in Play Mode after the scene exists.

## 2. Mobile hold controls
`VehicleMobileInput` is the hold-button bridge. Add an EventTrigger to each UI button and assign Pointer Down and Pointer Up:
- Accelerate: `AccelerateDown()` / `AccelerateUp()`
- Reverse: `ReverseDown()` / `ReverseUp()`
- Left: `LeftDown()` / `LeftUp()`
- Right: `RightDown()` / `RightUp()`
- Brake: `BrakeDown()` / `BrakeUp()`

Assign the same VehicleMobileInput component as the event target. Pointer Up must be configured so a released finger resets the control. Do not use ordinary Button OnClick alone for continuous movement; it fires once rather than holding. A joystick can instead feed normalized axes to `VehicleController.SetInput(throttle, steering, brake)`.

## 3. Damage and destruction
- Put `VehicleHealth` on the same root as the Rigidbody, or on a parent found by `GetComponentInParent`.
- Ensure the vehicle's collider layers are included in the projectile's `damageLayers`.
- RocketProjectile uses `IDamageable` for direct and splash damage. VehicleHealth fires `onDamaged` and `onDisabled` UnityEvents.
- Connect `onDisabled` to a vehicle-specific disable script, effects, mission failure or animation. The health script does not automatically explode or destroy the vehicle.
- Use `RestoreToFull()` from a repair station or mission script to restore it.

## 4. Tank turret and cannon
1. Create a yaw pivot at the turret ring and a separate pitch pivot for the barrel.
2. Add `TankTurretController` to the tank root.
3. Assign `turretYawPivot`, `barrelPitchPivot`, a muzzle Transform and a projectile prefab containing `RocketProjectile`.
4. Feed normalized touch-look input using `SetAimInput(Vector2)`; call `ClearAimInput()` when the touch ends.
5. Connect the fire UI button's OnClick to `Fire()`. It returns false if the weapon is not ready or references are missing. Reload timing is controlled by `reloadSeconds`.

The projectile is created facing the muzzle and its owner is set to the tank root so it does not damage its own hierarchy. Configure damage layers and collision layers carefully.

## 5. Tank-specific production layer
The current VehicleController is an arcade chassis controller, not realistic tracked-vehicle simulation. A production tank still needs:
- left/right track animation driven by differential steering;
- suspension/ground contact tuning and a follow camera;
- visual damage states, explosion effects and audio;
- tested tank-specific speed, mass, braking and turret balance.

Do not represent a tank as complete until these components are implemented, connected to a tank prefab and tested in Unity.

## Validation checklist
- [ ] Rigidbody and colliders are configured.
- [ ] Mobile pointer-down/up controls hold and release correctly.
- [ ] Vehicle steers at low and high speeds without excessive spin.
- [ ] Vehicle stays within the configured ground speed.
- [ ] Turret yaw and barrel elevation respond to touch input.
- [ ] Cannon fires only when ready and does not hit its own tank.
- [ ] Rocket direct and splash damage reduce vehicle health.
- [ ] Disabled event triggers once at zero health.
- [ ] Repair restores health as intended.
- [ ] Android build and real-device touch/physics test pass.

No Unity compile, scene test, APK build or phone test has been completed by these source updates.
