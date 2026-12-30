#!/usr/bin/env python3
"""Static validator for the fictional OMEGA urban layout and its Unreal generator."""
import json
import sys
from pathlib import Path

REQUIRED_BUILDING_MESHES = [
    "Residential_ThreeStorey_WindowOpeningsFixed",
    "Apartment_FourStorey_WindowOpeningsFixed",
    "MarketShopfront_WindowOpeningsFixed",
    "IndustrialWarehouse_FrontOpeningsFixed",
    "Vehicle_Service_Garage_OpeningsFixed",
    "Clinic_TwoStorey_WindowOpeningsFixed",
    "Public_School_Block_FacadeOpeningsFixed",
    "MilitaryCheckpoint_GuardPassageOpen",
]
REQUIRED_CITY_PROPS = [
    "Streetlight_Modular",
    "TrafficSignal_Modular",
    "JerseyBarrier_Modular",
    "StreetBollard_Modular",
    "SecurityFence_Module",
]

def validate(path):
    layout_path = Path(path)
    data = json.loads(layout_path.read_text(encoding="utf-8"))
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

    repository_root = Path(__file__).resolve().parents[2]
    generator_path = repository_root / "Tools" / "Unreal" / "GenerateOmegaUrbanGreybox.py"
    if not generator_path.is_file():
        errors.append("urban Unreal generator source is missing")
    else:
        generator = generator_path.read_text(encoding="utf-8")
        if "spawn_building_mesh" not in generator or "nearest_district_style" not in generator:
            errors.append("urban generator must place district-specific imported building meshes")
        if "BUILDING_ASSETS" not in generator:
            errors.append("urban generator is missing its building asset mapping")
        for mesh_name in REQUIRED_BUILDING_MESHES:
            if mesh_name not in generator:
                errors.append("urban generator missing building mesh mapping: " + mesh_name)
        if "spawn_cube(cube, \"Building_" in generator:
            errors.append("building placements must not fall back to cube masses")
        if "Refusing to overwrite existing level" not in generator:
            errors.append("urban generator must protect an existing level from overwrite")
        if "Checkpoint_GuardRooms_Corrected" not in generator or "MilitaryCheckpoint_GuardPassageOpen.MilitaryCheckpoint_GuardPassageOpen" not in generator:
            errors.append("urban generator must place the corrected two-room checkpoint mesh")
        if "spawn_prop_mesh" not in generator:
            errors.append("urban generator must place imported street infrastructure props")
        for prop_name in REQUIRED_CITY_PROPS:
            if prop_name not in generator:
                errors.append("urban generator missing city prop mapping: " + prop_name)
        if "Checkpoint_Fence_Rear_" not in generator or "Checkpoint_Fence_Side_" not in generator:
            errors.append("urban generator must assemble a fenced checkpoint with side returns")
        if "checkpoint_fence_panels" not in generator:
            errors.append("urban generator must report checkpoint fence panel count")

    generation = data.get("generation", {})
    buildings_per_block = generation.get("buildings_per_block", 0)
    if not isinstance(buildings_per_block, int) or buildings_per_block <= 0:
        errors.append("buildings_per_block must be a positive integer")
    expected_buildings = len(centers) * len(centers) * buildings_per_block if centers else 0

    importer_path = repository_root / "Tools" / "Unreal" / "ImportOmegaProceduralCityMeshes.py"
    if importer_path.is_file():
        importer = importer_path.read_text(encoding="utf-8")
        for mesh_name in REQUIRED_BUILDING_MESHES:
            if mesh_name + ".obj" not in importer:
                errors.append("OBJ importer does not include corrected/building source: " + mesh_name)
        for prop_name in REQUIRED_CITY_PROPS:
            if prop_name + ".obj" not in importer:
                errors.append("OBJ importer does not include required city prop source: " + prop_name)
    else:
        errors.append("procedural city OBJ importer is missing")

    expected_styles = {"residential", "commercial", "industrial", "civic"}
    actual_styles = {d.get("building_style") for d in data.get("districts", [])}
    if actual_styles != expected_styles:
        errors.append("district style coverage mismatch: expected all four city districts")
    if len(pois) != 7:
        errors.append("urban prototype must define exactly seven mission/player POI anchors")
    if buildings_per_block != 4 or len(centers) != 4:
        errors.append("urban prototype must plan 64 imported building placements")
    if data.get("provenance", {}).get("external_building_geometry") is not False:
        errors.append("fictional layout must not claim external real-world building geometry")

    if errors:
        for error in errors:
            print("FAIL:", error)
        return 1
    print("PASS: bounds, grid, roads, POI uniqueness/coordinates, fictional provenance and imported building-mesh mapping")
    print("POIs:", len(pois), "| imported building placements planned:", expected_buildings)
    print("District styles:", ", ".join(sorted({d.get("building_style", "unknown") for d in data.get("districts", [])})))
    print("PASS: imported street-prop mapping for streetlights, traffic signals, bollards and checkpoint barriers")
    print("PASS: modular security fence checkpoint with a central vehicle opening")
    return 0

if __name__ == "__main__":
    sys.exit(validate(sys.argv[1] if len(sys.argv) > 1 else "Config/OmegaUrbanGreyboxLayout.json"))
