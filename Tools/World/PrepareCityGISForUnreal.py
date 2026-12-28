#!/usr/bin/env python3
"""Prepare a fully sourced city GIS package for deterministic Unreal staging indexes.

This orchestrates validation and indexing only. It does not import or create Unreal assets.
"""
import argparse
import hashlib
import json
from pathlib import Path

from ValidateCityGISPackage import validate_package
from ValidateWorldFeatureLayerMapping import validate as validate_mapping
from ValidateWorldStreamingPlan import validate as validate_plan
from GenerateFeatureCellIndex import build_index, COORDINATE_SYSTEM

REQUIRED_STATUS = {"SOURCE_READY", "VALIDATED_FOR_IMPORT"}


def feature_ids(document, label):
    if not isinstance(document, dict) or document.get("type") != "FeatureCollection":
        raise ValueError(f"{label}: expected a GeoJSON FeatureCollection")
    features = document.get("features")
    if not isinstance(features, list) or not features:
        raise ValueError(f"{label}: features must be a non-empty list")
    ids = []
    for index, feature in enumerate(features):
        if not isinstance(feature, dict) or feature.get("type") != "Feature":
            raise ValueError(f"{label}: malformed feature at index {index}")
        props = feature.get("properties")
        if not isinstance(props, dict):
            raise ValueError(f"{label}: feature {index} properties must be an object")
        fid = props.get("feature_id", feature.get("id"))
        if not isinstance(fid, (str, int)) or isinstance(fid, bool):
            raise ValueError(f"{label}: feature {index} has no valid feature_id")
        ids.append(str(fid))
    if len(ids) != len(set(ids)):
        raise ValueError(f"{label}: duplicate feature IDs")
    return ids


