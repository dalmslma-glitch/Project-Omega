#!/usr/bin/env python3
"""Validate a sourced city GIS intake package before any Unreal import."""
import argparse
import datetime as dt
import hashlib
import json
import math
from pathlib import Path

SUPPORTED_CRS = {"OGC:CRS84", "EPSG:4326"}
GEOMETRY_TYPES = {"Point", "MultiPoint", "LineString", "MultiLineString", "Polygon", "MultiPolygon"}
REQUIRED_SOURCE = ("source_id", "provider", "dataset", "license", "attribution", "source_date")
REQUIRED_CITY_LAYERS = {
    "terrain_elevation", "hydrology_coastline", "road_network", "districts_land_use",
    "building_footprints", "public_facilities", "transport_hubs", "shops_services",
    "vegetation_environment", "ambient_population_traffic", "navigation_collision",
}


def non_placeholder(value):
    if not isinstance(value, str) or not value.strip():
        return False
    lowered = value.strip().lower()
    return not any(token in lowered for token in ("required_", "replace_with_", "yyyy-mm-dd", "example.invalid"))


def validate_position(position, label):
    if not isinstance(position, list) or len(position) < 2:
        raise ValueError(f"{label}: coordinate must contain longitude and latitude")
    lon, lat = position[:2]
    if (not isinstance(lon, (int, float)) or isinstance(lon, bool)
            or not isinstance(lat, (int, float)) or isinstance(lat, bool)
            or not math.isfinite(lon) or not math.isfinite(lat)):
        raise ValueError(f"{label}: coordinate values must be finite numbers")
    if not -180 <= lon <= 180 or not -90 <= lat <= 90:
        raise ValueError(f"{label}: WGS84 coordinate is out of range")


def validate_geometry(geometry, allowed, label):
    if not isinstance(geometry, dict):
        raise ValueError(f"{label}: missing geometry")
    kind = geometry.get("type")
    if kind not in GEOMETRY_TYPES or kind not in allowed:
        raise ValueError(f"{label}: unsupported or disallowed geometry type {kind}")
    coords = geometry.get("coordinates")

    def walk(value, depth):
        if depth == 0:
            validate_position(value, label)
            return
        if not isinstance(value, list) or not value:
            raise ValueError(f"{label}: empty or malformed coordinate array")
        for child in value:
            walk(child, depth - 1)

    depth = {"Point": 0, "MultiPoint": 1, "LineString": 1,
             "MultiLineString": 2, "Polygon": 2, "MultiPolygon": 3}[kind]
    walk(coords, depth)
    if kind in {"LineString", "MultiLineString"}:
        lines = [coords] if kind == "LineString" else coords
        if any(len(line) < 2 for line in lines):
            raise ValueError(f"{label}: each line must have at least two positions")
    if kind in {"Polygon", "MultiPolygon"}:
        polygons = [coords] if kind == "Polygon" else coords
        for polygon in polygons:
            if not polygon or any(len(ring) < 4 or ring[0][:2] != ring[-1][:2] for ring in polygon):
                raise ValueError(f"{label}: polygon rings must be closed and contain at least four positions")


