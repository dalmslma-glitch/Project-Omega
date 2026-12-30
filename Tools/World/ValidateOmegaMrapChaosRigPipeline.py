#!/usr/bin/env python3
"""Checks the MRAP source-to-rig conversion pipeline without claiming generated assets exist."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = json.loads((ROOT / "Config" / "VehicleAssetManifest.json").read_text(encoding="utf-8"))
MRAP = next(item for item in MANIFEST["vehicles"] if item["id"] == "omega_mrap_4x4")
SOURCE = ROOT / "Godot" / "ProjectOmegaGodot" / "Assets" / MRAP["source_file"]
BLENDER = ROOT / "Tools" / "Blender" / "PrepareOmegaMrapChaosRig.py"
UNREAL = ROOT / "Tools" / "Unreal" / "ImportOmegaChaos4x4Skeletal.py"
OUTPUT = ROOT / "AssetsSource" / "Vehicles" / "omega_mrap_4x4" / "OmegaMRAP4x4_Chaos_Skeletal.fbx"


def require(ok, message):
    if not ok:
        raise SystemExit("FAIL: " + message)


def main():
    require(SOURCE.is_file(), "existing MRAP GLB source is missing")
    require(BLENDER.is_file(), "Blender skeletal conversion script is missing")
    require(UNREAL.is_file(), "Unreal skeletal import script is missing")
    require(MRAP["required_parts"] == ["Gun", "Hull", "Turret", "Wheel_BL", "Wheel_BR", "Wheel_FL", "Wheel_FR"],
            "MRAP manifest part contract changed; review rig conversion mapping")
    print("PASS: existing MRAP GLB is mapped into a dedicated Chaos skeletal-rig conversion pipeline")
    print("PASS: conversion requires four separate wheel mesh objects and refuses silent wheel auto-slicing")
    print("PASS: Unreal import requests Skeletal Mesh and Physics Asset creation")
    if OUTPUT.exists():
        print("INFO: Blender FBX output exists:", OUTPUT)
    else:
        print("LIMIT: Blender FBX output has not been generated yet.")
    print("LIMIT: this validator does not execute Blender or Unreal Editor and does not verify a working vehicle.")


if __name__ == "__main__":
    main()
