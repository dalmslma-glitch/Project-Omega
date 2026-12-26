# Aircraft and helicopter controls

These scripts provide arcade flight foundations. They are not a certified flight model and need per-asset tuning.

## Helicopter setup
- Add a Rigidbody to the helicopter root; keep gravity enabled.
- Add `HelicopterFlightController` to the same root.
- Assign `RotorVisualAnimator` to a suitable visual child and configure main/tail rotor transforms.
- Add `FlightMobileInput` to a UI controller object, select Helicopter, and assign the controller.
- Connect ascend/descend buttons to `HoldAscend` / `HoldDescend`, and both button release events to `ReleaseVerticalOrThrottle`.
- Feed pitch/roll/yaw joystick axes to `SetAxes`; call `ClearAll` when leaving the aircraft.

## Fixed-wing setup
- Add a Rigidbody and `AircraftFlightController` to the aircraft root.
- Select FixedWing in `FlightMobileInput` and assign the controller.
- Connect throttle slider to `SetCollectiveOrThrottle`; connect flight joystick to `SetAxes`.
- Tune thrust, lift and torque for the aircraft model's mass, scale and forward axis.

## Camera and validation
- The existing `VehicleCameraRig` can follow an aircraft by assigning its root as target.
- Configure colliders and Rigidbody mass/drag before play testing.
- Validate takeoff, landing, pitch response, turning, speed limits and mobile touch release in Unity Play Mode and on a real Android device.
- These scripts are committed as foundations only; no Unity compilation, flight simulation test or Android APK build is claimed.
