# PROJECT OMEGA — Realistic Vehicle and Flight Simulation Plan

Status: ENGINEERING_MIGRATION_REQUIRED_NOT_RUNTIME_VERIFIED
Target engine: Unreal Engine 5.6
Target platform: Android ARM64
Branch: world-region-expansion

## Current verified source baseline

- Ground vehicles are implemented as `AOmegaArcadeVehiclePawn : APawn` and use `UFloatingPawnMovement`, direct yaw rotation, and visual-only wheel/track rotation.
- Aircraft are implemented as `AOmegaAirVehiclePawn : APawn` and also use `UFloatingPawnMovement`; pitch, yaw, and roll directly rotate the actor.
- These implementations are control prototypes. They do not provide tire forces, suspension, drivetrain simulation, tracked-ground contact, aerodynamic lift/drag, rotor lift/torque, or a physical landing model.
- Existing boarding, possession, mobile input, passenger-seat, and squad-transport interfaces must be preserved or migrated behind compatible interfaces.
- No Unreal Editor build, plugin validation, physics test, Android package, or device runtime test has been performed as part of this document.

## Target architecture

### 1. Wheeled vehicles — Chaos Vehicles

Use Unreal Engine 5.6 Chaos Vehicles for 4x4 utility vehicles, MRAPs, cargo trucks, and wheeled APCs.

Required implementation work:
- Enable and validate the engine's ChaosVehicles plugin for the exact UE 5.6 installation.
- Introduce a wheeled-vehicle pawn based on the engine vehicle framework rather than deriving it from the current floating pawn.
- Define wheel classes and per-vehicle wheel setups, wheel radius/width/mass, steering limits, brake torque, handbrake, suspension travel, spring rate, damping, friction, and tire configuration.
- Configure engine torque curve, gears, clutch, differential, transmission ratios, reverse gear, engine braking, and speed limits per vehicle.
- Use physical wheel collision and suspension traces; visual wheels must follow the simulated wheel transforms.
- Tune center of mass, chassis mass/inertia, angular damping, and rollover response per vehicle.
- Preserve mobile throttle, steering, brake, handbrake, camera, enter/exit, and passenger APIs through a shared driving interface.
- Provide low-cost Android physics settings and deterministic fallback handling for missing wheel assets; do not silently fall back to Arcade movement while reporting simulation mode.

Acceptance gates:
1. Vehicle moves only through the physics vehicle component.
2. Wheels maintain ground contact over ramps and uneven terrain.
3. Braking, reverse, steering, suspension compression, traction loss, and rollover behavior are observable in Unreal tests.
4. Mobile touch input drives the same physics inputs as keyboard/gamepad.
5. At least one 4x4, one MRAP, one truck, and one wheeled APC pass the same test map.

### 2. Tracked vehicles — dedicated tracked physics

Main battle tanks must not be represented as four-wheel Chaos cars.

Required implementation work:
- Create a tracked vehicle movement component with left/right track drive torque, differential steering, track-ground contact sampling, suspension bogies/road wheels, track friction, and braking.
- Keep turret traverse and gun elevation as separate mechanical pivots with independent limits and input.
- Simulate hull mass, inertia, slope stability, obstacle response, and track slip.
- Keep track animation synchronized to physical track speed; animation must not be the source of propulsion.

Acceptance gates:
- Differential steering works at low speed and while pivot-turning.
- Both tracks respond independently to throttle/brake.
- Hull responds to slopes and obstacles through physics, not direct actor teleport/rotation.
- Turret and barrel movement do not rotate the hull.

### 3. Aircraft — aerodynamic rigid-body flight

Do not reuse the wheeled Chaos vehicle model for aircraft. Replace the floating movement model with a rigid-body flight model on a physics-simulating body.

Fixed-wing jets:
- Lift from angle of attack and airspeed, drag (parasite and induced), thrust, gravity, control-surface moments, stall, loss of lift, and ground contact.
- Separate throttle, pitch/elevator, roll/ailerons, yaw/rudder, flaps, airbrake, landing gear, and engine state.
- Airspeed and altitude instrumentation must be derived from physical velocity and position.

Helicopters:
- Main rotor thrust and torque, collective pitch, cyclic pitch/roll, tail-rotor anti-torque, rotor inertia/spool-up, translational lift, ground effect, and autorotation/engine-out behavior.
- Landing gear/skids and ground contact must be physical.

UAVs:
- Multirotor thrust per motor, body torque, attitude stabilization, battery and signal logic, and safe return/landing behavior.
- Fixed-wing UAVs must use the fixed-wing model, not multirotor assumptions.

Acceptance gates:
1. Aircraft movement is driven by forces/torques on a physics body, not direct actor rotation or `UFloatingPawnMovement`.
2. Fixed-wing aircraft can stall and recover; lift changes with airspeed and angle of attack.
3. Helicopters can hover, translate, yaw, climb, descend, and respond to loss of power.
4. UAV return-to-home uses a physical flight controller and landing state, not a horizontal movement shortcut.
5. Landing gear, ground contact, takeoff, landing, and collision are tested in Unreal.

## Mobile and Android performance

- Use fixed/controlled physics sub-stepping where supported and validated for the target UE version.
- Profile CPU cost with the intended number of active physics vehicles; use distance-based simulation tiers for distant AI vehicles.
- Keep full physics for the player's vehicle and nearby active actors; reduce update frequency or use simplified representations for distant traffic.
- Never reduce visual quality profiles as a substitute for physics optimization.
- Expose assist settings (steering assist, stability assist, flight stability) separately from the underlying simulation. Assists may help touch controls but must not replace physical simulation.

## Migration sequence

1. Confirm the UE 5.6 Chaos Vehicles plugin/module exists in the actual build environment and compile a minimal test target.
2. Define shared vehicle-control/boarding interfaces so the mobile HUD and squad transport do not depend on the old pawn class.
3. Migrate one 4x4 prototype to Chaos Vehicles and validate the complete drive/enter/exit loop.
4. Migrate MRAP, truck, and wheeled APC using per-vehicle physical tuning.
5. Implement a separate tracked tank movement component.
6. Implement fixed-wing flight, then helicopter rotorcraft, then multirotor UAV physics.
7. Reconnect squad transport, audio, cameras, animation, damage, and Operation Zero mission interactions.
8. Run physics, collision, mobile input, performance, and Android device acceptance tests.

## Non-negotiable reporting rule

Until the corresponding Unreal Editor build and runtime acceptance tests pass, describe each system as source-implemented or prototype only. A plugin reference, manifest, static validator, or source file is not proof of a working physics simulation or Android gameplay.
