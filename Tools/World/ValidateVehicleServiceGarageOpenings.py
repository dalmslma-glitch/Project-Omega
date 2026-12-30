#!/usr/bin/env python3
"""Validate the existing three-bay vehicle service garage front openings."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/Vehicle_Service_Garage.obj"
FRONT_WALLS = (-800.0, -780.0)
BAYS = (-700.0, 0.0, 700.0)
BAY_CENTER_Z = 350.0
GLASS_Z = 680.0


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


def has_surface(faces, material_name, x, z, ymin, ymax):
    for material, points in faces:
        if material != material_name or not points:
            continue
        ys = [p[1] for p in points]
        if max(ys) < ymin - 0.01 or min(ys) > ymax + 0.01:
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
    for x in BAYS:
        for y in FRONT_WALLS:
            if covers(("Concrete", []), "Concrete", x, BAY_CENTER_Z, y):
                errors.append("internal check error")
            if any(covers(face, "Concrete", x, BAY_CENTER_Z, y) for face in faces):
                errors.append(f"Concrete blocks service bay at x={x:g}, y={y:g}")
        if not has_surface(faces, "Asphalt", x, 4.0, -401.0, -399.0):
            errors.append(f"Service bay floor missing at x={x:g}")
        if not has_surface(faces, "Glass", x, GLASS_Z, -827.0, -813.0):
            errors.append(f"Front clerestory glazing missing at x={x:g}")
    if errors:
        print("FAIL: vehicle service garage validation")
        for error in errors:
            print(" -", error)
        return 1
    print("PASS: vehicle service garage front geometry")
    print(f"Vehicle service bays checked: {len(BAYS)} across both front wall planes")
    print("Three bay apertures clear; asphalt bay floors and upper glazing retained")
    print(f"Vertices: {sum(1 for line in MESH.read_text(encoding='utf-8').splitlines() if line.startswith('v '))}; faces: {len(faces)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
