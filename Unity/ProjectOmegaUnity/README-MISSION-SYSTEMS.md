# PROJECT OMEGA — Mission Objectives and Countdown

## Unique objective tracking
`MissionDirector.CompleteObjective(string objectiveId)` ignores repeated completion of the same ID during one mission run. `ResetMission()` clears the ID set and resets progress.

## Destroy a target vehicle
1. Add `VehicleHealth` to the target vehicle.
2. Add `VehicleDestroyedMissionObjective` to the same object (or assign the target in the Inspector).
3. Assign a MissionDirector and a unique objective ID.
4. The objective completes when VehicleHealth reaches zero and invokes its disabled event.

## Capture / arrival zone
1. Add a trigger collider to a zone volume.
2. Add `MissionCaptureZone`.
3. Assign the MissionDirector and unique objective ID.
4. Choose whether to accept the Player tag and/or an occupied vehicle.
5. For a vehicle-only checkpoint, disable acceptPlayer and enable acceptOccupiedVehicle. Optionally set a required vehicle tag.

## Countdown
1. Add `MissionCountdown` to a mission controller object.
2. Set durationSeconds and connect onTimeChanged to a HUD timer display.
3. Connect onTimerExpired to a mission-failed panel, alarm, or reinforcement event.
4. Call StartTimer from the mission start event, or enable startOnEnable.

All of these are code foundations. They require actual scene colliders, object tags, Inspector references, UI bindings and Unity runtime testing.
