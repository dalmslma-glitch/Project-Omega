# Mobile Citadel Interaction

**Status:** Source integration added; Unreal compilation and Android touch testing pending.

## Interaction flow
- Every `AOmegaCitadelStation` owns a query-only sphere collision volume configured to block the Visibility trace channel.
- The player character exposes `TouchInteract()`, which traces from the active player view up to the configurable `InteractionTraceDistance` (default 450 Unreal units).
- The trace ignores the player character and only activates a hit actor that casts to `AOmegaCitadelStation`.
- The station persists its stable station ID and broadcasts `OnStationActivated` only after the save succeeds.
- A mobile UMG interaction button can call `TouchInteract()`; the optional legacy input action name `Interact` is also bound for controller/keyboard testing.

## Level setup
1. Place five station actors or Blueprint children in the Citadel.
2. Set each station's ID, type, display name, prompt, and interaction radius.
3. Bind `OnStationActivated` to the correct War Room, Garage, Equipment, Training, or Helipad widget.
4. Add an on-screen interaction button to the mobile HUD and call the possessed character's `TouchInteract` function.
5. Ensure station collision remains on the Visibility channel and that no blocking decorative mesh obscures the station interaction volume.

## QA
- Test aim/trace from both camera perspectives and at the edge of the interaction radius.
- Confirm unrelated actors and non-character actors do not activate stations.
- Confirm failed saves do not open station panels.
- Test touch target size, RTL layout, and save/relaunch on physical Android devices.
