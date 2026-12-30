# Operation Zero — Mountain Training Region Greybox Production Brief

**Status:** Authored layout specification only. The companion JSON defines a fictional local gameplay grid. It is not a real-world map, GIS dataset, Unreal level, terrain mesh, or playable mission.

## Purpose and scope

Build the first complete PROJECT OMEGA vertical slice before expanding into Damascus or international cities. The target is a compact, believable mountain training area that proves the player, squad, combat, vehicles, mission flow, and Android controls together.

The machine-readable layout is `Config/OperationZeroTrainingRegion.template.json`. Its local metre coordinates are fictional design coordinates measured from the south-west corner of the greybox bounds. They must never be interpreted as WGS84 coordinates or used as real geographic claims.

## Greybox footprint

- Planning bounds: 1.4 km × 1.4 km, with a provisional vertical envelope.
- Valley floor: safe onboarding and initial vehicle movement.
- West ridge: rocky infantry approach and controlled sightlines.
- North ridge: distant mountain backdrop and optional elevated traversal.
- East slope: alternate route and terrain boundary.
- The listed points of interest are design anchors. Level designers may adjust them during editor review while preserving stable IDs and mission connectivity.

## Required playable sequence

1. Spawn at the command camp and complete movement, camera, and squad-follow onboarding.
2. Move to the infantry range; teach aiming, firing, reloading, crouching, and cover use.
3. Visit the vehicle pad; test entering, exiting, passenger seating, and mobile driving controls.
4. Travel to the rescue outpost; demonstrate squad orders, enemy awareness, and a rescue interaction.
5. Reach the extraction zone; complete the mission and verify save/resume while offline.

This sequence is a gameplay acceptance plan, not a claim that the mission already exists.

## Unreal Engine 5.6 implementation handoff

1. Create a new test level under the project's approved map directory; do not overwrite existing maps.
2. Greybox the 1.4 km footprint using landscape or modular terrain, then shape the four terrain zones.
3. Place the six required POI anchors using the JSON stable IDs as actor labels or metadata.
4. Build traversable dirt/gravel tracks and a foot-only switchback trail. Validate slopes, widths, collision, and vehicle turning clearance in-editor.
5. Configure World Partition with runtime grid `Omega_Runtime` and Data Layers `Gameplay`, `Environment`, and `POI`. Treat the JSON's 256 m cell size and 768 m load range as provisional values only.
6. Add PlayerStart, NavMeshBoundsVolume, mission triggers, squad/enemy spawners, vehicle spawn, rescue interaction, and extraction trigger.
7. Add naturalistic mountain materials, sparse vegetation, rocks, dust, fog, and day/night lighting. Keep gameplay silhouettes readable and avoid excessive foliage overdraw on Android.
8. Test all objectives with touch controls on a physical Android device; profile memory, GPU, thermal behaviour, loading, and streaming before tuning quality presets.

## Definition of done

The region may only be marked playable after all acceptance gates in the JSON pass and evidence is recorded. A JSON validator passing is not equivalent to Unreal Editor validation, Android packaging, or device QA.

## Not included yet

- No real-world Syrian coordinates or terrain source.
- No licensed GIS, satellite imagery, road/building dataset, or external geometry.
- No Unreal `.umap`, Landscape, meshes, collision, NavMesh, World Partition cells, or HLOD assets.
- No compiled game, APK, or physical-device test result.

The next geographic production stage after this vertical slice is a licensed Damascus pilot, using the existing world-region intake and provenance rules.
