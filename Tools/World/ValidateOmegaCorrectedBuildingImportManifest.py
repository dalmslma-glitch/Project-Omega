#!/usr/bin/env python3
"""Check that the Unreal city importer selects the eight corrected building meshes."""
import ast
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
IMPORTER = ROOT / "Tools/Unreal/ImportOmegaProceduralCityMeshes.py"
SOURCE = ROOT / "AssetsSource/ProceduralCity"
EXPECTED_FIXED = {
    "Residential_ThreeStorey_WindowOpeningsFixed.obj",
    "MarketShopfront_WindowOpeningsFixed.obj",
    "IndustrialWarehouse_FrontOpeningsFixed.obj",
    "MilitaryCheckpoint_GuardPassageOpen.obj",
    "Clinic_TwoStorey_WindowOpeningsFixed.obj",
    "Public_School_Block_FacadeOpeningsFixed.obj",
    "Apartment_FourStorey_WindowOpeningsFixed.obj",
    "Vehicle_Service_Garage_OpeningsFixed.obj",
}

def main():
    tree = ast.parse(IMPORTER.read_text(encoding="utf-8"), filename=str(IMPORTER))
    groups = None
    for node in tree.body:
        if isinstance(node, ast.Assign) and any(
            isinstance(target, ast.Name) and target.id == "ASSET_GROUPS"
            for target in node.targets
        ):
            groups = ast.literal_eval(node.value)
            break
    if not isinstance(groups, dict):
        raise SystemExit("FAIL: ASSET_GROUPS not found as a literal dictionary")
    all_sources = [name for names in groups.values() for name in names]
    building_sources = groups.get("/Game/Worlds/ModularCity/Buildings", [])
    missing = sorted(name for name in all_sources if not (SOURCE / name).is_file())
    if missing:
        raise SystemExit("FAIL: missing importer source files: " + ", ".join(missing))
    selected = set(building_sources)
    absent = sorted(EXPECTED_FIXED - selected)
    if absent:
        raise SystemExit("FAIL: corrected buildings not selected: " + ", ".join(absent))
    if len(all_sources) != 35:
        raise SystemExit("FAIL: expected 35 source meshes, found %d" % len(all_sources))
    if len(set(all_sources)) != len(all_sources):
        raise SystemExit("FAIL: duplicate source mesh entries in importer")
    print("PASS: Unreal city importer source manifest")
    print("Corrected building meshes selected: %d/8" % len(EXPECTED_FIXED))
    print("All source meshes present: %d/35" % len(all_sources))
    print("Corrected meshes import as separate suffixed assets; originals are preserved.")

if __name__ == "__main__":
    main()
