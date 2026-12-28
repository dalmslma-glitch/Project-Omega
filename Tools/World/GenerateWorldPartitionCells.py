#!/usr/bin/env python3
"""Generate deterministic World Partition cell bounds from approved local region bounds."""
import argparse
import copy
import json
import math
from pathlib import Path
from ValidateWorldStreamingPlan import validate, finite_number


def generate_cells(region, cell_size_m, data_layer):
    if not finite_number(cell_size_m) or cell_size_m <= 0:
        raise ValueError("cell_size_m must be a positive finite number")
    bounds = region.get("bounds_unreal_cm")
    origin = region.get("origin_unreal_cm")
    if bounds is None or origin is None:
        raise ValueError("Approved region bounds and origin are required; no coordinates are inferred")
    lo, hi = bounds
    if len(lo) != 3 or len(hi) != 3 or any(not finite_number(v) for v in lo + hi):
        raise ValueError("Region bounds must be finite 3D vectors")
    if any(lo[i] >= hi[i] for i in range(3)):
        raise ValueError("Region bounds min must be below max")
    step = cell_size_m * 100.0
    nx = math.ceil((hi[0] - lo[0]) / step)
    ny = math.ceil((hi[1] - lo[1]) / step)
    cells = []
    for iy in range(ny):
        for ix in range(nx):
            min_x = lo[0] + ix * step
            min_y = lo[1] + iy * step
            max_x = min(min_x + step, hi[0])
            max_y = min(min_y + step, hi[1])
            cells.append({
                "cell_id": f"{region['region_id']}_{ix:03d}_{iy:03d}",
                "data_layer": data_layer,
                "bounds_unreal_cm": [
                    [min_x, min_y, lo[2]],
                    [max_x, max_y, hi[2]]
                ]
            })
    return cells


def build_plan(plan, region_id, data_layer):
    result = copy.deepcopy(plan)
    policy = result["streaming_policy"]
    if data_layer not in policy["data_layers_required"]:
        raise ValueError(f"Unknown Data Layer: {data_layer}")
    matches = [r for r in result["regions"] if r["region_id"] == region_id]
    if len(matches) != 1:
        raise ValueError(f"Expected exactly one region named {region_id}")
    region = matches[0]
    if region.get("cells"):
        raise ValueError("Refusing to overwrite existing cells; clear them explicitly first")
    region["cells"] = generate_cells(region, policy["cell_size_m"], data_layer)
    region["status"] = "SOURCE_READY"
    validate(result)
    return result


def build_plan_all_layers(plan, region_id):
    """Generate a matching grid for every required Data Layer with globally unique IDs."""
    result = copy.deepcopy(plan)
    policy = result["streaming_policy"]
    layers = policy["data_layers_required"]
    if not isinstance(layers, list) or not layers or len(layers) != len(set(layers)):
        raise ValueError("Streaming plan must declare unique required Data Layers")
    matches = [r for r in result["regions"] if r["region_id"] == region_id]
    if len(matches) != 1:
        raise ValueError(f"Expected exactly one region named {region_id}")
    region = matches[0]
    if region.get("cells"):
        raise ValueError("Refusing to overwrite existing cells; clear them explicitly first")
    cells = []
    for layer in layers:
        for cell in generate_cells(region, policy["cell_size_m"], layer):
            cell["cell_id"] = f"{region_id}_{layer.upper()}_{cell['cell_id'].rsplit('_', 2)[-2]}_{cell['cell_id'].rsplit('_', 1)[-1]}"
            cells.append(cell)
    region["cells"] = cells
    region["status"] = "SOURCE_READY"
    validate(result)
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path, help="Plan JSON with approved region bounds and origin")
    parser.add_argument("output", type=Path, help="Output plan JSON")
    parser.add_argument("--region", required=True)
    parser.add_argument("--data-layer", default="Environment")
    parser.add_argument("--all-data-layers", action="store_true",
                        help="Generate the same cell grid for every required Data Layer")
    args = parser.parse_args()
    source = json.loads(args.input.read_text(encoding="utf-8"))
    result = (build_plan_all_layers(source, args.region) if args.all_data_layers
              else build_plan(source, args.region, args.data_layer))
    args.output.write_text(json.dumps(result, indent=2) + "\\n", encoding="utf-8")
    cells = next(r for r in result["regions"] if r["region_id"] == args.region)["cells"]
    print(json.dumps({"region": args.region, "cells": len(cells),
                      "data_layers": sorted({cell["data_layer"] for cell in cells}),
                      "output": str(args.output)}, indent=2))


if __name__ == "__main__":
    main()
