#!/usr/bin/env python3
"""Validate the nine additional squad GLB containers before Unreal import.

This verifies GLB 2.0 structure plus the presence of mesh, skin/joints and
embedded animation data. It does not certify retargeting, animation quality,
materials, Unreal import, or in-game behavior.
"""
import json
import struct
from pathlib import Path

ASSETS = (
    "desert-soldier.glb",
    "field-officer.glb",
    "jungle-scout.glb",
    "combat-engineer.glb",
    "combat-medic.glb",
    "navy-sailor.glb",
    "paratrooper.glb",
    "radio-operator.glb",
    "winter-soldier.glb",
)
GLB_MAGIC = b"glTF"
JSON_CHUNK = 0x4E4F534A


def read_document(path: Path) -> dict:
    data = path.read_bytes()
    if len(data) < 20:
        raise ValueError("file is too small for a GLB 2.0 container")
    magic, version, declared_length = struct.unpack_from("<4sII", data, 0)
    if magic != GLB_MAGIC or version != 2:
        raise ValueError("expected GLB magic and version 2")
    if declared_length != len(data):
        raise ValueError(f"declared length {declared_length} != actual {len(data)}")

    offset = 12
    document = None
    while offset < len(data):
        if offset + 8 > len(data):
            raise ValueError("truncated chunk header")
        chunk_length, chunk_type = struct.unpack_from("<II", data, offset)
        offset += 8
        end = offset + chunk_length
        if end > len(data):
            raise ValueError("chunk exceeds file boundary")
        if chunk_type == JSON_CHUNK and document is None:
            document = json.loads(
                data[offset:end].decode("utf-8").rstrip(" \\t\\r\\n\\0")
            )
        offset = end
    if not isinstance(document, dict):
        raise ValueError("missing JSON document chunk")
    return document


def validate(filename: str) -> None:
    path = Path(filename)
    if not path.is_file():
        raise ValueError("source file is missing")
    document = read_document(path)
    if document.get("asset", {}).get("version") != "2.0":
        raise ValueError("asset.version is not 2.0")

    meshes = document.get("meshes", [])
    nodes = document.get("nodes", [])
    skins = document.get("skins", [])
    animations = document.get("animations", [])
    if not meshes:
        raise ValueError("no meshes")
    if not nodes:
        raise ValueError("no nodes")
    if not skins or not any(skin.get("joints") for skin in skins):
        raise ValueError("no skin with joints; skeletal rig not confirmed")
    if not animations:
        raise ValueError("no embedded animation clips")
    if not any("mesh" in node for node in nodes):
        raise ValueError("no node references a mesh")

    joint_count = max(len(skin.get("joints", [])) for skin in skins)
    print(
        f"PASS {filename}: meshes={len(meshes)}, nodes={len(nodes)}, "
        f"skins={len(skins)}, max_joints={joint_count}, animations={len(animations)}"
    )


def main() -> None:
    failures = []
    for filename in ASSETS:
        try:
            validate(filename)
        except (OSError, ValueError, UnicodeDecodeError, json.JSONDecodeError) as exc:
            failures.append(f"{filename}: {exc}")
    if failures:
        for failure in failures:
            print("FAIL " + failure)
        raise SystemExit(1)
    print(f"PASS: all {len(ASSETS)} additional squad GLBs contain mesh, rig and animation data.")
    print("NOTE: Unreal import, skeleton compatibility and animation playback QA are still required.")


if __name__ == "__main__":
    main()
