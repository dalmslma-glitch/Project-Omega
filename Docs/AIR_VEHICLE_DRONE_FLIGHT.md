# PROJECT OMEGA - Air Vehicle and Drone Flight Pawn

AOmegaAirVehiclePawn is a shared arcade flight-control base for helicopter and drone Blueprints.

## Mobile input
- TouchThrottle(-1..1): vertical thrust when altitude hold is off; with hold enabled it gently biases altitude.
- TouchYaw(-1..1): heading rotation.
- TouchPitch(-1..1): forward/back input and nose pitch.
- TouchRoll(-1..1): banking control.
- TouchBrake(true/false): cuts manual throttle and reduces movement speed.
- Optional axis mappings: AirThrottle, AirYaw, AirPitch, AirRoll.

## Flight assistance
- SetAltitudeHoldEnabled(true) captures current altitude and applies a bounded arcade correction.
- SetReturnToHomeEnabled(true) steers horizontally toward the actor's BeginPlay location and enables altitude hold.
- Return-to-home exits inside ReturnHomeArrivalRadius. It is a straight-line gameplay convenience: no obstacle avoidance, GPS navigation, or safe-landing guarantee.
- GetBatteryPercent() exposes a 0-100 value for HUD display.

## Battery behavior
RemoteControlRange, CameraPitchLimit, and CameraDegreesPerInputSecond are tunable per Blueprint. Battery capacity and idle/flight drain are tunable per Blueprint. Low battery reduces maximum speed; an exhausted battery limits speed and cuts manual vertical thrust without destroying the actor. This is a gameplay meter, not a real battery model.

## Moving parts and camera
Assign rotor meshes to RotorComponents and tune RotorSpinAxis. Assign scene pivots to LandingGearPivots and DoorPivots. Gear and doors now interpolate smoothly using MovingPartInterpSpeed. The follow camera can be aimed as a basic remote gimbal using SetRemoteCameraInput(Yaw, Pitch). GetSignalPercent() reports range quality. When the drone exceeds RemoteControlRange from its launch point, signal loss is reported and the pawn automatically enables altitude hold and return-to-home. This is a simple gameplay distance check, not radio propagation or obstacle-aware navigation.

## Blueprint setup
Create helicopter and drone subclasses, assign licensed separate-part meshes, set collision extents and camera offsets, configure rotor axes and pivots, then connect touch controls. Tune battery and movement values independently.

## Limitations and verification
This remains an arcade prototype based on UFloatingPawnMovement, not validated aerodynamics. Altitude hold is a bounded proportional correction, and return-to-home travels in a straight horizontal line. No aircraft meshes or Blueprint subclasses have been imported or configured. No Unreal compile, editor test, or Android APK build has been run for this source-only change.
