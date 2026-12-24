# Citadel Interaction Stations

**Status:** Reusable Unreal C++ station actor added; the actual Citadel level, meshes, widgets, and device testing are still pending.

`AOmegaCitadelStation` is the interaction endpoint for the five planned command-hub stations.

## Station types
- `WarRoom`: mission board, briefing, campaign status, and results.
- `Garage`: vehicle inspection, unlocks, and selection.
- `EquipmentRoom`: Commander and squad appearance/loadout.
- `TrainingYard`: movement, interaction, and vehicle tutorials.
- `Helipad`: authored arrival and extraction presentation.

## Integration
1. Place an instance or Blueprint child of `AOmegaCitadelStation` at each station interaction point in the Citadel map.
2. Assign a stable unique `StationId`, station type, localized display name, and interaction prompt.
3. Call `Interact(PlayerCharacter)` from the mobile interaction button or the hub's interaction trace.
4. The station validates the actor, saves the station ID through `UOmegaProgressionLibrary`, and only then broadcasts `OnStationActivated`.
5. Bind the station event in a Blueprint child to open the matching station widget.

Failed save or invalid interaction returns `false` and does not broadcast activation. UI must show success only after a true result.

## Acceptance checks
- Compile with Unreal Engine 5.6.
- Place all five station types in the Citadel level and connect their Blueprint widgets.
- Verify mobile interaction targets, Arabic RTL/Turkish/English labels, and focus/navigation behavior.
- Verify the last station survives force-close and relaunch using the campaign save.
- Verify a failed save does not open the station panel.