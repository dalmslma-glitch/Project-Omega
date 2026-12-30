#!/usr/bin/env python3
"""Validate the industrial warehouse front openings and retained glazing/shutter."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/IndustrialWarehouse_FrontOpeningsFixed.obj"
WALL_Y = (-700.0, -670.0)
WINDOWS = [(-700.0, 650.0), (-350.0, 650.0), (0.0, 650.0),
           (350.0, 650.0), (700.0, 650.0)]
SHUTTER_POINT = (0.0, 220.0)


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


def covers(face, material_name, x, z, y):
    material, points = face
    if material != material_name or not points:
        return False
    if any(abs(p[1] - y) > 0.01 for p in points):
        return False
    return (min(p[0] for p in points) - 0.01 <= x <= max(p[0] for p in points) + 0.01
            and min(p[2] for p in points) - 0.01 <= z <= max(p[2] for p in points) + 0.01)


def has_surface(faces, material_name, x, z, y_min, y_max):
    for material, points in faces:
        if material != material_name or not points:
            continue
        ys = [p[1] for p in points]
        if max(ys) < y_min - 0.01 or min(ys) > y_max + 0.01:
            continue
        if (min(p[0] for p in points) - 0.01 <= x <= max(p[0] for p in points) + 0.01
                and min(p[2] for p in points) - 0.01 <= z <= max(p[2] for p in points) + 0.01):
            return True
    return False


def main():
    if not MESH.is_file():
        print(f"FAIL: missing mesh: {MESH}")
        return 1
    faces = parse_obj(MESH)
    errors = []
    for x, z in WINDOWS:
        if not has_surface(faces, "Glass", x, z, -712.0, -698.0):
            errors.append(f"Glass missing at x={x:g}, z={z:g}")
        for y in WALL_Y:
            if any(covers(f, "Concrete", x, z, y) for f in faces):
                errors.append(f"Concrete blocks window at x={x:g}, z={z:g}, y={y:g}")
    for y in WALL_Y:
        if any(covers(f, "Concrete", SHUTTER_POINT[0], SHUTTER_POINT[1], y) for f in faces):
            errors.append(f"Vehicle shutter opening blocked at y={y:g}")
    if not has_surface(faces, "Metal", *SHUTTER_POINT, -716.0, -694.0):
        errors.append("Metal vehicle shutter panel not retained")
    if errors:
        print("FAIL: industrial warehouse facade validation")
        for error in errors:
            print(" -", error)
        return 1
    print("PASS: industrial warehouse front facade geometry")
    print(f"Upper glazing points checked: {len(WINDOWS)} across both wall planes")
    print("Vehicle shutter aperture: clear through both wall planes; metal shutter retained")
    print(f"Vertices: {sum(1 for line in MESH.read_text(encoding='utf-8').splitlines() if line.startswith('v '))}; faces: {len(faces)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
