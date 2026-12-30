#!/usr/bin/env python3
"""Validate the MarketShopfront front facade apertures and retained glazing/door."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/MarketShopfront_WindowOpeningsFixed.obj"
WALL_PLANES = (-400.0, -370.0)
GLAZING_POINTS = [(-230.0, 180.0), (260.0, 180.0), (260.0, 440.0)]
DOOR_POINT = (0.0, 110.0)


def parse_obj(path):
    vertices = [None]
    faces = []
    material = ""
    for raw in path.read_text(encoding="utf-8").splitlines():
        line = raw.strip()
        if line.startswith("v "):
            vertices.append(tuple(map(float, line.split()[1:4])))
        elif line.startswith("usemtl "):
            material = line.split(None, 1)[1]
        elif line.startswith("f "):
            ids = [int(t.split("/")[0]) for t in line.split()[1:]]
            faces.append((material, [vertices[i] for i in ids]))
    return faces


def point_in_face(material_wanted, face, x, z, y_min, y_max):
    material, points = face
    if material != material_wanted or not points:
        return False
    ys = [p[1] for p in points]
    if max(ys) < y_min - 0.01 or min(ys) > y_max + 0.01:
        return False
    return (min(p[0] for p in points) - 0.01 <= x <= max(p[0] for p in points) + 0.01
            and min(p[2] for p in points) - 0.01 <= z <= max(p[2] for p in points) + 0.01)


def plaster_covers(face, x, z, y):
    material, points = face
    if material != "Plaster" or not points:
        return False
    if any(abs(p[1] - y) > 0.01 for p in points):
        return False
    return (min(p[0] for p in points) - 0.01 <= x <= max(p[0] for p in points) + 0.01
            and min(p[2] for p in points) - 0.01 <= z <= max(p[2] for p in points) + 0.01)


def main():
    if not MESH.is_file():
        print(f"FAIL: missing mesh: {MESH}")
        return 1
    faces = parse_obj(MESH)
    errors = []
    for x, z in GLAZING_POINTS:
        if not any(point_in_face("Glass", f, x, z, -412.0, -398.0) for f in faces):
            errors.append(f"Glazing missing at x={x:g}, z={z:g}")
        for y in WALL_PLANES:
            if any(plaster_covers(f, x, z, y) for f in faces):
                errors.append(f"Facade blocks glazing at x={x:g}, z={z:g}, y={y:g}")
    for y in WALL_PLANES:
        if any(plaster_covers(f, DOOR_POINT[0], DOOR_POINT[1], y) for f in faces):
            errors.append(f"Entrance blocked at y={y:g}")
    if not any(point_in_face("Wood", f, *DOOR_POINT, -440.0, -420.0) for f in faces):
        errors.append("Wooden entrance door panel not found")
    if errors:
        print("FAIL: market shopfront validation")
        for error in errors:
            print(" -", error)
        return 1
    print("PASS: market shopfront facade geometry")
    print(f"Glazing points checked: {len(GLAZING_POINTS)} across both front wall planes")
    print("Entrance aperture: clear; wooden door panel retained")
    print(f"Vertices: {sum(1 for line in MESH.read_text(encoding='utf-8').splitlines() if line.startswith('v '))}; faces: {len(faces)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
