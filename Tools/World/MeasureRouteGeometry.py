#!/usr/bin/env python3
"""Measure sourced GeoJSON route geometry using WGS84 geodesic segment lengths.

This utility does not discover routes or invent geometry. Input must be a
licensed, attributed GeoJSON FeatureCollection with explicit route provenance.
"""
import argparse
import hashlib
import json
import math
from pathlib import Path

EARTH_MEAN_RADIUS_KM = 6371.0088

def haversine_km(a, b):
    """Return great-circle distance between [longitude, latitude] points."""
    lon1, lat1 = map(math.radians, a)
    lon2, lat2 = map(math.radians, b)
    dlon = lon2 - lon1
    dlat = lat2 - lat1
    h = math.sin(dlat / 2) ** 2 + math.cos(lat1) * math.cos(lat2) * math.sin(dlon / 2) ** 2
    return 2 * EARTH_MEAN_RADIUS_KM * math.asin(min(1.0, math.sqrt(h)))

def validate_position(position):
    if not isinstance(position, list) or len(position) < 2:
        raise ValueError("Each GeoJSON position must contain longitude and latitude")
    lon, lat = position[:2]
    if not isinstance(lon, (int, float)) or not isinstance(lat, (int, float)):
        raise ValueError("Longitude and latitude must be numeric")
    if not -180 <= lon <= 180 or not -90 <= lat <= 90:
        raise ValueError(f"Out-of-range WGS84 coordinate: {position}")
    return [float(lon), float(lat)]

def line_length_km(coordinates):
    points = [validate_position(p) for p in coordinates]
    if len(points) < 2:
        raise ValueError("A route line must contain at least two positions")
    return sum(haversine_km(points[i - 1], points[i]) for i in range(1, len(points)))

def geometry_length_km(geometry):
    if not isinstance(geometry, dict):
        raise ValueError("Missing GeoJSON geometry")
    kind = geometry.get("type")
    coordinates = geometry.get("coordinates")
    if kind == "LineString":
        return line_length_km(coordinates)
    if kind == "MultiLineString":
        if not isinstance(coordinates, list) or not coordinates:
            raise ValueError("MultiLineString must contain at least one line")
        return sum(line_length_km(line) for line in coordinates)
    raise ValueError(f"Unsupported route geometry type: {kind}")

def validate_provenance(properties, route_id):
    required = ("route_id", "source_id", "provider", "dataset", "license", "attribution", "source_date")
    missing = [key for key in required if not isinstance(properties.get(key), str) or not properties[key].strip()]
    if missing:
        raise ValueError(f"{route_id}: missing provenance fields: {', '.join(missing)}")
    if properties["route_id"] != route_id:
        raise ValueError(f"Feature route_id does not match requested route {route_id}")

def measure_feature_collection(document):
    if document.get("type") != "FeatureCollection":
        raise ValueError("Input must be a GeoJSON FeatureCollection")
    features = document.get("features")
    if not isinstance(features, list) or not features:
        raise ValueError("FeatureCollection contains no route features")
    measured = []
    seen = set()
    for feature in features:
        properties = feature.get("properties") or {}
        route_id = properties.get("route_id")
        if not isinstance(route_id, str) or not route_id:
            raise ValueError("Every route feature must have a route_id")
        if route_id in seen:
            raise ValueError(f"Duplicate route feature: {route_id}")
        seen.add(route_id)
        validate_provenance(properties, route_id)
        geometry = feature.get("geometry")
        length = geometry_length_km(geometry)
        geometry_bytes = json.dumps(geometry, sort_keys=True, separators=(",", ":")).encode("utf-8")
        measured.append({
            "route_id": route_id,
            "distance_km": round(length, 3),
            "geometry_sha256": hashlib.sha256(geometry_bytes).hexdigest(),
            "source": {key: properties[key] for key in ("source_id", "provider", "dataset", "license", "attribution", "source_date")}
        })
    return measured

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("geojson", type=Path)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    document = json.loads(args.geojson.read_text(encoding="utf-8"))
    result = {"measurement_method": "WGS84 spherical haversine sum over supplied geometry segments", "routes": measure_feature_collection(document)}
    rendered = json.dumps(result, ensure_ascii=False, indent=2) + "\n"
    if args.output:
        args.output.write_text(rendered, encoding="utf-8")
    else:
        print(rendered)

if __name__ == "__main__":
    main()
