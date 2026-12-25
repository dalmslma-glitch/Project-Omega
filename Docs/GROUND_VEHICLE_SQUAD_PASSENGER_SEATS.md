# Ground vehicle squad passenger seats

Ground vehicles expose configurable passenger attachment points through
`AOmegaArcadeVehiclePawn::PassengerSeatPoints`.

## Unreal Editor setup

1. Create or open a Blueprint derived from `AOmegaArcadeVehiclePawn`.
2. Add one `Scene Component` per passenger seat (for example, rear-left and rear-right).
3. Position and rotate each seat component where the passenger should sit.
4. Select the vehicle Blueprint defaults or instance and assign the components to
   `PassengerSeatPoints` in the **Omega | Vehicle | Passengers** category.
5. Ensure the vehicle has enough seats for the intended squad. Unassigned or invalid
   seat entries are skipped.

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

This is a configurable prototype, not a complete vehicle interaction system. Seat
components must be placed in the Blueprint. Exit positions are approximate and are
not checked with a ground/navmesh trace; validate them on each map. Passenger
animations, seat belts, doors, turret crew roles, and automatic player/driver
interaction are not implemented by this change. The existing player driver enter/exit
flow remains separate.
