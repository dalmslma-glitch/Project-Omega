#!/usr/bin/env python3
"""Validate PROJECT OMEGA's World Partition staging plan without inventing world geometry."""
import argparse
import json
import math
import re
from pathlib import Path

ID = re.compile(r"^[A-Z0-9_]+$")
STATUSES = {"PLANNED", "SOURCE_READY", "BLOCKOUT", "PLAYABLE", "APPROVED"}
REQUIRED_GATES = (
    "licensed_geometry", "origin_transform_verified", "cell_boundary_seam_test",
    "stream_in_out_test", "hlod_visual_test", "android_memory_profile", "android_device_qa",
)

def finite_number(value):
    return isinstance(value, (int, float)) and not isinstance(value, bool) and math.isfinite(value)

def vector(value, label):
    if not isinstance(value, list) or len(value) != 3 or not all(finite_number(v) for v in value):
        raise ValueError(f"{label} must contain exactly three finite numbers")
    return value

def validate(doc):
    if not isinstance(doc, dict) or doc.get("schema_version") != 1:
        raise ValueError("Unsupported or malformed streaming plan")
    if doc.get("engine") != "Unreal Engine 5.6" or doc.get("coordinate_units") != "centimeters":
        raise ValueError("Engine or coordinate unit contract mismatch")
    policy = doc.get("streaming_policy")
    if not isinstance(policy, dict) or policy.get("system") != "World Partition":
        raise ValueError("World Partition policy is required")
    if policy.get("runtime_grid") != "Omega_Runtime":
        raise ValueError("Unexpected runtime grid")
    for key in ("cell_size_m", "loading_range_m"):
        if not finite_number(policy.get(key)) or policy[key] <= 0:
            raise ValueError(f"{key} must be a positive finite number")
    if policy["loading_range_m"] < policy["cell_size_m"]:
        raise ValueError("Loading range must be at least one cell")
    if policy.get("hlod_required") is not True:
        raise ValueError("HLOD must be required")
    layers = policy.get("data_layers_required")
    if not isinstance(layers, list) or not layers or any(not isinstance(x, str) or not x.strip() for x in layers) or len(set(layers)) != len(layers):
        raise ValueError("Required Data Layers must be non-empty, unique strings")
    for budget in ("mobile_memory_budget_mb", "mobile_texture_pool_budget_mb"):
        value = policy.get(budget)
        if value is not None and (not finite_number(value) or value <= 0):
            raise ValueError(f"{budget} must be null until measured or a positive number")
    regions = doc.get("regions")
    if not isinstance(regions, list) or not regions:
        raise ValueError("At least one region template is required")
    seen_regions = set()
    for region in regions:
        if not isinstance(region, dict) or not isinstance(region.get("region_id"), str) or not ID.fullmatch(region["region_id"]):
            raise ValueError("Each region needs a valid region_id")
        rid = region["region_id"]
        if rid in seen_regions:
            raise ValueError(f"Duplicate region_id: {rid}")
        seen_regions.add(rid)
        if region.get("status") not in STATUSES:
            raise ValueError(f"Invalid region status: {rid}")
        if region.get("source_manifest_ref") != "Config/WorldRegionManifest.json":
            raise ValueError(f"Unexpected source manifest reference: {rid}")
        bounds, origin, cells = region.get("bounds_unreal_cm"), region.get("origin_unreal_cm"), region.get("cells")
        if (bounds is None) != (origin is None):
            raise ValueError(f"Bounds and origin must both be null or both be supplied: {rid}")
        if bounds is not None:
            if not isinstance(bounds, list) or len(bounds) != 2:
                raise ValueError(f"Bounds must be [min,max] vectors: {rid}")
            lo, hi = vector(bounds[0], f"{rid}.bounds.min"), vector(bounds[1], f"{rid}.bounds.max")
            if any(lo[i] >= hi[i] for i in range(3)):
                raise ValueError(f"Bounds min must be below max: {rid}")
            vector(origin, f"{rid}.origin")
        if not isinstance(cells, list):
            raise ValueError(f"Cells must be an array: {rid}")
        cell_ids = set()
        for cell in cells:
            if not isinstance(cell, dict) or not isinstance(cell.get("cell_id"), str) or not ID.fullmatch(cell["cell_id"]):
                raise ValueError(f"Invalid cell in {rid}")
            cid = cell["cell_id"]
            if cid in cell_ids:
                raise ValueError(f"Duplicate cell_id in {rid}: {cid}")
            cell_ids.add(cid)
            if cell.get("data_layer") not in layers:
                raise ValueError(f"Unknown Data Layer for {rid}/{cid}")
            if cell.get("bounds_unreal_cm") is None:
                raise ValueError(f"Cell bounds are required for authored cells: {rid}/{cid}")
            cb = cell["bounds_unreal_cm"]
            if not isinstance(cb, list) or len(cb) != 2:
                raise ValueError(f"Cell bounds must be [min,max]: {rid}/{cid}")
            clo, chi = vector(cb[0], "cell min"), vector(cb[1], "cell max")
            if any(clo[i] >= chi[i] for i in range(3)):
                raise ValueError(f"Cell bounds min must be below max: {rid}/{cid}")
            if bounds is None:
                raise ValueError(f"Authored cells require region bounds and origin: {rid}/{cid}")
            if any(clo[i] < lo[i] or chi[i] > hi[i] for i in range(3)):
                raise ValueError(f"Cell extends outside region bounds: {rid}/{cid}")
    gates = doc.get("acceptance_gates")
    if not isinstance(gates, dict) or any(gates.get(k) is not True for k in REQUIRED_GATES):
        raise ValueError("All production acceptance gates must remain enabled")
    return {"regions": len(regions), "authored_cells": sum(len(r["cells"]) for r in regions), "status": "VALID_TEMPLATE_OR_PLAN"}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("manifest", nargs="?", type=Path, default=Path("Config/WorldStreamingPlan.template.json"))
    args = parser.parse_args()
    result = validate(json.loads(args.manifest.read_text(encoding="utf-8")))
    print(json.dumps(result, indent=2))
if __name__ == "__main__":
    main()
