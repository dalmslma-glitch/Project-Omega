#!/usr/bin/env python3
"""Validate the two uploaded PROJECT OMEGA crew/pilot GLB containers.

This checks container integrity and basic glTF structure only. It does not
certify rig quality, skeletal compatibility, animation, materials, or Unreal import.
"""
import json
import struct
from pathlib import Path

ASSETS = ("tank-crewman.glb", "military-pilot.glb")
JSON_CHUNK = 0x4E4F534A


def validate(path: Path) -> None:
    if not path.is_file():
        raise SystemExit(f"Missing crew GLB: {path}")
    data = path.read_bytes()
    if len(data) < 20:
        raise SystemExit(f"GLB is too small: {path.name}")
    magic, version, declared_length = struct.unpack_from("<4sII", data, 0)
    if magic != b"glTF" or version != 2:
        raise SystemExit(f"Invalid GLB v2 header: {path.name}")
    if declared_length != len(data):
        raise SystemExit(
            f"GLB length mismatch for {path.name}: header={declared_length}, actual={len(data)}"
        )

    offset = 12
    document = None
    while offset + 8 <= len(data):
        chunk_length, chunk_type = struct.unpack_from("<II", data, offset)
        offset += 8
        end = offset + chunk_length
        if end > len(data):
            raise SystemExit(f"GLB chunk exceeds file boundary: {path.name}")
        if chunk_type == JSON_CHUNK:
            try:
                document = json.loads(data[offset:end].decode("utf-8").rstrip(" \t\r\n\0"))
            except (UnicodeDecodeError, json.JSONDecodeError) as exc:
                raise SystemExit(f"Invalid GLB JSON in {path.name}: {exc}") from exc
            break
        offset = end

    if not isinstance(document, dict):
        raise SystemExit(f"Missing GLB JSON chunk: {path.name}")
    if document.get("asset", {}).get("version") != "2.0":
        raise SystemExit(f"Expected glTF 2.0 asset metadata: {path.name}")
    if not document.get("nodes"):
        raise SystemExit(f"No glTF nodes found: {path.name}")
    if not document.get("meshes"):
        raise SystemExit(f"No glTF meshes found: {path.name}")
    print(
        f"VALID {path.name}: {len(document['nodes'])} nodes, "
        f"{len(document['meshes'])} meshes, {len(data)} bytes"
    )


def main() -> None:
    for filename in ASSETS:
        validate(Path(filename))


if __name__ == "__main__":
    main()