def prepare(package_manifest, mapping_path, streaming_plan_path, converted_dir,
            output_dir, region_id=None):
    package_path = Path(package_manifest).resolve()
    package_root = package_path.parent
    package = json.loads(package_path.read_text(encoding="utf-8"))
    if package.get("status") not in REQUIRED_STATUS:
        raise ValueError("GIS package must be SOURCE_READY or VALIDATED_FOR_IMPORT; templates cannot be prepared")
    validate_package(package_path)
    mapping = json.loads(Path(mapping_path).read_text(encoding="utf-8"))
    plan = json.loads(Path(streaming_plan_path).read_text(encoding="utf-8"))
    validate_plan(plan)
    validate_mapping(mapping, package, plan)

    region_id = region_id or package.get("region_id")
    if not isinstance(region_id, str) or package.get("region_id") != region_id:
        raise ValueError("GIS package region_id must exactly match the requested region")
    regions = [r for r in plan.get("regions", []) if r.get("region_id") == region_id]
    if len(regions) != 1:
        raise ValueError(f"Streaming plan must contain exactly one region {region_id}")
    region = regions[0]
    if region.get("bounds_unreal_cm") is None or region.get("origin_unreal_cm") is None:
        raise ValueError("Approved local region bounds and origin are required")
    if not region.get("cells"):
        raise ValueError("Generated World Partition cells are required before GIS preparation")

    mapping_by_id = {entry["source_layer_id"]: entry for entry in mapping["layers"]}
    required_targets = set(plan["streaming_policy"]["data_layers_required"])
    available_targets = {cell["data_layer"] for cell in region["cells"]}
    missing_targets = sorted(required_targets - available_targets)
    if missing_targets:
        raise ValueError("Generated cells are missing required Data Layers: " + ", ".join(missing_targets))

    converted_root = Path(converted_dir).resolve()
    staged = []
    layer_by_id = {layer["id"]: layer for layer in package["layers"]}
    for layer_id in sorted(mapping_by_id):
        layer = layer_by_id[layer_id]
        source_path = (package_root / layer["path"]).resolve()
        source_raw = source_path.read_bytes()
        source_doc = json.loads(source_raw.decode("utf-8"))
        converted_path = converted_root / f"{layer_id}.local.geojson"
        if not converted_path.is_file():
            raise ValueError(f"{layer_id}: missing converted file {converted_path.name}")
        converted_raw = converted_path.read_bytes()
        converted_doc = json.loads(converted_raw.decode("utf-8"))
        source_ids = feature_ids(source_doc, f"{layer_id} source")
        converted_ids = feature_ids(converted_doc, f"{layer_id} converted")
        if source_ids != converted_ids:
            raise ValueError(f"{layer_id}: converted feature IDs/order differ from source GIS layer")
        if converted_doc.get("coordinate_system") != COORDINATE_SYSTEM:
            raise ValueError(f"{layer_id}: converted file has the wrong Unreal coordinate contract")
        target = mapping_by_id[layer_id]["data_layer"]
        for index, feature in enumerate(converted_doc["features"]):
            declared = feature["properties"].get("data_layer")
            if declared is not None and declared != target:
                raise ValueError(f"{layer_id} feature {index}: data_layer conflicts with explicit mapping")
            feature["properties"]["data_layer"] = target
        index_doc = build_index(converted_doc, plan, region_id, target)
        index_doc.update({
            "source_layer_id": layer_id,
            "semantic_role": mapping_by_id[layer_id]["role"],
            "source_geojson_sha256": hashlib.sha256(source_raw).hexdigest(),
            "converted_geojson_sha256": hashlib.sha256(converted_raw).hexdigest(),
        })
        staged.append({
            "source_layer_id": layer_id,
            "data_layer": target,
            "role": mapping_by_id[layer_id]["role"],
            "feature_count": len(source_ids),
            "source_sha256": hashlib.sha256(source_raw).hexdigest(),
            "converted_sha256": hashlib.sha256(converted_raw).hexdigest(),
            "index": index_doc,
        })

    destination = Path(output_dir).resolve()
    if destination.exists() and any(destination.iterdir()):
        raise ValueError("Output directory must be empty; refusing to overwrite prior preparation results")
    destination.mkdir(parents=True, exist_ok=True)

    index_entries = []
    for item in staged:
        filename = f"feature_index_{item['source_layer_id']}.json"
        payload = json.dumps(item["index"], ensure_ascii=False, indent=2) + "\\n"
        (destination / filename).write_text(payload, encoding="utf-8")
        index_entries.append({
            "source_layer_id": item["source_layer_id"],
            "data_layer": item["data_layer"],
            "role": item["role"],
            "feature_count": item["feature_count"],
            "source_geojson_sha256": item["source_sha256"],
            "converted_geojson_sha256": item["converted_sha256"],
            "index_file": filename,
            "cross_cell_feature_count": item["index"]["cross_cell_feature_count"],
        })

    summary = {
        "schema_version": 1,
        "status": "UNREAL_STAGING_INDEXES_READY",
        "region_id": region_id,
        "engine": "Unreal Engine 5.6",
        "coordinate_system": COORDINATE_SYSTEM,
        "gis_package_id": package.get("package_id"),
        "gis_package_status": package["status"],
        "source_provenance": package.get("source"),
        "streaming_runtime_grid": plan["streaming_policy"]["runtime_grid"],
        "cell_size_m": plan["streaming_policy"]["cell_size_m"],
        "region_cell_count": len(region["cells"]),
        "data_layers_with_cells": sorted(available_targets),
        "layer_count": len(index_entries),
        "feature_count": sum(entry["feature_count"] for entry in index_entries),
        "layers": index_entries,
        "limitations": [
            "Preparation validates sourced GIS and writes deterministic feature-to-cell index metadata only.",
            "No Unreal actors, meshes, landscapes, Data Layer assets, maps, HLOD or navigation data are created.",
            "GIS licensing validity, survey accuracy, topology, coordinate datum, visual quality and Unreal import require separate review.",
            "Features are assigned using conservative axis-aligned 3D bounding boxes, not exact geometry clipping."
        ],
    }
    (destination / "city_import_preparation.json").write_text(
        json.dumps(summary, ensure_ascii=False, indent=2) + "\\n", encoding="utf-8")
    return summary


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--package", type=Path, required=True, help="Source-ready city GIS package manifest")
    parser.add_argument("--mapping", type=Path, default=Path("Config/WorldFeatureLayerMapping.json"))
    parser.add_argument("--streaming-plan", type=Path, required=True, help="Plan with approved bounds and generated cells")
    parser.add_argument("--converted-dir", type=Path, required=True,
                        help="Directory containing <canonical_layer_id>.local.geojson files")
    parser.add_argument("--output-dir", type=Path, required=True, help="New or empty output directory")
    parser.add_argument("--region", help="Must match the GIS package region_id")
    args = parser.parse_args()
    result = prepare(args.package, args.mapping, args.streaming_plan,
                     args.converted_dir, args.output_dir, args.region)
    print(json.dumps({
        "status": result["status"],
        "region_id": result["region_id"],
        "layers": result["layer_count"],
        "features": result["feature_count"],
        "output_dir": str(args.output_dir),
        "note": "Staging metadata only; no Unreal assets were imported."
    }, indent=2))


if __name__ == "__main__":
    main()
