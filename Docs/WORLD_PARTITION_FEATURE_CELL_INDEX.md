# Deterministic feature-to-cell index

This tool links features from a **previously converted local Unreal-centimetre GeoJSON** file to the generated cells in a validated World Partition streaming plan. It does not download, invent, reproject or edit source geometry.

## Run

First validate the GIS intake package and convert each sourced layer using `ConvertGeoJSONToUnrealLocal.py`. Then generate and validate the region cells. Finally run:

```bash
python3 Tools/World/GenerateFeatureCellIndex.py /path/to/layer.local.geojson /path/to/generated-plan.json /path/to/feature-cell-index.json --region SY_DAMASCUS_METRO --data-layer Environment
```

A feature may override the default Data Layer with a `data_layer` property, but only values declared in `streaming_policy.data_layers_required` are accepted. The output records feature IDs, local bounds, intersecting cell IDs, cross-cell features and the source file SHA-256.

## Spatial behavior and limits

- Uses axis-aligned 3D bounding-box intersection. It does not clip geometry or test exact polygon/line intersection.
- A feature touching a cell edge is assigned to both adjacent cells to avoid losing seam geometry.
- Features that do not intersect a cell in their declared Data Layer are rejected.
- Input must declare the exact Unreal local centimetre coordinate-system marker emitted by the converter; raw WGS84 GeoJSON is rejected.
- The index is planning metadata only. It does not create Unreal actors, Data Layers, maps, HLOD or World Partition packages.
- Source licensing, survey accuracy, transform validation, visual seams and Android streaming still require independent review and device QA.
