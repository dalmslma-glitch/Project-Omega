# Deterministic World Partition cell generation

This tool turns **approved local Unreal-centimetre bounds** into deterministic 2D grid cells. It does not convert raw latitude/longitude and never invents a region origin or bounds.

## Run

1. Start with a copy of `Config/WorldStreamingPlan.template.json`.
2. Fill `bounds_unreal_cm` and `origin_unreal_cm` only after licensed GIS, vertical datum and the GeoJSON-to-Unreal transform are reviewed.
3. Run:

```bash
python3 Tools/World/GenerateWorldPartitionCells.py /path/to/approved-plan.json /path/to/generated-plan.json --region SY_DAMASCUS_METRO --data-layer Environment
```

The tool uses the plan's cell size, clips edge cells to the region bounds, preserves the full region Z range, creates stable IDs, refuses unknown Data Layers and refuses to overwrite existing cells. Review the output with `ValidateWorldStreamingPlan.py` before Unreal import.

To create the same spatial grid independently for every required Data Layer (Environment, Gameplay and POI), use:

```bash
python3 Tools/World/GenerateWorldPartitionCells.py /path/to/approved-plan.json /path/to/generated-plan.json --region SY_DAMASCUS_METRO --all-data-layers
```

The multi-layer mode gives each Data Layer its own cell IDs and bounds. This allows feature indexing to find cells in the correct layer without mixing gameplay, environment and POI assignments.

## Important boundaries

- Cell bounds are planning metadata, not a .umap or generated World Partition actor package.
- The default mode still creates one selected Data Layer for backwards compatibility. The optional `--all-data-layers` mode creates matching grids for every required layer.
- These grids remain metadata; gameplay, environment and POI actor assignment remains a separate Unreal authoring/import step.
- Cell size and loading range remain provisional until profiled on the target Android device.
- Adjacent cells share exact computed edges. Actual GIS transform accuracy, seam visuals, navigation, HLOD and stream transitions still require Unreal Editor and device QA.
