# OMEGA Urban Test City — Procedural Greybox Generator

**Status:** Generator source and fictional layout are committed. The Unreal level is created only when the script is run inside Unreal Editor 5.6. This repository commit does not contain a generated `.umap`.

## What this batch produces in Unreal

Running `Tools/Unreal/GenerateOmegaUrbanGreybox.py` from the Unreal Editor Python console or an Editor Utility workflow will create a new level at:

`/Game/Worlds/UrbanPrototype/L_OmegaUrbanGreybox`

It builds:
- A 2.2 km square ground blockout.
- A connected orthogonal arterial road grid and sidewalks.
- Secondary street segments through 16 blocks.
- 64 deterministic building massing cubes with varied footprints and heights.
- Seven labelled POI TargetPoint anchors and a PlayerStart.
- A broad NavMeshBoundsVolume and basic directional/sky lighting.
- A saved new level; it does not overwrite an existing authored map.

## Run instructions

1. Open the project in Unreal Engine 5.6 on a supported Windows build machine.
2. Enable **Python Editor Script Plugin** (and restart the editor if requested).
3. Confirm `Config/OmegaUrbanGreyboxLayout.json` exists in the project.
4. Open the Python console or execute the script through the editor's Python execution workflow.
5. Run `Tools/Unreal/GenerateOmegaUrbanGreybox.py`.
6. Open `/Game/Worlds/UrbanPrototype/L_OmegaUrbanGreybox` and inspect the generated level.
7. Build the navigation mesh, verify player start and collision, and bind mission logic to the labelled POIs.

## What this is — and is not

This is a real Unreal Editor generation script for a **fictional generic city blockout**. It uses Unreal's built-in cube mesh as temporary massing geometry. It is not a final realistic city, not Damascus or Istanbul, and not real GIS-derived geometry. It has no authored building interiors, doors, windows, final PBR materials, traffic, civilians, combat AI, mission Blueprint logic, custom terrain, HLOD, or Android performance certification.

The generator is deliberately non-destructive: it creates a new map path. Review the Unreal log and saved map after execution. A successful script run is only the start of editor validation, not proof of a playable mission or Android-ready city.

## Next production gates

- Replace blockout cubes with licensed modular building kits and environment meshes.
- Add road markings, curbs, intersections, street furniture, signage and district-specific architecture.
- Author enterable interiors for mission-critical buildings.
- Add player/enemy/squad spawn logic, cover, objectives and mission state.
- Build and inspect NavMesh; test AI traversal and vehicle clearance.
- Configure World Partition and HLOD based on actual map bounds and profiling.
- Add PBR material instances, baked/mobile-compatible lighting and LODs.
- Package ARM64 and profile memory, GPU, thermal behaviour and streaming on a physical Android device.
