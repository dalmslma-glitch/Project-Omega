#!/usr/bin/env python3
"""Validate front facade window and entrance apertures in the residential mesh."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/Residential_ThreeStorey_WindowOpeningsFixed.obj"
PLANES = (-500.0, -470.0)
WINDOWS = [(x, z) for z in (450.0, 750.0) for x in (-350.0, 0.0, 350.0)]
DOOR = (0.0, 115.0)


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
            indices = [int(token.split("/")[0]) for token in line.split()[1:]]
            faces.append((material, [vertices[i] for i in indices]))
    return faces


def covers_front_point(face, x, z, plane):
    material, points = face
    if material != "Plaster" or not points:
        return False
    if not all(abs(p[1] - plane) < 0.01 for p in points):
        return False
    return (min(p[0] for p in points) - 0.01 <= x <= max(p[0] for p in points) + 0.01
            and min(p[2] for p in points) - 0.01 <= z <= max(p[2] for p in points) + 0.01)


def has_glass(faces, x, z):
    for material, points in faces:
        if material != "Glass" or not points:
            continue
        if max(p[1] for p in points) - min(p[1] for p in points) > 0.01:
            continue
        if -501.0 <= points[0][1] <= -486.0:
            if (min(p[0] for p in points) <= x <= max(p[0] for p in points)
                    and min(p[2] for p in points) <= z <= max(p[2] for p in points)):
                return True
    return False


def main():
    if not MESH.is_file():
        print(f"FAIL: missing mesh: {MESH}")
        return 1
    faces = parse_obj(MESH)
    errors = []
    for x, z in WINDOWS:
        for plane in PLANES:
            if any(covers_front_point(face, x, z, plane) for face in faces):
                errors.append(f"Window opening blocked at x={x:g}, z={z:g}, y={plane:g}")
        if not has_glass(faces, x, z):
            errors.append(f"Glass pane missing at x={x:g}, z={z:g}")
    for plane in PLANES:
        if any(covers_front_point(face, DOOR[0], DOOR[1], plane) for face in faces):
            errors.append(f"Entrance aperture blocked at x={DOOR[0]:g}, z={DOOR[1]:g}, y={plane:g}")
    if errors:
        print("FAIL: residential three-storey facade validation")
        for error in errors:
            print(" -", error)
        return 1
    print("PASS: residential three-storey facade geometry")
    print(f"Windows checked: {len(WINDOWS)}; wall planes per window: {len(PLANES)}")
    print("Entrance aperture: clear through both front wall planes")
    print(f"Vertices: {sum(1 for line in MESH.read_text(encoding='utf-8').splitlines() if line.startswith('v '))}; faces: {len(faces)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
