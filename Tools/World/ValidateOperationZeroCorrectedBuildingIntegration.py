#!/usr/bin/env python3
"""Static preflight for the Operation Zero corrected-building integration script."""
import ast
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "Tools/Unreal/IntegrateOperationZeroCorrectedBuildings.py"
IMPORTER = ROOT / "Tools/Unreal/ImportOmegaProceduralCityMeshes.py"
EXPECTED = {
    "Residential_ThreeStorey_WindowOpeningsFixed",
    "MarketShopfront_WindowOpeningsFixed",
    "MilitaryCheckpoint_GuardPassageOpen",
    "Vehicle_Service_Garage_OpeningsFixed",
    "IndustrialWarehouse_FrontOpeningsFixed",
    "Clinic_TwoStorey_WindowOpeningsFixed",
}

def main():
    tree = ast.parse(SCRIPT.read_text(encoding="utf-8"), filename=str(SCRIPT))
    source = SCRIPT.read_text(encoding="utf-8")
    importer = ast.parse(IMPORTER.read_text(encoding="utf-8"), filename=str(IMPORTER))
    if "load_map(LEVEL_PATH)" not in source:
        raise SystemExit("FAIL: script does not explicitly load Operation Zero")
    if "save_current_level()" not in source:
        raise SystemExit("FAIL: script does not save the level")
    if "QUERY_AND_PHYSICS" not in source or "BlockAll" not in source:
        raise SystemExit("FAIL: building collision setup missing")
    if "get_all_level_actors()" not in source or "destroy_actor(actor)" not in source:
        raise SystemExit("FAIL: targeted greybox replacement logic missing")
    importer_text = IMPORTER.read_text(encoding="utf-8")
    missing = sorted(name + ".obj" for name in EXPECTED if name + ".obj" not in importer_text)
    if missing:
        raise SystemExit("FAIL: importer does not include: " + ", ".join(missing))
    # Ensure the placement data remains a literal and count exactly six placements.
    placements = next((n.value for n in tree.body
                       if isinstance(n, ast.Assign)
                       and any(isinstance(t, ast.Name) and t.id == "PLACEMENTS"
                               for t in n.targets)), None)
    if not isinstance(placements, (ast.List, ast.Tuple)) or len(placements.elts) != 6:
        raise SystemExit("FAIL: expected six explicit production placements")
    print("PASS: Operation Zero corrected-building integration preflight")
    print("Production building placements: 6")
    print("Required corrected source meshes selected: 6/6")
    print("Runtime Unreal import/map/visual validation has not been performed.")

if __name__ == "__main__":
    main()
