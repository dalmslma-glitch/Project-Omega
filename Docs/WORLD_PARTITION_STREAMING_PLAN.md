# PROJECT OMEGA — World Partition streaming plan

## Purpose

Define a data-first handoff for splitting large regions into streamable Unreal Engine 5.6 World Partition cells. This is a staging contract and validation tool; it does not generate a .umap, World Partition actors, HLOD assets, or a playable city.

## Current template

- Template: `Config/WorldStreamingPlan.template.json`
- Validator: `Tools/World/ValidateWorldStreamingPlan.py`
- Tests: `Tools/World/test_world_streaming_plan.py`
- Coordinate unit: Unreal centimetres, X east, Y north, Z up.
- Runtime grid identifier: `Omega_Runtime`.
- Initial planning values: 256 m cell size and 768 m loading range. These are provisional tuning values, not measured device-optimal settings.
- Required Data Layers: Gameplay, Environment, POI.
- HLOD is mandatory for distant representations; exact generation settings require Unreal Editor review.

## Region and cell rules

1. A region must reference the canonical `Config/WorldRegionManifest.json`.
2. Do not author region bounds or origin until the source GIS, vertical datum, and local transform are approved.
3. Every authored cell needs a unique stable ID, a known Data Layer, and finite min/max bounds in centimetres.
4. Cell bounds must be contained by their region bounds.
5. A region with no licensed geometry remains a zero-cell planning template; no fictional tile coordinates are allowed.
6. Keep adjacent tile boundaries derived from the same source transform to avoid gaps, overlaps, and seam drift.

## Runtime design requirements

- Configure World Partition Runtime Grid in the Unreal World Settings and match the `Omega_Runtime` identifier.
- Use Data Layers to separate gameplay-critical actors, environment dressing, and points of interest.
- Build HLOD layers for distant buildings/terrain; verify silhouettes, materials, and occlusion at target camera distances.
- Keep collision and navigation data aligned with the source cell extents; do not stream visual-only geometry as walkable ground.
- Use a controlled prefetch margin for vehicle speed and flight, then profile transitions for hitches.
- Validate actor references across cell boundaries, save/load while cells stream, and ensure mission-critical actors are not unloaded unexpectedly.
- Set memory and texture-pool budgets only after profiling on target Android hardware; null values mean not measured.

## Required acceptance gates

Licensed geometry, origin-transform verification, boundary seam tests, stream-in/stream-out tests, HLOD visual checks, Android memory profiling, and Android device QA must all pass before a region can be called playable or approved.

## Honest status

The repository currently contains the streaming plan template and static validator only. No World Partition map, runtime grid asset, HLOD output, real region bounds, cell geometry, Unreal compilation, Android package, or device streaming test is claimed.
