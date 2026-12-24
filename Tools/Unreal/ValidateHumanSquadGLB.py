#!/usr/bin/env python3
"""Validate the uploaded GLB container before Unreal Editor import.

This checks the GLB 2.0 binary container and its JSON chunk only. It does not
prove that Unreal imports the skeleton, mesh, materials, or animation correctly.
"""
import json
import struct
import sys
from pathlib import Path

path = Path(sys.argv[1] if len(sys.argv) > 1 else "AssetsSource/HumanSquad/Military_Male_01 (1).glb")
data = path.read_bytes()
if len(data) < 20:
    raise SystemExit(f"FAIL: GLB is too small: {len(data)} bytes")
magic, version, declared_length = struct.unpack_from("<4sII", data, 0)
if magic != b"glTF":
    raise SystemExit("FAIL: invalid GLB magic; expected glTF")
if version != 2:
    raise SystemExit(f"FAIL: expected GLB version 2, got {version}")
if declared_length != len(data):
    raise SystemExit(f"FAIL: header length {declared_length} != file size {len(data)}")

offset = 12
json_chunk = None
while offset + 8 <= len(data):
    chunk_length, chunk_type = struct.unpack_from("<I4s", data, offset)
    offset += 8
    end = offset + chunk_length
    if end > len(data):
        raise SystemExit("FAIL: GLB chunk extends beyond file boundary")
    if chunk_type == b"JSON" and json_chunk is None:
        json_chunk = data[offset:end]
    offset = end

if offset != len(data):
    raise SystemExit("FAIL: trailing or malformed bytes after GLB chunks")
if json_chunk is None:
    raise SystemExit("FAIL: missing GLB JSON chunk")
try:
    document = json.loads(json_chunk.decode("utf-8").rstrip(" \\t\\r\\n\\0"))
except Exception as exc:
    raise SystemExit(f"FAIL: invalid GLB JSON chunk: {exc}")
if document.get("asset", {}).get("version") != "2.0":
    raise SystemExit("FAIL: glTF asset.version is not 2.0")

meshes = len(document.get("meshes", []))
nodes = len(document.get("nodes", []))
skins = len(document.get("skins", []))
animations = len(document.get("animations", []))
if not meshes:
    raise SystemExit("FAIL: no meshes found in GLB")
if not skins:
    raise SystemExit("FAIL: no skin/skeleton definition found in GLB")

print(f"PASS: {path} ({len(data)} bytes), GLB 2.0 container valid")
print(f"Document summary: meshes={meshes}, nodes={nodes}, skins={skins}, animations={animations}")
print("NOTE: Unreal Editor import and visual/animation QA are still required.")
