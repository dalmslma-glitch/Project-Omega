#!/usr/bin/env python3
"""Static checks for the OMEGA Unreal interior showcase generator."""
from pathlib import Path
import sys

EXPECTED_MESHES = [
    "Interior_Door_Assembly", "Ceiling_Light_Fixture",
    "Kitchen_Counter_Module", "Kitchen_Sink_Unit",
    "Office_Desk_Modular", "Dining_Table_Set",
    "Storage_Cabinet_Modular", "Bathroom_Fixture_Set",
    "Barracks_Bunk_Bed", "Military_Locker_Unit",
    "Field_Equipment_Crate", "Command_Radio_Console",
    "Workshop_Bench", "Server_Rack_Unit",
]

def main():
    root = Path(__file__).resolve().parents[2]
    generator_path = root / "Tools/Unreal/GenerateOmegaInteriorShowcase.py"
    importer_path = root / "Tools/Unreal/ImportOmegaProceduralCityMeshes.py"
    errors = []
    if not generator_path.is_file():
        errors.append("interior showcase generator is missing")
    if not importer_path.is_file():
        errors.append("procedural city importer is missing")
    if errors:
        for error in errors:
            print("FAIL:", error)
        return 1

    generator = generator_path.read_text(encoding="utf-8")
    importer = importer_path.read_text(encoding="utf-8")
    for name in EXPECTED_MESHES:
        if name not in generator:
            errors.append("generator does not require/place mesh: " + name)
        if name + ".obj" not in importer:
            errors.append("importer does not include source mesh: " + name)
    for token in (
        "Refusing to overwrite existing level", "new_level(LEVEL_PATH)",
        "save_current_level()", "NavMeshBoundsVolume",
        "Barracks bay", "Command bay", "Shared service bay",
        "Interior_Front_Wall_Left", "Interior_Front_Wall_Right",
        "Interior_Front_Door_Lintel", "Interior_Rear_Wall",
        'Interior_Front_Wall_Left", -6.5, -9.0, 2.0, 11.0',
        'Interior_Front_Wall_Right", 6.5, -9.0, 2.0, 11.0',
        "set_collision_profile_name(\"BlockAll\")",
    ):
        if token not in generator:
            errors.append("generator missing required safety/production feature: " + token)
    if "L_OmegaInteriorShowcase" not in generator:
        errors.append("dedicated interior showcase level path is missing")

    if errors:
        for error in errors:
            print("FAIL:", error)
        return 1
    print("PASS: dedicated non-overwriting Unreal interior showcase generator")
    print("PASS: all 14 imported interior source meshes are required and placed")
    print("PASS: room shell, functional bays, collision setup, NavMesh and save gate")
    print("NOTE: static checks do not prove Unreal import, visual fit, walkability or Android runtime.")
    return 0

if __name__ == "__main__":
    sys.exit(main())
