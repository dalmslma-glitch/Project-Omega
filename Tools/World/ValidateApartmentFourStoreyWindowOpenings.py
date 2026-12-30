#!/usr/bin/env python3
"""Validate the corrected four-storey apartment window openings in an OBJ mesh."""
from pathlib import Path
import argparse
import sys

FLOORS = (0.0, 310.0, 620.0, 930.0)
WINDOWS = ((-525.0, -335.0), (-95.0, 95.0), (335.0, 525.0))
FRONT_Y = -600.0
BACK_Y = -570.0


def load_obj(path):
    vertices = []
    faces = []
    material = ""
    for line_number, raw in enumerate(path.read_text(encoding="utf-8").splitlines(), 1):
        line = raw.strip()
        if line.startswith("v "):
            values = [float(value) for value in line.split()[1:4]]
            if len(values) != 3:
                raise ValueError(f"Invalid vertex at line {line_number}")
            vertices.append(values)
        elif line.startswith("usemtl "):
            material = line[7:].strip()
        elif line.startswith("f "):
            indices = [int(token.split("/")[0]) - 1 for token in line.split()[1:]]
            if len(indices) < 3 or any(i < 0 or i >= len(vertices) for i in indices):
                raise ValueError(f"Invalid face at line {line_number}")
            faces.append((material, [vertices[i] for i in indices], line_number))
    return vertices, faces


def contains(bounds, x, z):
    return bounds[0] - 0.01 <= x <= bounds[1] + 0.01 and bounds[2] - 0.01 <= z <= bounds[3] + 0.01


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument(
        "mesh",
        nargs="?",
        default="AssetsSource/ProceduralCity/Apartment_FourStorey_WindowOpeningsFixed.obj",
    )
    args = parser.parse_args()
    path = Path(args.mesh)
    if not path.is_file():
        print(f"FAIL: mesh not found: {path}")
        return 2

    vertices, faces = load_obj(path)
    failures = []
    checked = 0
    for floor in FLOORS:
        for left, right in WINDOWS:
            x = (left + right) / 2.0
            z = floor + 155.0
            checked += 1
            for material, points, line_number in faces:
                ys = [p[1] for p in points]
                if material != "Plaster" or max(ys) - min(ys) > 0.01:
                    continue
                y = ys[0]
                if abs(y - FRONT_Y) > 0.01 and abs(y - BACK_Y) > 0.01:
                    continue
                xs = [p[0] for p in points]
                zs = [p[2] for p in points]
                if contains((min(xs), max(xs), min(zs), max(zs)), x, z):
                    failures.append(
                        f"Plaster still covers opening at floor {floor:g}, "
                        f"x={x:g}, y={y:g} (OBJ line {line_number})"
                    )
                    break

            glass_found = False
            for material, points, _ in faces:
                if material != "Glass":
                    continue
                xs = [p[0] for p in points]
                ys = [p[1] for p in points]
                zs = [p[2] for p in points]
                # OBJ glass panes are closed cuboids. Their front/back faces
                # lie on y=-610 and y=-598; no individual face spans both.
                # Check a face on either pane surface at the window centre.
                on_glass_surface = any(
                    abs(y_value - surface_y) <= 0.01
                    for y_value in ys
                    for surface_y in (-610.0, -598.0)
                )
                if (min(xs) - 0.01 <= x <= max(xs) + 0.01
                        and on_glass_surface
                        and min(zs) - 0.01 <= z <= max(zs) + 0.01):
                    glass_found = True
                    break
            if not glass_found:
                failures.append(
                    f"Glass pane not found at floor {floor:g}, x={x:g}"
                )

    if failures:
        print("FAIL: apartment window-opening validation")
        for failure in failures:
            print(" -", failure)
        return 1

    print("PASS: apartment window-opening geometry")
    print(f"Openings checked: {checked}")
    print("Floors: 4; openings per floor: 3")
    print(f"Vertices: {len(vertices)}; faces: {len(faces)}")
    print("All 12 window centres are clear through both wall planes and retain glass.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
