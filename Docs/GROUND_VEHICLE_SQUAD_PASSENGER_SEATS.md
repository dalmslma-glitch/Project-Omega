# Ground vehicle squad passenger seats

Every `AOmegaArcadeVehiclePawn` now creates four passenger seat anchors plus a driver anchor, two entry points, three exit points, two door pivots, and a rear-ramp pivot in C++.
Because they are default subobjects, all vehicle Blueprints derived from this class inherit
them automatically; no manual component creation or array assignment is required.

## Default seat anchors

- `PassengerSeat_RearLeft`
- `PassengerSeat_RearRight`
- `PassengerSeat_CargoLeft`
- `PassengerSeat_CargoRight`

They are attached to the vehicle collision root with generic starter positions. Open each
vehicle Blueprint, select the seat component in the Components tree, and adjust its
relative transform to match the actual cabin, troop compartment, or cargo bed. The
anchors are transform points, not visible seat meshes; the vehicle model must provide
the visible seating geometry.

## Access and crew components

- `DriverSeatPoint`: attachment location for the hidden player driver.
- `EntryPoint_Left` / `EntryPoint_Right`: approach markers for future enter animations and prompts.
- `ExitPoint_Left` / `ExitPoint_Right` / `ExitPoint_Rear`: candidate driver exit locations.
- `DoorPivot_Left` / `DoorPivot_Right`: pivots for door meshes attached in the vehicle Blueprint.
- `RearRampPivot`: pivot for a rear cargo ramp mesh.
- `SetDoorsOpen(bool)` and `SetRearRampOpen(bool)`: animate configured pivots toward open/closed rotations.

These are anchor/pivot components, not visible doors, steps, or ramp meshes. Attach the vehicle-specific mesh parts as children of the matching pivots and adjust transforms in each Blueprint.

## Runtime API

- `BoardPassenger(Character)` attaches a squad character to the first free configured
  seat, stops AI movement, disables character collision, and disables walking movement.
- `DisembarkAllPassengers()` detaches passengers and tries three nearby exit positions.
  If all placement attempts fail, that passenger remains attached and can be retried.
- `GetPassengerCount()` reports currently valid passengers.
- `AOmegaSquadManager::BoardSquadIntoGroundVehicle(Vehicle)` boards registered squad
  soldiers until the configured seats are full.
- `AOmegaSquadManager::DisembarkSquadFromGroundVehicle(Vehicle)` asks the vehicle to
  disembark its passengers.

## Current limitations

The four default anchors are generic and need per-Blueprint positioning to fit each
vehicle model accurately. Exit positions are approximate and are not checked with a
ground/navmesh trace; validate them on each map. Passenger animations, seat belts,
doors, turret crew roles, and automatic player/driver interaction are not implemented
by this change. The existing player driver enter/exit flow remains separate.
