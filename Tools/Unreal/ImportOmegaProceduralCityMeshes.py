# PROJECT OMEGA — Import procedural city OBJ source meshes into Unreal Engine 5.6
# Run inside Unreal Editor with Python Editor Script Plugin and Interchange enabled.
# Source OBJ/MTL remain in AssetsSource/ProceduralCity; this script does not overwrite assets.
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_DIR = os.path.join(PROJECT_DIR, "AssetsSource", "ProceduralCity")
DESTINATION = "/Game/Worlds/ModularCity/Interiors"
EXPECTED = [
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

def import_city_meshes():
    if not os.path.isdir(SOURCE_DIR):
        raise RuntimeError("Missing source mesh directory: " + SOURCE_DIR)
    unreal.EditorAssetLibrary.make_directory(DESTINATION)
    tasks = []
    for filename in EXPECTED:
        source = os.path.join(SOURCE_DIR, filename)
        if not os.path.isfile(source):
            raise RuntimeError("Missing OBJ source: " + source)
        task = unreal.AssetImportTask()
        task.set_editor_property("filename", source)
        task.set_editor_property("destination_path", DESTINATION)
        task.set_editor_property("destination_name", os.path.splitext(filename)[0])
        task.set_editor_property("automated", True)
        task.set_editor_property("replace_existing", False)
        task.set_editor_property("save", True)
        tasks.append(task)
    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks(tasks)
    imported = []
    missing = []
    for filename in EXPECTED:
        asset_name = os.path.splitext(filename)[0]
        asset_path = DESTINATION + "/" + asset_name + "." + asset_name
        if unreal.EditorAssetLibrary.does_asset_exist(asset_path):
            imported.append(asset_path)
        else:
            missing.append(asset_path)
    unreal.log("[OMEGA OBJ Import] Imported assets found: %d/%d" % (len(imported), len(EXPECTED)))
    for path in imported:
        unreal.log("[OMEGA OBJ Import] " + path)
    if missing:
        for path in missing:
            unreal.log_error("[OMEGA OBJ Import] Missing after import: " + path)
        raise RuntimeError("OBJ import incomplete. Inspect Interchange/OBJ importer messages.")
    unreal.EditorAssetLibrary.save_directory(DESTINATION, only_if_is_dirty=False, recursive=True)
    return imported

import_city_meshes()
