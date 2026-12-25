#!/usr/bin/env python3
"""Check Project Omega vehicle source folders against the approved part manifest.

This is a source-layout check only. It does not import meshes into Unreal,
validate pivots/rigs/materials, create physics, or prove that a vehicle is playable.
"""
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "Config" / "VehicleAssetManifest.json"
SOURCE_ROOT = ROOT / "AssetsSource" / "Vehicles"


def main():
    manifest = json.loads(MANIFEST.read_text(encoding="utf-8"))
    if manifest.get("schema_version") != 1:
        raise SystemExit("FAIL: unsupported vehicle asset manifest schema")

    vehicles = manifest.get("vehicles", [])
    if not vehicles:
        raise SystemExit("FAIL: vehicle manifest contains no vehicle entries")

    available = 0
    missing_folders = []
    errors = []

    for vehicle in vehicles:
        vehicle_id = vehicle["id"]
        folder = SOURCE_ROOT / vehicle_id
        if not folder.is_dir():
            missing_folders.append(vehicle_id)
            continue

        available += 1
        present = {p.stem for p in folder.glob("*.fbx")}
        required = set(vehicle.get("required_parts", []))
        missing_parts = sorted(required - present)
        if missing_parts:
            errors.append(f"{vehicle_id}: missing required FBX parts: {', '.join(missing_parts)}")

    if errors:
        for error in errors:
            print("FAIL:", error)
        raise SystemExit(1)

    print(f"PASS: vehicle manifest valid ({len(vehicles)} planned vehicles)")
    print(f"Source folders present: {available}/{len(vehicles)}")
    if missing_folders:
        print("PENDING licensed source assets (not a CI failure): " + ", ".join(missing_folders))
    print("NOTE: this checks filenames/layout only; Unreal import, pivot, rig, physics, gameplay and Android QA remain required.")


if __name__ == "__main__":
    main()