def validate_package(package_path):
    package_path = Path(package_path).resolve()
    root = package_path.parent
    package = json.loads(package_path.read_text(encoding="utf-8"))
    if package.get("schema_version") != 1:
        raise ValueError("Unsupported GIS package schema_version")
    if package.get("horizontal_crs") not in SUPPORTED_CRS:
        raise ValueError("Only OGC:CRS84 or EPSG:4326 is supported by this intake validator")
    if package.get("coordinate_order") != "longitude, latitude":
        raise ValueError("Coordinate order must be longitude, latitude")
    status = package.get("status")
    if status not in {"TEMPLATE_NOT_SOURCE_READY", "SOURCE_READY", "VALIDATED_FOR_IMPORT"}:
        raise ValueError(f"Unsupported package status: {status}")

    source = package.get("source") or {}
    if status != "TEMPLATE_NOT_SOURCE_READY":
        missing = [field for field in REQUIRED_SOURCE if not non_placeholder(source.get(field))]
        if not non_placeholder(source.get("source_url")):
            missing.append("source_url")
        if missing:
            raise ValueError("Missing or placeholder provenance fields: " + ", ".join(missing))
        try:
            dt.date.fromisoformat(source["source_date"])
        except (TypeError, ValueError):
            raise ValueError("source_date must be an ISO YYYY-MM-DD date")

    layers = package.get("layers")
    if not isinstance(layers, list) or not layers:
        raise ValueError("Package must define at least one layer")
    ids, resolved_paths = set(), set()
    validated = 0
    for layer in layers:
        if not isinstance(layer, dict):
            raise ValueError("Each layer entry must be an object")
        layer_id = layer.get("id")
        if not isinstance(layer_id, str) or not layer_id or layer_id in ids:
            raise ValueError(f"Missing or duplicate layer id: {layer_id}")
        ids.add(layer_id)
        relative = Path(layer.get("path", ""))
        if relative.is_absolute() or ".." in relative.parts:
            raise ValueError(f"{layer_id}: layer path must remain inside package directory")
        layer_path = (root / relative).resolve()
        if root not in layer_path.parents:
            raise ValueError(f"{layer_id}: layer path escapes package directory")
        if layer_path in resolved_paths:
            raise ValueError(f"Duplicate layer file: {relative}")
        resolved_paths.add(layer_path)
        if not layer_path.is_file():
            if status == "TEMPLATE_NOT_SOURCE_READY":
                continue
            raise ValueError(f"{layer_id}: missing GeoJSON file {relative}")

        raw = layer_path.read_bytes()
        expected_hash = layer.get("sha256")
        if status != "TEMPLATE_NOT_SOURCE_READY" and not expected_hash:
            raise ValueError(f"{layer_id}: SOURCE_READY packages require a sha256 file fingerprint")
        if expected_hash:
            if not isinstance(expected_hash, str) or len(expected_hash) != 64:
                raise ValueError(f"{layer_id}: sha256 must be a 64-character hex digest")
            try:
                int(expected_hash, 16)
            except ValueError:
                raise ValueError(f"{layer_id}: sha256 must be hexadecimal")
            if hashlib.sha256(raw).hexdigest().lower() != expected_hash.lower():
                raise ValueError(f"{layer_id}: SHA-256 fingerprint mismatch")

        document = json.loads(raw.decode("utf-8"))
        if document.get("type") != "FeatureCollection" or not isinstance(document.get("features"), list) or not document["features"]:
            raise ValueError(f"{layer_id}: expected non-empty GeoJSON FeatureCollection")
        declared_crs = document.get("name")
        if declared_crs and declared_crs not in SUPPORTED_CRS:
            raise ValueError(f"{layer_id}: unsupported GeoJSON named CRS {declared_crs}")
        allowed = set(layer.get("geometry_types", []))
        feature_ids = set()
        for index, feature in enumerate(document["features"]):
            label = f"{layer_id} feature {index}"
            if not isinstance(feature, dict) or feature.get("type") != "Feature":
                raise ValueError(f"{label}: invalid GeoJSON feature")
            properties = feature.get("properties") or {}
            if not isinstance(properties, dict):
                raise ValueError(f"{label}: feature properties must be an object")
            feature_id = properties.get("feature_id", feature.get("id"))
            if not isinstance(feature_id, (str, int)) or isinstance(feature_id, bool) or str(feature_id) in feature_ids:
                raise ValueError(f"{label}: missing or duplicate feature_id")
            feature_ids.add(str(feature_id))
            if properties.get("source_id") != source["source_id"]:
                raise ValueError(f"{label}: feature source_id does not match package provenance")
            validate_geometry(feature.get("geometry"), allowed, label)
            validated += 1

    if status != "TEMPLATE_NOT_SOURCE_READY":
        missing_layers = sorted(REQUIRED_CITY_LAYERS - ids)
        if missing_layers:
            raise ValueError("Missing required city layers: " + ", ".join(missing_layers))
    if status == "VALIDATED_FOR_IMPORT" and validated == 0:
        raise ValueError("Cannot mark an empty GIS package VALIDATED_FOR_IMPORT")
    return len(layers), validated


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package_manifest", type=Path)
    args = parser.parse_args()
    layers, features = validate_package(args.package_manifest)
    print(f"PASS: GIS package structure valid ({layers} layers, {features} features checked).")
    print("NOTE: coordinate accuracy, topology, licensing validity and Unreal import still require separate review.")


if __name__ == "__main__":
    main()
