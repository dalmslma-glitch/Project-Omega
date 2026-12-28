# City GIS to Unreal staging orchestrator

## Purpose

`Tools/World/PrepareCityGISForUnreal.py` joins the existing source-package, GIS-to-Data-Layer mapping, World Partition plan, and feature-cell index validators into one fail-closed preparation command.

It accepts only a real `SOURCE_READY` or `VALIDATED_FOR_IMPORT` city package. The placeholder Damascus template is intentionally rejected. The package must pass provenance, file fingerprint, CRS, geometry, feature-ID, and source-ID checks before any output is written.

## Required inputs

1. A source-ready GIS manifest with all eleven canonical city layers and their source GeoJSON files.
2. `Config/WorldFeatureLayerMapping.json`, which explicitly maps every source layer to Environment, Gameplay, or POI.
3. A validated World Streaming plan with approved local Unreal-centimetre bounds/origin and generated cells for every required Data Layer.
4. One converted local GeoJSON file per canonical source layer, named `<layer_id>.local.geojson`, in the converted input directory. Each file must use the exact coordinate marker `Unreal local centimetres; X=east,Y=north,Z=up`.

The converted file must preserve the source feature IDs and order. A feature-level Data Layer override is rejected when it conflicts with the explicit mapping. No coordinate origin, GIS feature, Data Layer, or cell is inferred.

## Command

```bash
python3 Tools/World/PrepareCityGISForUnreal.py \
  --package Data/World/SY_DAMASCUS_METRO/manifest.json \
  --mapping Config/WorldFeatureLayerMapping.json \
  --streaming-plan Config/WorldStreamingPlan.approved.json \
  --converted-dir Build/GIS/SY_DAMASCUS_METRO/Local \
  --output-dir Build/GIS/SY_DAMASCUS_METRO/UnrealStaging
```

The output directory must be new or empty. The tool validates all inputs and builds all indexes in memory before writing, then emits:

- `city_import_preparation.json`: package provenance, region/cell coverage, per-layer counts, source and converted SHA-256 fingerprints, and index filenames.
- `feature_index_<layer_id>.json`: deterministic feature-to-cell assignments for each canonical layer.

## Safety and limits

- Missing source layers, placeholder provenance, hash drift, missing converted files, feature-ID drift, coordinate-contract mismatch, unapproved bounds, missing Data Layer cells, out-of-region geometry, and output overwrites fail the command.
- Cell assignment uses conservative axis-aligned 3D bounding boxes; it is not exact geometry clipping.
- This command creates staging metadata only. It does not create Unreal Data Layer assets, actors, meshes, landscapes, maps, HLOD, navigation meshes, or a playable city.
- Legal license review, geographic/survey accuracy, topology, elevation datum, visual quality, Unreal Editor import, C++ compilation, Android packaging, and physical-device QA remain separate production gates.
