# PROJECT OMEGA — Vehicle and Tank Setup

This guide wires the current arcade vehicle foundation into a Unity scene. It does not claim that vehicle models, wheel physics, tank tracks or finished vehicle scenes are already included.

## 1. Vehicle prefab
1. Create a vehicle root GameObject and add a Rigidbody.
2. Add one or more colliders that roughly match the chassis. Avoid using a very detailed mesh collider for a moving Rigidbody.
3. Add `VehicleController` and `ProjectOmega.VehicleHealth` to the root.
4. Put the visible vehicle mesh and wheel/track meshes beneath the root.
5. Optionally create a child named `CenterOfMass`, position it low inside the chassis, and assign it to VehicleController.
6. Set the Rigidbody mass and drag to suit the vehicle. A tank should be heavier than a light jeep; tune values in Play Mode after the scene exists.

## 2. Mobile button wiring
The controller exposes `SetThrottle(float)`, `SetSteering(float)`, `SetBrake(bool)`, and `ClearInput()`.
Create UI buttons for Accelerate, Reverse, Left, Right and Brake. Add an EventTrigger to each button:
- Pointer Down calls the relevant setter through a small UI bridge or invokes a method on a scene input manager.
- Pointer Up resets that control.
- Accelerate: throttle = 1; Reverse: throttle = -1; release either: throttle = 0.
- Left/Right: steering = -1/+1; release: steering = 0.
- Brake: brake = true; release: brake = false.

Do not wire ordinary Button OnClick alone for continuous movement; it fires once rather than holding the control. If using a joystick package, pass its normalized axes to `SetInput(throttle, steering, brake)`.

## 3. Damage and destruction
- Put `VehicleHealth` on the same root as the Rigidbody, or on a parent found by `GetComponentInParent`.
- Ensure the vehicle's collider layers are included in the projectile's `damageLayers`.
- RocketProjectile uses the `IDamageable` interface for direct and splash damage. The health component fires `onDamaged` and `onDisabled` UnityEvents.
- Connect `onDisabled` to a vehicle-specific disable script, effects, mission failure or an animation. The current health script does not automatically explode or destroy the vehicle.
- Use `RestoreToFull()` from a repair station or mission script to restore it.

## 4. Tank-specific next layer
The current VehicleController is an arcade chassis controller, not realistic tracked-vehicle simulation. A production tank still needs:
- left/right track animation driven by differential steering;
- turret yaw and barrel elevation pivots;
- a separate cannon firing/reload controller;
- suspension/ground contact tuning and a follow camera;
- visual damage states and audio.

Do not represent a tank as complete until these components are implemented, connected to a tank prefab and tested in Unity.

## Validation checklist
- [ ] Rigidbody and colliders are configured.
- [ ] Mobile pointer-down/up controls hold and release correctly.
- [ ] Vehicle steers at low and high speeds without excessive spin.
- [ ] Vehicle stays within the configured ground speed.
- [ ] Rocket direct and splash damage reduce vehicle health.
- [ ] Disabled event triggers once at zero health.
- [ ] Repair restores health as intended.
- [ ] Android build and real-device touch/physics test pass.

No Unity compile, scene test, APK build or phone test has been completed by this source update.
