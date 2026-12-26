# PROJECT OMEGA — Vehicle Enter / Exit

This guide wires the driver-seat interaction foundation into a Unity scene.

## Vehicle setup
1. Add `VehicleController` to the vehicle root (with a Rigidbody).
2. Add `VehicleSeat` to the same root or a child object.
3. Create two empty child transforms:
   - `DriverSeatAnchor`: where the player is attached while driving.
   - `DriverExitAnchor`: a safe point beside the vehicle, outside its colliders.
4. Assign both anchors in VehicleSeat.
5. Assign the vehicle's VehicleController, VehicleMobileInput and VehicleCameraRig references.
6. Ensure the vehicle has at least one collider on a layer included by the player's VehicleSeatInteractor vehicleLayers mask.

## Player setup
1. Add `VehicleSeatInteractor` beside the player's CharacterController and PlayerMovement.
2. Assign the player camera and interaction origin.
3. Add a UI button labelled Enter / Exit.
4. In its Button OnClick list, drag the player object and select `VehicleSeatInteractor.EnterOrExit`.

## Mobile driving controls
- Enable the vehicle's VehicleMobileInput only while occupied; VehicleSeat does this automatically.
- Wire UI pointer-down and pointer-up events to AccelerateDown/AccelerateUp, ReverseDown/ReverseUp, LeftDown/LeftUp, RightDown/RightUp and BrakeDown/BrakeUp.
- A normal Button OnClick is not enough for continuous hold controls; use EventTrigger PointerDown/PointerUp or a dedicated pointer handler.
- Set VehicleCameraRig target to the vehicle camera follow target. The interactor switches its target on enter and exit.

## Safety and validation
- Put DriverExitAnchor outside the vehicle collider and away from walls or cliffs.
- Use the vehicle layer mask to avoid detecting unrelated colliders.
- Set obstructionLayers to walls/terrain if line-of-sight checking is enabled.
- Verify that the player's CharacterController and movement component are restored after exit.
- Verify that vehicle throttle/brake input is cleared on exit.
- This is source code and setup documentation only. It has not yet been compiled or tested in Unity or on an Android device.
