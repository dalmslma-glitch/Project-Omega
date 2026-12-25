# OMEGA Arcade Vehicle Pawn Prototype

**Status:** First generic ground-vehicle Pawn source is added for control/possession prototyping. It is deliberately an arcade movement prototype, not a realistic wheeled/tracked physics simulation.

## Components
- Box collision root.
- Optional static mesh visual component.
- FloatingPawnMovement with editable acceleration/deceleration and speed.
- Spring-arm follow camera.
- Driver possession and safe two-side exit attempts.

## Per-vehicle layout presets

Set `VehicleLayout` to Utility 4x4, Cargo Truck, Armored Personnel Carrier, or Main Battle Tank in the vehicle Blueprint. Run **Apply Vehicle Layout Preset** in the Details panel to apply a starting collision size and approximate seat/entry/exit/door/ramp anchor positions. These are centimeter-space templates, not mesh-aware automatic fitting. After importing a specific vehicle, compare each anchor against its body/interior and manually fine-tune its transform. The tank template uses no generic opening angle for doors or rear ramp; add model-specific hatch components and logic separately.

## Mobile controls
Blueprint touch UI can call:
- `TouchDrive(-1..1)`
- `TouchSteer(-1..1)`
- `TouchBrake(true/false)`
- `TouchExitVehicle()`

The player character exposes `TouchEnterVehicle()`, which traces the view and attempts to enter a hit `AOmegaArcadeVehiclePawn`. Optional legacy input mappings are `VehicleThrottle`, `VehicleSteer`, `VehicleExit`, and `EnterVehicle`.

## Unreal Editor setup
1. Create a Blueprint subclass of `AOmegaArcadeVehiclePawn`.
2. Assign a licensed vehicle mesh to `VehicleVisual` and tune the collision box to match its body.
3. Configure its Pawn class in the vehicle catalog entry.
4. Ensure the vehicle collision blocks Visibility so the player's entry trace can find it.
5. Position driver/passenger seats, entry/exit markers, door pivots and ramp pivot for the actual mesh. Attach door and ramp mesh components as children of their pivots.
6. Add touch UI bindings and tune the camera and arcade values per vehicle.
7. Call `SetDoorsOpen(true/false)` and `SetRearRampOpen(true/false)` from Blueprint interaction events.

## Limitations
- No Chaos Vehicle plugin, wheel suspension, engine/gearbox simulation, true tracked movement, water movement, turret firing, damage, or vehicle audio. Door/ramp mesh assets and Blueprint child attachments are still required.
- One player driver plus configurable squad passenger seats are supported by the prototype; passenger seating animations and role-specific crew stations are not implemented.
- The visual mesh is optional and the source contains no third-party vehicle mesh.
- Compile with Unreal 5.6, test possession/exit collision cases, and profile on Android before treating this as playable.
