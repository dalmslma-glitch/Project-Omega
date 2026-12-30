#!/usr/bin/env python3
"""Validate OMEGA procedural city OBJ source meshes without Unreal."""
from pathlib import Path
import sys

FILES = [
    "Residential_ThreeStorey.obj",
    "MarketShopfront.obj",
    "IndustrialWarehouse.obj",
    "MilitaryCheckpoint.obj",
    "Clinic_TwoStorey.obj",
    "Public_School_Block.obj",
    "Apartment_FourStorey.obj",
    "Vehicle_Service_Garage.obj",
    "Streetlight_Modular.obj",
    "TrafficSignal_Modular.obj",
    "JerseyBarrier_Modular.obj",
    "SidewalkCurb_Module.obj",
    "StreetBollard_Modular.obj",
    "Doorway_Assembly_Modular.obj",
    "Window_Assembly_Modular.obj",
    "Exterior_Staircase_Modular.obj",
    "SecurityFence_Module.obj",
    "BalconyRailing_Module.obj",
    "Roof_Parapet_Module.obj",
    "Wall_Panel_Modular.obj",
    "Structural_Column_Modular.obj",
    "Interior_Door_Assembly.obj",
    "Ceiling_Light_Fixture.obj",
    "Kitchen_Counter_Module.obj",
    "Kitchen_Sink_Unit.obj",
    "Office_Desk_Modular.obj",
    "Dining_Table_Set.obj",
    "Storage_Cabinet_Modular.obj",
    "Bathroom_Fixture_Set.obj",
    "Barracks_Bunk_Bed.obj",
    "Military_Locker_Unit.obj",
    "Field_Equipment_Crate.obj",
    "Command_Radio_Console.obj",
    "Workshop_Bench.obj",
    "Server_Rack_Unit.obj",
]

def inspect(path):
    vertices = 0
    faces = 0
    materials = set()
    groups = 0
    bad_faces = []
    max_index = 0
    with path.open("r", encoding="utf-8") as stream:
        for line_no, raw in enumerate(stream, 1):
            line = raw.strip()
            if line.startswith("v "):
                parts = line.split()
                if len(parts) != 4:
                    bad_faces.append("line %d invalid vertex" % line_no)
                else:
                    try:
                        tuple(float(v) for v in parts[1:])
                        vertices += 1
                    except ValueError:
                        bad_faces.append("line %d nonnumeric vertex" % line_no)
            elif line.startswith("f "):
                parts = line.split()[1:]
                if len(parts) < 3:
                    bad_faces.append("line %d face has fewer than 3 vertices" % line_no)
                for token in parts:
                    try:
                        index = int(token.split("/")[0])
                        if index <= 0:
                            raise ValueError()
                        max_index = max(max_index, index)
                    except ValueError:
                        bad_faces.append("line %d invalid face index" % line_no)
                faces += 1
            elif line.startswith("usemtl "):
                materials.add(line.split(None, 1)[1])
            elif line.startswith("o "):
                groups += 1
    if vertices == 0 or faces == 0:
        bad_faces.append("mesh has no vertices or faces")
    if max_index > vertices:
        bad_faces.append("face references vertex beyond vertex table")
    mtl = path.with_suffix(".mtl")
    if not mtl.is_file():
        bad_faces.append("matching MTL file missing")
    else:
        mtl_text = mtl.read_text(encoding="utf-8")
        for material in materials:
            if "newmtl " + material not in mtl_text:
                bad_faces.append("material missing from MTL: " + material)
    return vertices, faces, materials, bad_faces

def main():
    root = Path(sys.argv[1] if len(sys.argv) > 1 else "AssetsSource/ProceduralCity")
    failed = False
    for name in FILES:
        path = root / name
        if not path.is_file():
            print("FAIL missing:", path)
            failed = True
            continue
        vertices, faces, materials, errors = inspect(path)
        if errors:
            failed = True
            for error in errors:
                print("FAIL", name, error)
        else:
            print("PASS", name, "vertices=%d faces=%d materials=%d" %
                  (vertices, faces, len(materials)))
    return 1 if failed else 0

if __name__ == "__main__":
    sys.exit(main())
