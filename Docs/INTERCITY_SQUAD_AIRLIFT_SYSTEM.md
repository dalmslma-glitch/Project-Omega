# PROJECT OMEGA — Inter-City Travel, Squad Airlift and World Streaming

**Status:** Production specification; not a claim that the runtime is implemented.
**Engine target:** Unreal Engine 5.6 / Android ARM64.
**Related data:** `Config/WorldRegionManifest.json`.

## 1. Player-facing experience

The world map is a travel planner, not a teleport menu that hides the world structure. For each discovered destination it presents:
- Region and city name, discovery state, available landing/arrival facilities.
- Straight-line geographic distance, actual road-network distance, and air-corridor distance as separate values.
- Estimated travel duration, route type, required vehicle family, squad capacity and any mission restrictions.
- A clear distinction between a continuous playable journey and an optional cinematic transition.
- Current origin, selected destination, squad members travelling, and any member who cannot board.

The map must never display a guessed distance or travel time. If route data is incomplete, show “غير متاح بعد” / “Not measured” and disable the route until its data is approved.

## 2. Route and coordinate integrity

- Store source geography in WGS84 longitude/latitude and elevation with source/license/attribution/date metadata.
- Use a documented local projected coordinate system or a region-specific local tangent plane for metric calculations. Never treat degrees as meters.
- Convert to Unreal centimeters only through a tested region transform with an explicit origin and axis convention.
- Keep four different measurements: geodesic reference distance, road graph length, authored air-route length, and estimated gameplay travel duration.
- Road route length is the sum of validated road-edge lengths, not a straight line between cities.
- Air route length is calculated from the authored in-game route geometry; the corridor is fictional game navigation and is not an operational aviation chart.
- Every route has provenance, revision, validation status, and a stable ID. Changes to source geography trigger route revalidation.

## 3. Squad passenger manifest

Each travel request creates a temporary travel manifest containing:
- Travel ID, origin, destination, selected route and transport class.
- Squad manager identity and the stable IDs of requested squad members.
- Per-member state: REQUESTED, BOARDING, SEATED, LEFT_BEHIND, DISEMBARKING, ARRIVED, or FAILED.
- Seat ID and seat transform reference for each seated passenger.
- Vehicle ID, capacity, reserved seats, and boarding completion state.
- Mission checkpoint and persistent squad/mission state snapshot.

Rules:
1. Never silently discard a squad member. Show who cannot board and why.
2. Check capacity before departure; allow the player to wait, choose another vehicle, or explicitly travel with a partial squad.
3. A passenger cannot occupy two seats or two vehicles.
4. A downed, dead, invalid, or otherwise ineligible character must be handled by a clear policy; never attach an invalid actor.
5. Preserve role, health, inventory, equipment, squad order, and character identity across travel.
6. On cancellation or vehicle destruction, restore passengers to a valid recoverable state and do not corrupt the save.

## 4. Boarding and disembarking flow

Boarding sequence:
1. Player interacts with the transport and selects “Board squad”.
2. System validates vehicle state, seat definitions, capacity, member eligibility and safe boarding range.
3. The player sees the passenger list and seat allocation.
4. Boarding is performed one character at a time with an animation/transition state and a timeout.
5. Confirm each attachment to its assigned seat before marking that member SEATED.
6. Departure is enabled only when the player confirms the displayed passenger manifest.

Arrival sequence:
1. Destination region and arrival area are loaded and validated before passengers are released.
2. Resolve a safe arrival point for every passenger using floor projection, collision/overlap checks, navigability where required, and spacing from other passengers.
3. Keep passengers attached if no safe exit point is available; show a recoverable message rather than spawning inside geometry.
4. Detach passengers, restore collision/movement/AI, and restore their prior squad order.
5. Confirm every passenger reaches ARRIVED or a clearly surfaced recovery state.
6. Save the resulting mission/squad state only after the arrival transaction is consistent.

## 5. Travel state machine

`IDLE → ROUTE_SELECTED → PREFLIGHT_VALIDATION → BOARDING → READY_TO_DEPART → IN_TRANSIT → ARRIVAL_REGION_LOADING → ARRIVAL_VALIDATION → DISEMBARKING → COMPLETE`

