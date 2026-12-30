# Chaos 4x4 first vehicle integration

## Implemented in C++ source
- `AOmegaChaos4x4VehiclePawn` derives from Unreal's `AWheeledVehiclePawn`, not the legacy Arcade pawn.
- Uses `UChaosWheeledVehicleMovementComponent` with four configured wheel setups.
- Adds an initial heavy 4x4 drivetrain baseline: engine torque/RPM, six forward ratios, reverse ratio, final drive, transmission efficiency, AWD differential split, Ackermann steering, center-of-mass offset and chassis dimensions. These are starting values, not vehicle-dyno tuning; they must be calibrated against the final mesh and test course.
- Front wheel class: steering, AWD drive, ABS and service brakes.
- Rear wheel class: AWD drive, service brakes and handbrake.
- Exposes mobile throttle/reverse, steering, brake and handbrake methods.
- Adds driver possession/exit and a reusable passenger-seat component.
- Player interaction and mobile HUD can enter, exit and control this Chaos pawn.
- The legacy `AOmegaArcadeVehiclePawn` remains available until the new vehicle passes Editor and runtime QA.

## Required Unreal assets (not yet present/verified)
The current imported vehicle library contains GLB vehicle models; a static GLB/OBJ mesh alone is not a Chaos vehicle rig. The 4x4 Blueprint must be assigned:
1. A **Skeletal Mesh** with four correctly oriented wheel bones named `wheel_fl`, `wheel_fr`, `wheel_rl`, `wheel_rr` (or update the exposed bone-name properties).
2. A Physics Asset with a stable chassis body and suitable collision.
3. A Wheel Animation Blueprint based on the Chaos vehicle animation workflow, using the Wheel Controller node.
4. The Skeletal Mesh and Animation Blueprint references on the Chaos 4x4 pawn.
5. Engine torque curve, transmission, differential, suspension and tire friction tuned against the real vehicle mass and wheel dimensions.
6. A test map with flat ground, slopes, bumps, braking distance markers and rollover recovery checks.

## Acceptance gates
- Unreal 5.6 Editor recognizes `ChaosVehiclesPlugin` and compiles the module.
- All four wheel bones resolve and wheel contact/suspension are visible.
- AWD drive, steering, service brake, handbrake, reverse and automatic gears work.
- Vehicle remains stable over uneven ground, slopes and curb-height obstacles.
- Driver enter/exit, passenger seats, HUD touch controls and camera work without breaking possession.
- Android build and on-device frame-time/thermal testing pass.

**Status:** C++ source integration only. No Skeletal Mesh rig, Physics Asset, Animation Blueprint, Unreal compilation, map test, or Android runtime result is claimed.

## References
- Epic's Unreal Engine vehicle setup guide: enable Chaos Vehicles, create wheel classes, configure a skeletal mesh/Physics Asset, wheel animation, vehicle Blueprint and input mappings.
- Unreal Engine 5.6 Python API identifies `ChaosWheelSetup` and `ChaosWheeledVehicleMovementComponent` in plugin `ChaosVehiclesPlugin`, module `ChaosVehicles`.
