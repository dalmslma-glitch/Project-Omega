# Aircraft Squad Passenger Seats

## Setup in Unreal Editor 5.6
1. Open the helicopter or transport-drone Blueprint derived from `AOmegaAirVehiclePawn`.
2. Add one or more Scene Components beneath the aircraft root, positioned at the passenger seat locations.
3. Assign those components to the instance's `Passenger Seat Points` array in the Details panel. Array order determines boarding order.
4. Ensure squad soldiers are registered with an `AOmegaSquadManager` and have AI controllers.
5. From Blueprint, call `Board Squad Into Aircraft` on the squad manager and pass the aircraft pawn. The manager attempts to board registered soldiers that are within 1,800 cm and for whom a seat is available.
6. Call `Disembark Squad From Aircraft` to detach all passengers and restore walking movement.

## Runtime behavior
- Each passenger is attached to a distinct configured seat Scene Component.
- Boarding stops AI movement, disables character collision and movement, and preserves the soldier's AI controller.
- Disembarking detaches the soldier, places them beside the aircraft, restores collision, and returns character movement to walking.
- `Get Passenger Count` reports current occupied seats.

## Limitations / required validation
- No passenger seat points are auto-created: configure them on each aircraft Blueprint.
- The disembark placement is a simple lateral offset; it does not perform a floor/obstacle sweep.
- No seatbelt, door, or passenger animation is wired by this source change.
- Unreal compilation, Blueprint setup, in-editor tests, and Android APK build have not been run.
