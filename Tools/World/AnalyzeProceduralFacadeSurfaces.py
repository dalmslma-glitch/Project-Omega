#!/usr/bin/env python3
"""Inspect OBJ facade surface planes without inventing door/window openings.

This is a source-geometry survey tool. It reports large near-vertical planar
surface groups by dominant normal and plane offset. A report is NOT an opening
detector and must not be used to place facade modules automatically.
"""
from __future__ import annotations

import argparse
import json
import math
from collections import defaultdict
from pathlib import Path

DEFAULT_MESHES = (
    "Residential_ThreeStorey.obj",
    "MarketShopfront.obj",
    "Clinic_TwoStorey.obj",
    "Apartment_FourStorey.obj",
)


def _parse_obj(path: Path):
    vertices = []
    groups = defaultdict(list)
    current_material = "default"
    with path.open("r", encoding="utf-8", errors="strict") as stream:
        for line_number, raw in enumerate(stream, 1):
            line = raw.strip()
            if not line or line.startswith("#"):
                continue
            if line.startswith("v "):
                fields = line.split()
                if len(fields) < 4:
                    raise ValueError(f"{path}:{line_number}: malformed vertex")
                point = tuple(float(value) for value in fields[1:4])
                if not all(math.isfinite(value) for value in point):
                    raise ValueError(f"{path}:{line_number}: non-finite vertex")
                vertices.append(point)
            elif line.startswith("usemtl "):
                current_material = line[7:].strip() or "default"
            elif line.startswith("f "):
                fields = line.split()[1:]
                if len(fields) < 3:
                    raise ValueError(f"{path}:{line_number}: face has fewer than 3 vertices")
                indices = []
                for field in fields:
                    raw_index = field.split("/", 1)[0]
                    index = int(raw_index)
                    resolved = index - 1 if index > 0 else len(vertices) + index
                    if resolved < 0 or resolved >= len(vertices):
                        raise ValueError(f"{path}:{line_number}: face index out of range")
                    indices.append(resolved)
                groups[current_material].append(indices)
    if not vertices or not groups:
        raise ValueError(f"{path}: OBJ has no usable vertices/faces")
    return vertices, groups


def analyze_mesh(path: Path, plane_tolerance=2.0, vertical_normal_limit=0.25):
    vertices, material_faces = _parse_obj(path)
    groups = defaultdict(lambda: {"face_count": 0, "area_cm2": 0.0,
                                   "bounds_cm": None, "materials": set()})
    face_total = 0
    for material, faces in material_faces.items():
        for indices in faces:
            points = [vertices[index] for index in indices]
            # Fan triangulation supports OBJ polygons with more than 3 vertices.
            area = 0.0
            normal_sum = [0.0, 0.0, 0.0]
            for i in range(1, len(points) - 1):
                a, b, c = points[0], points[i], points[i + 1]
                u = [b[j] - a[j] for j in range(3)]
                v = [c[j] - a[j] for j in range(3)]
                cross = [u[1]*v[2]-u[2]*v[1],
                         u[2]*v[0]-u[0]*v[2],
                         u[0]*v[1]-u[1]*v[0]]
                magnitude = math.sqrt(sum(value*value for value in cross))
                area += magnitude * 0.5
                for axis in range(3):
                    normal_sum[axis] += cross[axis]
            norm = math.sqrt(sum(value*value for value in normal_sum))
            if area <= 1e-6 or norm <= 1e-8:
                continue
            normal = [value / norm for value in normal_sum]
            # Near-vertical facade surfaces have a mostly horizontal normal.
            if abs(normal[2]) > vertical_normal_limit:
                continue
            dominant_axis = max((0, 1), key=lambda axis: abs(normal[axis]))
            sign = 1 if normal[dominant_axis] >= 0 else -1
            plane = sum(point[dominant_axis] for point in points) / len(points)
            plane_key = int(round(plane / plane_tolerance))
            key = (dominant_axis, sign, plane_key)
            item = groups[key]
            item["face_count"] += 1
            item["area_cm2"] += area
            item["materials"].add(material)
            current = item["bounds_cm"]
            coords = [[point[axis] for point in points] for axis in range(3)]
            face_bounds = [[min(axis_values), max(axis_values)] for axis_values in coords]
            if current is None:
                item["bounds_cm"] = face_bounds
            else:
                item["bounds_cm"] = [
                    [min(current[axis][0], face_bounds[axis][0]),
                     max(current[axis][1], face_bounds[axis][1])]
                    for axis in range(3)
                ]
            face_total += 1

    surfaces = []
    for (axis, sign, plane_key), item in sorted(groups.items()):
        if item["area_cm2"] < 10000.0:
            continue
        surfaces.append({
            "normal_axis": "X" if axis == 0 else "Y",
            "normal_sign": sign,
            "plane_offset_cm_approx": plane_key * plane_tolerance,
            "face_count": item["face_count"],
            "area_m2": round(item["area_cm2"] / 10000.0, 3),
            "bounds_cm": [[round(a, 2), round(b, 2)] for a, b in item["bounds_cm"]],
            "materials": sorted(item["materials"]),
            "opening_status": "UNKNOWN_REQUIRES_VISUAL_OR_TOPOLOGY_REVIEW",
        })
    bounds = [[min(point[axis] for point in vertices),
               max(point[axis] for point in vertices)] for axis in range(3)]
    return {
        "mesh": path.name,
        "units": "centimeters",
        "vertex_count": len(vertices),
        "face_count": sum(len(faces) for faces in material_faces.values()),
        "mesh_bounds_cm": bounds,
        "candidate_vertical_surfaces": surfaces,
        "automatic_opening_detection": False,
        "automatic_module_placement": False,
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assets-dir", type=Path,
                        default=Path(__file__).resolve().parents[2] / "AssetsSource/ProceduralCity")
    parser.add_argument("--meshes", nargs="+", default=list(DEFAULT_MESHES))
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    reports = []
    for name in args.meshes:
        path = args.assets_dir / name
        if not path.is_file():
            parser.error(f"mesh not found: {path}")
        reports.append(analyze_mesh(path))
    result = {"schema_version": 1, "purpose": "FACADE_SURFACE_SURVEY_NOT_OPENING_DETECTION",
              "reports": reports}
    rendered = json.dumps(result, indent=2, sort_keys=True)
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(rendered + "\n", encoding="utf-8")
    print(rendered)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
