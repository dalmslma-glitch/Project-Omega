#!/usr/bin/env python3
"""Static validator for the fictional OMEGA urban greybox layout."""
import json
import sys
from pathlib import Path

def validate(path):
    data = json.loads(Path(path).read_text(encoding="utf-8"))
    errors = []
    if data.get("status") != "PROCEDURAL_GREYBOX_LAYOUT_NOT_REAL_CITY_DATA":
        errors.append("layout must remain explicitly marked fictional greybox")
    bounds = data.get("bounds_m", {})
    lo, hi = bounds.get("min", []), bounds.get("max", [])
    if len(lo) != 3 or len(hi) != 3 or any(a >= b for a, b in zip(lo, hi)):
        errors.append("invalid 3D bounds")
    grid = data.get("grid", {})
    centers = grid.get("block_centers_m", [])
    roads = grid.get("arterial_positions_m", [])
    if len(centers) != 4 or len(roads) != 5:
        errors.append("expected four block centers and five arterial coordinates")
    if sorted(roads) != roads:
        errors.append("arterial coordinates must be ordered")
    if grid.get("arterial_width_m", 0) <= grid.get("local_road_width_m", 0):
        errors.append("arterials must be wider than local roads")
    pois = data.get("points_of_interest", [])
    ids = [p.get("id") for p in pois]
    if len(ids) != len(set(ids)) or not ids:
        errors.append("POI IDs must be non-empty and unique")
    for poi in pois:
        pos = poi.get("position_m", [])
        if len(pos) != 3 or any(not isinstance(v, (int, float)) for v in pos):
            errors.append("invalid position for POI %s" % poi.get("id"))
            continue
        if not (lo[0] <= pos[0] <= hi[0] and lo[1] <= pos[1] <= hi[1]):
            errors.append("POI outside horizontal bounds: %s" % poi.get("id"))
    provenance = data.get("provenance", {})
    if provenance.get("real_world_gis") is not False:
        errors.append("fictional greybox must not claim real-world GIS")
    if errors:
        for error in errors:
            print("FAIL:", error)
        return 1
    print("PASS: bounds, grid, roads, POI uniqueness/coordinates and fictional provenance")
    print("POIs:", len(pois), "| buildings planned by generator: 64")
    return 0

if __name__ == "__main__":
    sys.exit(validate(sys.argv[1] if len(sys.argv) > 1 else "Config/OmegaUrbanGreyboxLayout.json"))
