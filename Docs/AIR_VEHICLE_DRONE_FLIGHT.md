# PROJECT OMEGA - Air Vehicle and Drone Flight Pawn

AOmegaAirVehiclePawn is a shared arcade flight-control base for helicopter and drone Blueprints.

## Mobile input
- TouchThrottle(-1..1): forward/reverse thrust input.
- TouchYaw(-1..1): heading rotation.
- TouchPitch(-1..1): nose up/down control.
- TouchRoll(-1..1): banking control.
- TouchBrake(true/false): reduces movement speed and cuts throttle input.

Optional legacy axis mappings: AirThrottle, AirYaw, AirPitch, AirRoll.

## Moving parts
Assign separate rotor mesh components to RotorComponents and tune RotorSpinAxis for the imported model. Assign scene pivots to LandingGearPivots and DoorPivots; call SetLandingGearDeployed and SetDoorOpen to switch their configured poses.

## Blueprint setup
Create helicopter and drone subclasses, assign licensed separate-part meshes, set collision extents, configure rotor axes and pivots, then connect on-screen touch controls. Use a smaller collision body and closer camera for a drone; use larger tuning values for a helicopter.

## Limitations and QA
This is an arcade prototype, not a validated aerodynamic or rotorcraft simulation. It uses generic floating-pawn movement and simple pitch/roll/yaw control. It does not implement realistic lift/hover stabilization, altitude hold, wind, rotor torque, flight damage, drone battery/remote camera/return-to-home, weapon systems, animated door interpolation, or actual aircraft meshes. No Unreal compile, editor test, or Android APK build was run for this source-only change.
