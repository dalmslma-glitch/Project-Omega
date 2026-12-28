#!/usr/bin/env python3
"""Validate PROJECT OMEGA's geospatial region and transport manifest.

This checks data integrity and provenance completeness, not geographic accuracy,
Unreal geometry, runtime streaming, or Android behavior.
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
assert units.get("duration") == "minutes"

coordinate_reference = data.get("coordinate_reference", {})
assert coordinate_reference.get("horizontal_crs") == "EPSG:4326"
assert coordinate_reference.get("coordinate_order") == "longitude, latitude"
assert coordinate_reference.get("bounds_order") == "west, south, east, north"
policy = data.get("data_policy", {})
for key in ("source_required", "license_required", "attribution_required", "source_date_required"):
    assert policy.get(key) is True, f"Data policy must require {key}"
assert policy.get("unverified_geometry_allowed") is False

layers = data.get("region_content_layers", [])
layer_ids = [item["id"] for item in layers]
assert len(layer_ids) >= 10, "World/city content layer coverage is incomplete"
assert len(layer_ids) == len(set(layer_ids)), "Duplicate content layer IDs"
required_layers = {item["id"] for item in layers if item["required"]}

def validate_coordinate(value, label):
    assert isinstance(value, list) and len(value) == 2, f"Invalid coordinate: {label}"
    lon, lat = value
    assert -180 <= lon <= 180, f"Longitude out of range: {label}"
    assert -90 <= lat <= 90, f"Latitude out of range: {label}"

def validate_source(source, label):
    for field in ("source_id", "provider", "dataset", "license", "attribution", "source_date"):
        assert isinstance(source.get(field), str) and source[field].strip(), (
            f"Missing {field} in source record {label}"
        )

regions = data.get("regions", [])
facilities = data.get("facilities", [])
routes = data.get("routes", [])
region_ids = [item["id"] for item in regions]
facility_ids = [item["id"] for item in facilities]
assert len(region_ids) == len(set(region_ids)), "Duplicate region IDs"
assert len(facility_ids) == len(set(facility_ids)), "Duplicate facility IDs"
region_set = set(region_ids)
facility_set = set(facility_ids)
known_source_ids = set()

for region in regions:
    assert region.get("status") in {"PLANNED", "SOURCE_READY", "BLOCKOUT", "PLAYABLE", "APPROVED"}
    center = region.get("center_wgs84")
    bounds = region.get("bounds_wgs84")
    origin = region.get("unreal_origin_cm")
    source_records = region.get("source_records", [])
    for source in source_records:
        validate_source(source, region["id"])
        assert source["source_id"] not in known_source_ids, f"Duplicate source ID: {source['source_id']}"
        known_source_ids.add(source["source_id"])
    if center is not None:
        validate_coordinate(center, region["id"] + " center")
        assert source_records, f"Coordinates lack provenance: {region['id']}"
    if bounds is not None:
        assert len(bounds) == 4, f"Invalid bounds: {region['id']}"
        west, south, east, north = bounds
        assert -180 <= west <= 180 and -180 <= east <= 180
        assert -90 <= south <= 90 and -90 <= north <= 90 and south <= north
        assert west <= east, f"Antimeridian-crossing bounds must be split: {region['id']}"
        assert source_records, f"Bounds lack provenance: {region['id']}"
    if origin is not None:
        assert len(origin) == 3 and all(isinstance(v, (int, float)) for v in origin)
        assert center is not None, f"Unreal origin requires sourced geographic center: {region['id']}"
    if region["status"] != "PLANNED":
        assert center is not None and bounds is not None and origin is not None
        assert source_records, f"Non-planned region needs source records: {region['id']}"
    layer_status = region.get("content_layer_status", {})
    unknown_layers = set(layer_status) - set(layer_ids)
    assert not unknown_layers, f"Unknown content layers in {region['id']}: {sorted(unknown_layers)}"
    if region["status"] in {"PLAYABLE", "APPROVED"}:
        missing_layers = required_layers - set(layer_status)
        assert not missing_layers, f"Missing required layer status in {region['id']}: {sorted(missing_layers)}"
        incomplete = [key for key in required_layers if layer_status.get(key) != "APPROVED"]
        assert not incomplete, f"Required layers not approved in {region['id']}: {sorted(incomplete)}"
    for facility_id in region.get("facilities", []):
        assert facility_id in facility_set, f"Unknown facility {facility_id} in {region['id']}"

for facility in facilities:
    assert facility["region_id"] in region_set, f"Unknown region for {facility['id']}"
    coordinate = facility.get("coordinate_wgs84")
    source_records = facility.get("source_records", [])
    for source in source_records:
        validate_source(source, facility["id"])
        assert source["source_id"] not in known_source_ids, f"Duplicate source ID: {source['source_id']}"
        known_source_ids.add(source["source_id"])
    if coordinate is not None:
        validate_coordinate(coordinate, facility["id"])
        assert source_records, f"Facility coordinate lacks provenance: {facility['id']}"
    if facility.get("status") in {"SOURCE_READY", "BLOCKOUT", "PLAYABLE", "APPROVED"}:
        assert coordinate is not None and source_records, f"Facility needs sourced coordinates: {facility['id']}"

route_ids = [route["id"] for route in routes]
assert len(route_ids) == len(set(route_ids)), "Duplicate route IDs"
for route in routes:
    assert route.get("status") in {"PLANNED", "SOURCE_READY", "MEASURED", "PLAYABLE", "APPROVED"}
    if route["mode"] == "air_transport_gameplay":
        assert route["origin_facility_id"] in facility_set
        assert route["destination_facility_id"] in facility_set
    elif route["mode"] == "road_network":
        assert route["origin_region_id"] in region_set
        assert route["destination_region_id"] in region_set
        assert all(item in region_set for item in route.get("via_region_ids", []))
    else:
        raise AssertionError(f"Unknown route mode: {route['mode']}")
    assert route.get("allowed_vehicle_families"), f"Missing vehicle families: {route['id']}"
    assert route.get("travel_modes"), f"Missing travel modes: {route['id']}"
    distance = route.get("distance_km")
    duration = route.get("estimated_duration_minutes")
    assert distance is None or (isinstance(distance, (int, float)) and distance > 0), (
        f"Invalid distance for {route['id']}"
    )
    assert duration is None or (isinstance(duration, (int, float)) and duration > 0), (
        f"Invalid duration for {route['id']}"
    )
    if route["status"] in {"MEASURED", "PLAYABLE", "APPROVED"}:
        assert distance is not None, f"Measured route has no distance: {route['id']}"
        assert route.get("route_geometry_source"), f"Measured route has no geometry source: {route['id']}"
    if route["status"] in {"PLAYABLE", "APPROVED"}:
        assert duration is not None, f"Playable route has no travel-time estimate: {route['id']}"

print(
    f"World manifest integrity passed: {len(regions)} regions, "
    f"{len(facilities)} facilities, {len(routes)} routes, {len(layers)} content layers. "
    "Unmeasured coordinates/distances remain explicitly unset."
)
print("This is a structural/provenance check, not GIS accuracy validation or Unreal runtime QA.")
