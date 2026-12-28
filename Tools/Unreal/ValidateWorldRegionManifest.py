#!/usr/bin/env python3
"""Validate PROJECT OMEGA's geospatial region and transport manifest.

This checks data integrity only. It does not verify real-world geometry or build Unreal maps.
"""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PATH = ROOT / "Config/WorldRegionManifest.json"
data = json.loads(PATH.read_text(encoding="utf-8"))

assert data.get("schema_version") == 1
units = data.get("units", {})
assert units.get("geographic") == "degrees"
assert units.get("unreal") == "centimeters"
assert units.get("distance") == "kilometers"

regions = data.get("regions", [])
facilities = data.get("facilities", [])
routes = data.get("routes", [])
region_ids = [item["id"] for item in regions]
facility_ids = [item["id"] for item in facilities]
assert len(region_ids) == len(set(region_ids)), "Duplicate region IDs"
assert len(facility_ids) == len(set(facility_ids)), "Duplicate facility IDs"
region_set = set(region_ids)
facility_set = set(facility_ids)

for region in regions:
    assert region.get("status") in {"PLANNED", "SOURCE_READY", "BLOCKOUT", "PLAYABLE", "APPROVED"}
    assert region.get("center_wgs84") is None or len(region["center_wgs84"]) == 2
    assert region.get("bounds_wgs84") is None or len(region["bounds_wgs84"]) == 4
    assert region.get("unreal_origin_cm") is None or len(region["unreal_origin_cm"]) == 3
    for facility_id in region.get("facilities", []):
        assert facility_id in facility_set, f"Unknown facility {facility_id} in {region['id']}"

for facility in facilities:
    assert facility["region_id"] in region_set, f"Unknown region for {facility['id']}"
    assert facility.get("coordinate_wgs84") is None or len(facility["coordinate_wgs84"]) == 2

route_ids = [route["id"] for route in routes]
assert len(route_ids) == len(set(route_ids)), "Duplicate route IDs"
for route in routes:
    if route["mode"] == "air_transport_gameplay":
        assert route["origin_facility_id"] in facility_set
        assert route["destination_facility_id"] in facility_set
        assert route.get("travel_modes"), f"Missing travel modes: {route['id']}"
    elif route["mode"] == "road_network":
        assert route["origin_region_id"] in region_set
        assert route["destination_region_id"] in region_set
        assert all(item in region_set for item in route.get("via_region_ids", []))
    else:
        raise AssertionError(f"Unknown route mode: {route['mode']}")
    # Unknown distance/time must stay null until sourced and measured.
    for field in ("distance_km", "estimated_duration_minutes"):
        value = route.get(field)
        assert value is None or (isinstance(value, (int, float)) and value > 0), (
            f"Invalid {field} for {route['id']}"
        )
    if route.get("status") == "PLANNED":
        assert route.get("route_geometry_source") is None or route["route_geometry_source"]

print(
    f"World manifest integrity passed: {len(regions)} regions, "
    f"{len(facilities)} facilities, {len(routes)} routes. "
    "Unmeasured coordinates/distances remain explicitly unset."
)
print("This is a structural data check, not GIS accuracy validation or Unreal runtime QA.")
