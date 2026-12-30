#!/usr/bin/env python3
"""Preflight for the Chaos Vehicles migration prerequisite."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PROJECT = ROOT / "ProjectOmega.uproject"
BUILD = ROOT / "Source" / "ProjectOmega" / "ProjectOmega.Build.cs"
LEGACY = ROOT / "Source" / "ProjectOmega" / "OmegaArcadeVehiclePawn.cpp"


def validate():
    project = json.loads(PROJECT.read_text(encoding="utf-8"))
    plugins = {item.get("Name"): item.get("Enabled") for item in project.get("Plugins", [])}
    if plugins.get("ChaosVehiclesPlugin") is not True:
        raise SystemExit("FAIL: ChaosVehiclesPlugin is not enabled in ProjectOmega.uproject")

    build = BUILD.read_text(encoding="utf-8")
    if '"ChaosVehicles"' not in build:
        raise SystemExit("FAIL: ChaosVehicles module dependency is missing from ProjectOmega.Build.cs")

    legacy = LEGACY.read_text(encoding="utf-8")
    if "UFloatingPawnMovement" not in legacy:
        raise SystemExit("FAIL: expected legacy movement baseline changed; review migration before proceeding")

    print("PASS: Chaos Vehicles plugin activation and runtime module dependency are declared")
    print("PASS: legacy Arcade pawn is retained as a migration fallback")
    print("LIMIT: this preflight does not prove the UE 5.6 plugin is installed, compiles, or runs.")
    print("LIMIT: the current production pawn still uses UFloatingPawnMovement; no realistic 4x4 has been completed.")


if __name__ == "__main__":
    validate()
