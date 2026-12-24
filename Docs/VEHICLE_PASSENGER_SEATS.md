# Vehicle Passenger Seat Framework

## Scope
`UOmegaVehiclePassengerSeatComponent` provides a reusable, Blueprint-callable passenger-seat layer for vehicle actors. It is separate from the driver's possession/vehicle movement code.

## Setup
1. Add the component to a vehicle Blueprint (including a child of `AOmegaArcadeVehiclePawn`).
2. Configure the three default seat IDs and relative transforms, or add/change entries in the Seats array in the Blueprint defaults.
3. Call `BoardPassenger(Character, SeatId)` when a squad member boards.
4. Call `UnboardPassenger(SeatId)` to place that passenger beside the vehicle.
5. Use `GetAvailableSeatCount()` to update a squad/vehicle UI.

## Current behavior and limitations
- Boarding attaches the character to the vehicle root, disables character collision and movement, and keeps the character visible.
- Unboarding tries several nearby exit positions. If all placements fail, the passenger is reattached and remains seated.
- Seat transforms are generic defaults; each vehicle needs per-asset tuning and seated animation/IK.
- This component does not yet automatically discover squad members, command AI controllers to board, or synchronize multiplayer state.
- Unreal Engine 5.6 compilation, Blueprint integration, animation, collision testing, and Android device QA are still required.
