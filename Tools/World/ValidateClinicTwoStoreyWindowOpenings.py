#!/usr/bin/env python3
"""Validate the clinic's front/rear facade apertures against its glazing."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/Clinic_TwoStorey_WindowOpeningsFixed.obj"
WALL_PLANES = (-700.0, -670.0, 670.0, 700.0)
# Centres derived from the existing glass assemblies in the source mesh.
WINDOWS = [
    (-560.0, 190.0, (-700.0, -670.0)),
    (560.0, 520.0, (-700.0, -670.0)),
    (-650.0, 565.0, (-700.0, -670.0)),
    (-220.0, 565.0, (-700.0, -670.0)),
    (210.0, 565.0, (-700.0, -670.0)),
    (640.0, 565.0, (-700.0, -670.0)),
    (-650.0, 565.0, (670.0, 700.0)),
    (-220.0, 565.0, (670.0, 700.0)),
    (210.0, 565.0, (670.0, 700.0)),
    (640.0, 565.0, (670.0, 700.0)),
]
ENTRANCE = (0.0, 105.0)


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


def contains(face, x, z, y_range=None):
    material, points = face
    if material != "Glass" or not points:
        return False
    if y_range and not (min(p[1] for p in points) >= y_range[0] - 0.01
                        and max(p[1] for p in points) <= y_range[1] + 0.01):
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
    for x, z, planes in WINDOWS:
        if not any(contains(face, x, z, planes) for face in faces):
            errors.append(f"Glass not found at x={x:g}, z={z:g}, y={planes}")
        for y in planes:
            if any(plaster_covers(face, x, z, y) for face in faces):
                errors.append(f"Window blocked at x={x:g}, z={z:g}, y={y:g}")
    for y in (-700.0, -670.0):
        if any(plaster_covers(face, ENTRANCE[0], ENTRANCE[1], y) for face in faces):
            errors.append(f"Front entrance blocked at y={y:g}")
    if errors:
        print("FAIL: clinic facade validation")
        for item in errors:
            print(" -", item)
        return 1
    print("PASS: clinic facade geometry")
    print(f"Window points checked: {len(WINDOWS)} across front and rear facades")
    print("Front entrance aperture: clear through both wall planes")
    print(f"Vertices: {sum(1 for line in MESH.read_text(encoding='utf-8').splitlines() if line.startswith('v '))}; faces: {len(faces)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
