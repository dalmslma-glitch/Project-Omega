#!/usr/bin/env python3
"""Build a deterministic feature-to-World-Partition-cell index from converted local GeoJSON."""
import argparse
import hashlib
import json
import math
from pathlib import Path
from ValidateWorldStreamingPlan import validate as validate_plan

COORDINATE_SYSTEM = "Unreal local centimetres; X=east,Y=north,Z=up"
SUPPORTED_GEOMETRIES = {"Point", "MultiPoint", "LineString", "MultiLineString", "Polygon", "MultiPolygon"}


def walk_positions(value):
    if (isinstance(value, list) and len(value) >= 3
            and all(isinstance(v, (int, float)) and not isinstance(v, bool)
                    and math.isfinite(v) for v in value[:3])):
        yield value[:3]
        return
    if not isinstance(value, list) or not value:
        raise ValueError("Malformed or empty local geometry coordinates")
    for child in value:
        yield from walk_positions(child)


def feature_bounds(feature, index):
    geometry = feature.get("geometry")
    if not isinstance(geometry, dict) or geometry.get("type") not in SUPPORTED_GEOMETRIES:
        raise ValueError(f"Feature {index}: missing or unsupported geometry type")
    positions = list(walk_positions(geometry.get("coordinates")))
    if not positions:
        raise ValueError(f"Feature {index}: no coordinate positions")
    return [[min(p[i] for p in positions) for i in range(3)],
            [max(p[i] for p in positions) for i in range(3)]]


def intersects(a, b):
    # Inclusive boundaries intentionally report features touching a cell seam in both cells.
    return all(a[0][axis] <= b[1][axis] and b[0][axis] <= a[1][axis]
               for axis in range(3))


def build_index(document, plan, region_id, default_data_layer):
    if not isinstance(document, dict) or document.get("type") != "FeatureCollection":
        raise ValueError("Expected converted local FeatureCollection")
    if document.get("coordinate_system") != COORDINATE_SYSTEM:
        raise ValueError("Input must use the exact converted Unreal-centimetre coordinate contract")
    features = document.get("features")
    if not isinstance(features, list) or not features:
        raise ValueError("FeatureCollection must contain at least one feature")
    validate_plan(plan)
    regions = [r for r in plan["regions"] if r["region_id"] == region_id]
    if len(regions) != 1:
        raise ValueError(f"Expected exactly one region named {region_id}")
    region = regions[0]
    if not region.get("cells"):
        raise ValueError("Region has no generated cells; generate and validate cells first")
    required_layers = plan["streaming_policy"]["data_layers_required"]
    if default_data_layer not in required_layers:
        raise ValueError(f"Unknown Data Layer: {default_data_layer}")
    region_bounds = region["bounds_unreal_cm"]
    cell_bounds = [(cell["cell_id"], cell["data_layer"], cell["bounds_unreal_cm"])
                   for cell in region["cells"]]
    seen, assignments, crossing = set(), [], []
    for index, feature in enumerate(features):
        if not isinstance(feature, dict) or feature.get("type") != "Feature":
            raise ValueError(f"Malformed feature at index {index}")
        properties = feature.get("properties")
        if not isinstance(properties, dict):
            raise ValueError(f"Feature {index}: properties must be an object")
        fid = properties.get("feature_id", feature.get("id"))
        if not isinstance(fid, (str, int)) or isinstance(fid, bool) or str(fid) in seen:
            raise ValueError(f"Feature {index}: missing or duplicate feature_id")
        seen.add(str(fid))
        data_layer = properties.get("data_layer", default_data_layer)
        if data_layer not in required_layers:
            raise ValueError(f"Feature {fid}: unknown Data Layer {data_layer}")
        bounds = feature_bounds(feature, index)
        if any(bounds[0][axis] < region_bounds[0][axis] or bounds[1][axis] > region_bounds[1][axis] for axis in range(3)):
            raise ValueError(f"Feature {fid}: bounds extend outside the approved region")
        matched = [cid for cid, layer, cbounds in cell_bounds
                   if layer == data_layer and intersects(bounds, cbounds)]
        if not matched:
            raise ValueError(f"Feature {fid}: does not intersect any cell in Data Layer {data_layer}")
        assignments.append({"feature_id": str(fid), "data_layer": data_layer,
                            "bounds_unreal_cm": bounds, "cell_ids": matched})
        if len(matched) > 1:
            crossing.append({"feature_id": str(fid), "cell_ids": matched})
    return {
        "schema_version": 1,
        "region_id": region_id,
        "coordinate_system": COORDINATE_SYSTEM,
        "feature_count": len(assignments),
        "assigned_feature_count": len(assignments),
        "cross_cell_feature_count": len(crossing),
        "assignments": assignments,
        "cross_cell_features": crossing,
        "limitations": [
            "Assignments use axis-aligned 3D bounding-box intersection, not exact geometry clipping.",
            "Features touching a cell boundary are assigned to both adjacent cells.",
            "This index does not create Unreal actors, Data Layers, maps or World Partition packages."
        ]
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("local_geojson", type=Path, help="GeoJSON already converted to local Unreal centimetres")
    parser.add_argument("streaming_plan", type=Path, help="Validated plan containing generated region cells")
    parser.add_argument("output", type=Path)
    parser.add_argument("--region", required=True)
    parser.add_argument("--data-layer", default="Environment")
    args = parser.parse_args()
    raw = args.local_geojson.read_bytes()
    document = json.loads(raw.decode("utf-8"))
    plan = json.loads(args.streaming_plan.read_text(encoding="utf-8"))
    result = build_index(document, plan, args.region, args.data_layer)
    result["source_sha256"] = hashlib.sha256(raw).hexdigest()
    payload = (json.dumps(result, ensure_ascii=False, indent=2) + "\\n").encode("utf-8")
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_bytes(payload)
    print(json.dumps({"status": "FEATURE_CELL_INDEX_READY",
                      "region": args.region,
                      "features": result["feature_count"],
                      "cross_cell_features": result["cross_cell_feature_count"],
                      "source_sha256": result["source_sha256"],
                      "output": str(args.output)}, indent=2))


if __name__ == "__main__":
    main()
