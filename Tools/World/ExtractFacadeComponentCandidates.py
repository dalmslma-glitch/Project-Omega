#!/usr/bin/env python3
"""Extract material-backed rectangular facade components from OBJ source meshes.

This is an evidence inventory, not an opening detector. Glass faces are glazing
components; they do not prove that a traversable/window opening exists in the
surrounding wall. Wood and metal faces are likewise reported without semantic
claims about doors or frames.
"""
from __future__ import annotations

import argparse
import json
import math
from pathlib import Path

DEFAULT_MESHES = (
    "Residential_ThreeStorey.obj",
    "MarketShopfront.obj",
    "Clinic_TwoStorey.obj",
    "Apartment_FourStorey.obj",
)
MATERIAL_STATUS = {
    "glass": "GLAZING_COMPONENT_REQUIRES_OPENING_AND_FRAME_REVIEW",
    "wood": "WOOD_COMPONENT_SEMANTICS_UNCONFIRMED",
    "metal": "METAL_COMPONENT_SEMANTICS_UNCONFIRMED",
}


def parse_obj(path: Path):
    vertices = []
    faces = []
    material = "default"
    with path.open("r", encoding="utf-8", errors="strict") as stream:
        for line_number, raw in enumerate(stream, 1):
            line = raw.strip()
            if not line or line.startswith("#"):
                continue
            if line.startswith("v "):
                fields = line.split()
                if len(fields) < 4:
                    raise ValueError(f"{path}:{line_number}: malformed vertex")
                point = tuple(float(v) for v in fields[1:4])
                if not all(math.isfinite(v) for v in point):
                    raise ValueError(f"{path}:{line_number}: non-finite vertex")
                vertices.append(point)
            elif line.startswith("usemtl "):
                material = line[7:].strip() or "default"
            elif line.startswith("f "):
                indices = []
                for field in line.split()[1:]:
                    raw_index = field.split("/", 1)[0]
                    index = int(raw_index)
                    resolved = index - 1 if index > 0 else len(vertices) + index
                    if resolved < 0 or resolved >= len(vertices):
                        raise ValueError(f"{path}:{line_number}: face index out of range")
                    indices.append(resolved)
                if len(indices) < 3:
                    raise ValueError(f"{path}:{line_number}: face has fewer than 3 vertices")
                faces.append((line_number, material, indices))
    if not vertices or not faces:
        raise ValueError(f"{path}: OBJ has no usable vertices/faces")
    return vertices, faces


def _normal(points):
    origin = points[0]
    for i in range(1, len(points) - 1):
        b, c = points[i], points[i + 1]
        u = [b[j] - origin[j] for j in range(3)]
        v = [c[j] - origin[j] for j in range(3)]
        cross = (u[1]*v[2] - u[2]*v[1],
                 u[2]*v[0] - u[0]*v[2],
                 u[0]*v[1] - u[1]*v[0])
        length = math.sqrt(sum(x*x for x in cross))
        if length > 1e-8:
            return tuple(x / length for x in cross)
    return None


def analyze_mesh(path: Path, plane_tolerance_cm: float = 2.0):
    vertices, faces = parse_obj(path)
    candidates = []
    material_counts = {}
    for face_number, material, indices in faces:
        material_counts[material] = material_counts.get(material, 0) + 1
        key = material.casefold()
        if key not in MATERIAL_STATUS:
            continue
        points = [vertices[i] for i in indices]
        normal = _normal(points)
        if normal is None or abs(normal[2]) > 0.25:
            continue
        axis = max((0, 1), key=lambda a: abs(normal[a]))
        plane_values = [p[axis] for p in points]
        if max(plane_values) - min(plane_values) > plane_tolerance_cm:
            continue
        projected_axes = [a for a in range(3) if a != axis]
        projected = {(round(p[projected_axes[0]], 4),
                      round(p[projected_axes[1]], 4)) for p in points}
        lo = [min(p[a] for p in points) for a in projected_axes]
        hi = [max(p[a] for p in points) for a in projected_axes]
        width, height = hi[0] - lo[0], hi[1] - lo[1]
        if width <= 1.0 or height <= 1.0:
            continue
        rectangular = len(projected) == 4
        candidates.append({
            "source_face_line": face_number,
            "material": material,
            "normal_axis": "XYZ"[axis],
            "normal_sign": 1 if normal[axis] >= 0 else -1,
            "plane_offset_cm": round(sum(plane_values) / len(plane_values), 2),
            "projected_axes": ["XYZ"[a] for a in projected_axes],
            "projected_bounds_cm": [[round(lo[0], 2), round(hi[0], 2)],
                                    [round(lo[1], 2), round(hi[1], 2)]],
            "projected_size_cm": [round(width, 2), round(height, 2)],
            "rectangular_quad": rectangular,
            "status": MATERIAL_STATUS[key],
        })
    candidates.sort(key=lambda item: (
        item["material"].casefold(), item["normal_axis"],
        item["plane_offset_cm"], item["projected_bounds_cm"][0][0],
        item["projected_bounds_cm"][1][0]))
    return {
        "mesh": path.name,
        "units": "centimeters",
        "face_count": len(faces),
        "material_face_counts": dict(sorted(material_counts.items())),
        "component_candidates": candidates,
        "automatic_opening_detection": False,
        "automatic_door_window_placement": False,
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
    result = {"schema_version": 1,
              "purpose": "MATERIAL_BACKED_FACADE_COMPONENT_INVENTORY_NOT_OPENING_DETECTION",
              "reports": reports}
    rendered = json.dumps(result, indent=2, sort_keys=True)
    if args.output:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(rendered + "\n", encoding="utf-8")
    print(rendered)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
