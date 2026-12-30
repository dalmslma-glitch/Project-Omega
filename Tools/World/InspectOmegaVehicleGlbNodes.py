#!/usr/bin/env python3
"""Inspect GLB scene nodes without Blender; reports candidate vehicle parts."""
import json
import os
import struct
import sys

EXPECTED_WHEELS = ("Wheel_FL", "Wheel_FR", "Wheel_BL", "Wheel_BR")


def inspect(path):
    with open(path, "rb") as stream:
        header = stream.read(12)
        if len(header) != 12:
            raise ValueError("file is shorter than a GLB header")
        magic, version, total_length = struct.unpack("<4sII", header)
        if magic != b"glTF":
            raise ValueError("not a binary GLB file (missing glTF magic)")
        if version != 2:
            raise ValueError("unsupported GLB version: {}".format(version))
        if total_length > os.path.getsize(path):
            raise ValueError("GLB header length exceeds file size")
        chunk_header = stream.read(8)
        if len(chunk_header) != 8:
            raise ValueError("missing JSON chunk")
        chunk_length, chunk_type = struct.unpack("<II", chunk_header)
        if chunk_type != 0x4E4F534A:
            raise ValueError("first GLB chunk is not JSON")
        raw_json = stream.read(chunk_length)
        if len(raw_json) != chunk_length:
            raise ValueError("truncated JSON chunk")
    document = json.loads(raw_json.decode("utf-8").rstrip(" \t\r\n\0"))
    meshes = document.get("meshes", [])
    nodes = document.get("nodes", [])
    print("GLB:", os.path.abspath(path))
    print("Version: 2 | Nodes: {} | Meshes: {}".format(len(nodes), len(meshes)))
    print("\nMesh-bearing scene nodes:")
    found = {}
    for index, node in enumerate(nodes):
        if "mesh" not in node:
            continue
        mesh_index = node["mesh"]
        mesh = meshes[mesh_index] if 0 <= mesh_index < len(meshes) else {}
        node_name = node.get("name", "node_{}".format(index))
        mesh_name = mesh.get("name", "mesh_{}".format(mesh_index))
        translation = node.get("translation", [0.0, 0.0, 0.0])
        rotation = node.get("rotation", [0.0, 0.0, 0.0, 1.0])
        scale = node.get("scale", [1.0, 1.0, 1.0])
        print("- node={!r} mesh={!r} mesh_index={} primitives={}".format(
            node_name, mesh_name, mesh_index, len(mesh.get("primitives", []))))
        print("  translation={} rotation={} scale={}".format(
            translation, rotation, scale))
        found[node_name.casefold().split(".")[0]] = node_name
        found[mesh_name.casefold().split(".")[0]] = mesh_name

    print("\nExpected MRAP wheel node/name candidates:")
    all_found = True
    for name in EXPECTED_WHEELS:
        match = found.get(name.casefold())
        print("{}: {}".format(name, match if match else "NOT FOUND"))
        all_found = all_found and match is not None

    if all_found:
        print("\nPASS: all four wheel names appear in GLB node/mesh metadata.")
        print("NOTE: Blender must still confirm they import as separate mesh objects.")
    else:
        print("\nLIMIT: one or more exact wheel names are absent; inspect the list above.")
        print("Do not auto-slice the chassis or assume the wheel geometry is separable.")
    print("This is metadata inspection only; it does not generate or rig an asset.")


if __name__ == "__main__":
    if len(sys.argv) != 2:
        print("Usage: python3 Tools/World/InspectOmegaVehicleGlbNodes.py path/to/model.glb")
        sys.exit(2)
    try:
        inspect(sys.argv[1])
    except (OSError, ValueError, KeyError, IndexError, json.JSONDecodeError) as error:
        print("FAIL:", error)
        sys.exit(1)