Recoverable branches:
- `ROUTE_SELECTED → CANCELLED`
- `PREFLIGHT_VALIDATION → BLOCKED` (capacity, missing seat, missing route, mission lock)
- `BOARDING → BOARDING_PARTIAL` (one or more squad members cannot board)
- `IN_TRANSIT → INTERRUPTED` (player cancellation where allowed, vehicle failure, save/resume)
- `ARRIVAL_REGION_LOADING → LOAD_FAILED` (keep passengers safe; retry or return to origin)
- `ARRIVAL_VALIDATION → NO_SAFE_EXIT` (do not detach passengers)

Every transition is idempotent where possible, logged with Travel ID, and guarded against duplicate callbacks.

## 6. Playable flight and cinematic travel

- Playable flight keeps the player in control with touch-friendly simplified flight controls, camera modes, altitude/heading feedback, and a clear pause/exit policy.
- Cinematic fast travel is optional, clearly labeled, skippable where safe, and must not pretend the player flew the aircraft.
- Both modes use the same route, manifest, arrival validation and save transaction.
- Do not force long unskippable travel sequences.
- Aircraft classes and seat capacities are data-driven and validated against the actual configured Blueprint seat components.
- The existing aircraft pawn is an arcade prototype. Its passenger seat hooks do not by themselves constitute this system.

## 7. World streaming and memory safety

- Use World Partition / streaming sources and region Data Layers where appropriate.
- Keep origin and destination region IDs explicit; load the destination before unloading the origin when memory allows.
- For constrained devices, use a staged transition: save checkpoint, show loading screen, release nonessential origin actors, load destination, validate arrival, then resume.
- Never unload the region containing an active player/passenger actor.
- Use HLOD, instancing, LODs, texture streaming and collision simplification based on measured Android profiling.
- Provide loading progress, timeout, retry, cancellation policy and recovery to the last valid checkpoint.
- Do not promise seamless cross-country streaming until memory and thermal tests prove it on target phones.

## 8. UI, accessibility and localization

- Arabic RTL, Turkish and English.
- Large touch targets; readable map labels; scalable text and high-contrast route lines.
- Screen-reader-friendly destination and passenger labels where supported.
- Color is never the only indicator of route availability or passenger status.
- Every error explains the reason and a safe next action.
- Keep all travel UI usable on tall/narrow Android screens and within system safe areas.

## 9. Save integrity and edge cases

Test save/load at every major state: before boarding, during boarding, ready to depart, in transit, destination loading, arrival validation and after disembark.
- App backgrounded, process killed, low memory, storage full, device rotation, interrupted loading.
- Vehicle destroyed or becomes unavailable.
- A squad member is downed, eliminated, missing, or unregistered during boarding.
- Destination becomes unavailable or the route data revision changes.
- Seat component removed or duplicated in a Blueprint.
- Multiple passengers request the same seat or arrive at overlapping exit points.
- Player cancels travel or chooses a partial squad.
- Save data from an older game version is migrated safely.

## 10. Audio and presentation

- Distinct cabin ambience, engine/rotor sound, door/ramp sounds, seat/boarding feedback, landing and disembark cues.
- Voice and UI messages localized in Arabic, Turkish and English.
- Dialogue IDs and subtitle timings are tracked in the existing voice production pipeline; no placeholder audio is considered recorded or approved.
- Camera shake, motion blur and loudness have accessibility settings.

## 11. Performance and QA gates

Do not approve until all checks pass:
- Unit tests for route distance calculations, coordinate transforms, route graph integrity and state transitions.
- Automation tests for capacity, partial squads, duplicate seats, invalid characters and cancellation.
- Safe-exit tests with floor projection, collision sweeps, navmesh and passenger spacing.
- Save/load and interruption tests at every state.
- World streaming tests with low-memory recovery.
- Blueprint validation for seat component count, unique seat IDs and valid transforms.
- Android tests on named physical devices: install, travel, pause/resume, memory, thermal, frame time, audio, touch and RTL.
- Final gameplay QA with a full squad from one city to another by road and by air.

## 12. Current implementation boundary

Existing source provides basic aircraft passenger seat hooks and squad-manager board/disembark calls. Boarding uses configured seat points and a proximity check; current disembark uses a simple offset. This document defines the complete target but does not implement it. The route planner, passenger manifest UI/state machine, safe exit validation, destination streaming, travel save transaction, airport interactions, animations, and full Android QA remain future implementation work.

## 13. Acceptance definition

Inter-city squad travel is APPROVED only when a player can select a sourced destination, see measured route data, board a correctly listed squad, complete a playable or explicitly cinematic trip, arrive in a streamed destination, safely disembark every passenger, retain all squad/mission state, save and resume correctly, and pass physical Android device QA in all supported UI languages.
