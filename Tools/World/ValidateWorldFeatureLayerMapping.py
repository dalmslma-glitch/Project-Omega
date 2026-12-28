#!/usr/bin/env python3
"""Validate explicit city GIS source-layer to Unreal World Partition Data Layer mapping."""
import argparse
import json
from pathlib import Path

CANONICAL_LAYERS = {
    "terrain_elevation", "hydrology_coastline", "road_network", "districts_land_use",
    "building_footprints", "public_facilities", "transport_hubs", "shops_services",
    "vegetation_environment", "ambient_population_traffic", "navigation_collision",
}


def validate(mapping, gis_manifest, streaming_plan):
    if not isinstance(mapping, dict) or mapping.get("schema_version") != 1:
        raise ValueError("Unsupported or malformed layer mapping schema")
    if mapping.get("engine") != "Unreal Engine 5.6":
        raise ValueError("Layer mapping must target Unreal Engine 5.6")
    plan_layers = (streaming_plan.get("streaming_policy") or {}).get("data_layers_required")
    if not isinstance(plan_layers, list) or not plan_layers or len(plan_layers) != len(set(plan_layers)):
        raise ValueError("Streaming plan must declare unique required Data Layers")
    entries = mapping.get("layers")
    if not isinstance(entries, list):
        raise ValueError("Mapping layers must be a list")
    seen = set()
    for entry in entries:
        if not isinstance(entry, dict):
            raise ValueError("Each mapping entry must be an object")
        source_id = entry.get("source_layer_id")
        target = entry.get("data_layer")
        role = entry.get("role")
        if source_id not in CANONICAL_LAYERS:
            raise ValueError(f"Unknown source GIS layer: {source_id}")
        if source_id in seen:
            raise ValueError(f"Duplicate source GIS layer mapping: {source_id}")
        seen.add(source_id)
        if target not in plan_layers:
            raise ValueError(f"{source_id}: target Data Layer is not declared by streaming plan: {target}")
        if not isinstance(role, str) or not role.strip():
            raise ValueError(f"{source_id}: an explicit non-empty role is required")
    missing = sorted(CANONICAL_LAYERS - seen)
    extra = sorted(seen - CANONICAL_LAYERS)
    if missing or extra:
        raise ValueError(f"Mapping must cover all canonical layers exactly; missing={missing}, extra={extra}")
    gis_layers = gis_manifest.get("layers")
    if not isinstance(gis_layers, list):
        raise ValueError("GIS manifest must contain a layers list")
    gis_ids = [layer.get("id") for layer in gis_layers if isinstance(layer, dict)]
    if len(gis_ids) != len(gis_layers) or len(gis_ids) != len(set(gis_ids)):
        raise ValueError("GIS manifest contains malformed or duplicate layer entries")
    missing_gis = sorted(CANONICAL_LAYERS - set(gis_ids))
    extra_gis = sorted(set(gis_ids) - CANONICAL_LAYERS)
    if missing_gis or extra_gis:
        raise ValueError(f"GIS manifest layer set differs from canonical contract; missing={missing_gis}, extra={extra_gis}")
    return len(entries), sorted(set(entry["data_layer"] for entry in entries))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--mapping", type=Path, default=Path("Config/WorldFeatureLayerMapping.json"))
    parser.add_argument("--gis-manifest", type=Path, default=Path("Data/World/SY_DAMASCUS_METRO/manifest.template.json"))
    parser.add_argument("--streaming-plan", type=Path, default=Path("Config/WorldStreamingPlan.template.json"))
    args = parser.parse_args()
    mapping = json.loads(args.mapping.read_text(encoding="utf-8"))
    gis_manifest = json.loads(args.gis_manifest.read_text(encoding="utf-8"))
    streaming_plan = json.loads(args.streaming_plan.read_text(encoding="utf-8"))
    count, targets = validate(mapping, gis_manifest, streaming_plan)
    print(json.dumps({"status": "GIS_DATA_LAYER_MAPPING_VALID", "mapped_source_layers": count,
                      "target_data_layers": targets,
                      "note": "Mapping metadata only; no Unreal assets or GIS geometry were imported."}, indent=2))


if __name__ == "__main__":
    main()
