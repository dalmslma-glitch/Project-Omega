# PROJECT OMEGA - Moving Vehicle Parts Setup

The generic arcade vehicle Pawn now exposes optional component references so a Blueprint vehicle can animate its mechanical parts without hard-coding a particular model.

## Assign moving components in each vehicle Blueprint

- `WheelComponents`: wheel mesh components; spin is derived from signed forward velocity and `WheelRadiusCm`.
- `SteeringWheelPivots`: front wheel steering pivots; preserve their starting rotations and steer with the touch steering input.
- `TrackComponents`: optional track meshes. The current helper rotates these components using `TrackScrollRate`; this is only a placeholder motion treatment, not a proper continuous tread material animation or tracked-vehicle physics.
- `RotorComponents`: helicopter/drone rotor components; spin around `RotorSpinAxis` at `RotorDegreesPerSecond`.
- `TurretYawPivot`: scene pivot at the turret ring.
- `BarrelPitchPivot`: scene pivot at the gun elevation hinge.

Mobile UI may call `TouchTurretRotate(-1..1)` and `TouchBarrelElevate(-1..1)`. Set both values back to zero when the player releases the controls.

## Per-vehicle configuration

- Wheeled cars: assign four wheel meshes and front steering pivots; leave tracks/rotors/turret empty.
- Armored vehicles: assign wheel or track meshes plus turret and barrel pivots. A proper tracked vehicle needs a dedicated left/right tread animation solution and tracked movement model before production.
- Helicopters: assign main and tail rotor meshes with their correct local axes; a flight Pawn and flight physics/control model are still required.
- Drones: assign rotor components to a dedicated drone Pawn; this ground-vehicle Pawn is not a complete flight controller.

## Art and pivot requirements

Moving meshes must be separate components or children of correctly placed pivot SceneComponents. A merged single static mesh cannot independently steer wheels, spin rotors or traverse a turret. Model forward/up axes vary, so tune the spin axes and pivots per imported asset.

## Honest implementation status

The source now updates configurable wheel rotation, steering pivots, rotor spin, track placeholder rotation, turret yaw and barrel elevation. It does not include any actual vehicle mesh, rig, engine/gearbox, suspension, continuous tread UV animation, helicopter flight, drone flight, turret firing, vehicle damage, audio or Unreal/Android validation. Those require licensed assets and editor-side setup/testing.
