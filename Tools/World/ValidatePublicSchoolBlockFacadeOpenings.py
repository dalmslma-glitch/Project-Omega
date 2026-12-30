#!/usr/bin/env python3
"""Validate school front/rear facade window openings and front entrance."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/Public_School_Block_FacadeOpeningsFixed.obj"
WALLS = (-800.0, 800.0)
WINDOW_X = (-900.0, -450.0, 0.0, 450.0, 900.0)
WINDOW_Z = (180.0, 700.0, 1220.0)
DOOR = (0.0, 170.0)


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
    checked = 0
    for y in WALLS:
        for x in WINDOW_X:
            for z in WINDOW_Z:
                if y == -800.0 and x == 0.0 and z == 180.0:
                    continue  # This bay is the main entrance, not a window.
                checked += 1
                if not has_surface(faces, "Glass", x, z, y - 17.0, y + 17.0):
                    errors.append(f"Glass missing at x={x:g}, z={z:g}, y={y:g}")
                if any(covers(f, "Plaster", x, z, y) for f in faces):
                    errors.append(f"Plaster blocks window at x={x:g}, z={z:g}, y={y:g}")
    if any(covers(f, "Plaster", DOOR[0], DOOR[1], -800.0) for f in faces):
        errors.append("Front entrance blocked by plaster")
    if not has_surface(faces, "Wood", *DOOR, -841.0, -819.0):
        errors.append("Front wooden entrance door not retained")
    if errors:
        print("FAIL: public school facade validation")
        for error in errors:
            print(" -", error)
        return 1
    print("PASS: public school facade geometry")
    print(f"Window points checked: {checked} across front and rear facades")
    print("Front entrance aperture: clear; wooden door retained")
    print(f"Vertices: {sum(1 for line in MESH.read_text(encoding='utf-8').splitlines() if line.startswith('v '))}; faces: {len(faces)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
