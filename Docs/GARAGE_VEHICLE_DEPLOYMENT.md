# Garage Vehicle Deployment

**Status:** A guarded Blueprint-callable deployment helper is added. It can spawn only a configured Pawn class for the saved, selected, unlocked catalog vehicle. No vehicle Pawn assets are included by this change.

## Blueprint flow
1. Build the garage list with `GetGarageEntries`.
2. Let the player select an unlocked vehicle using `SelectVehicle`.
3. At the garage exit or mission staging point, call `SpawnSelectedVehicle` with a world-context object, the same vehicle catalog, and a desired spawn transform.
4. Possess the returned Pawn only when the result is valid and the vehicle-specific possession/seat flow has been implemented.

## Safety and failure behavior
- Returns null for missing world context, missing catalog/save, no selected vehicle, unknown or locked selection, missing Pawn class, or failed spawn.
- Loads the configured soft Pawn class only when deployment is requested.
- Uses collision adjustment but refuses to spawn if a safe non-overlapping location cannot be found.
- Does not fake a vehicle by spawning a static mesh. A vehicle must have a real Pawn class.

## Still required
Author vehicle Pawn Blueprints with movement, physics, camera, audio, seats, squad boarding, exit behavior, damage, and Android controls. Import licensed vehicle meshes and validate performance. Unreal compile and physical device testing remain pending.
