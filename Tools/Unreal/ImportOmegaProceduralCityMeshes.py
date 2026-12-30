# PROJECT OMEGA — Import procedural city OBJ source meshes into Unreal Engine 5.6
# Run inside Unreal Editor with Python Editor Script Plugin and Interchange enabled.
# Source OBJ/MTL remain in AssetsSource/ProceduralCity. Corrected facade meshes are imported as separate suffixed assets; original imports are not overwritten.
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_DIR = os.path.join(PROJECT_DIR, "AssetsSource", "ProceduralCity")

# Keep source groups separated so architecture, street props and furnishings
# can be reviewed and replaced independently in the Unreal Content Browser.
ASSET_GROUPS = {
    "/Game/Worlds/ModularCity/Buildings": [
        "Residential_ThreeStorey_WindowOpeningsFixed.obj",
        "MarketShopfront_WindowOpeningsFixed.obj",
        "IndustrialWarehouse_FrontOpeningsFixed.obj",
        "MilitaryCheckpoint_GuardPassageOpen.obj",
        "Clinic_TwoStorey_WindowOpeningsFixed.obj",
        "Public_School_Block_FacadeOpeningsFixed.obj",
        "Apartment_FourStorey_WindowOpeningsFixed.obj",
        "Vehicle_Service_Garage_OpeningsFixed.obj",
    ],
    "/Game/Worlds/ModularCity/Props": [
        "Streetlight_Modular.obj",
        "TrafficSignal_Modular.obj",
        "JerseyBarrier_Modular.obj",
        "SidewalkCurb_Module.obj",
        "StreetBollard_Modular.obj",
    ],
    "/Game/Worlds/ModularCity/Architecture": [
        "Doorway_Assembly_Modular.obj",
        "Window_Assembly_Modular.obj",
        "Exterior_Staircase_Modular.obj",
        "SecurityFence_Module.obj",
        "BalconyRailing_Module.obj",
        "Roof_Parapet_Module.obj",
        "Wall_Panel_Modular.obj",
        "Structural_Column_Modular.obj",
    ],
    "/Game/Worlds/ModularCity/Interiors": [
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
    ],
}

def import_city_meshes():
    if not os.path.isdir(SOURCE_DIR):
        raise RuntimeError("Missing source mesh directory: " + SOURCE_DIR)

    tasks = []
    expected_assets = []
    for destination, filenames in ASSET_GROUPS.items():
        unreal.EditorAssetLibrary.make_directory(destination)
        for filename in filenames:
            source = os.path.join(SOURCE_DIR, filename)
            if not os.path.isfile(source):
                raise RuntimeError("Missing OBJ source: " + source)

            asset_name = os.path.splitext(filename)[0]
            task = unreal.AssetImportTask()
            task.set_editor_property("filename", source)
            task.set_editor_property("destination_path", destination)
            task.set_editor_property("destination_name", asset_name)
            task.set_editor_property("automated", True)
            task.set_editor_property("replace_existing", False)
            task.set_editor_property("save", True)
            tasks.append(task)
            expected_assets.append(destination + "/" + asset_name + "." + asset_name)

    if len(expected_assets) != 35:
        raise RuntimeError("Expected exactly 35 city source meshes; found %d." % len(expected_assets))

    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks(tasks)

    imported = []
    missing = []
    for asset_path in expected_assets:
        if unreal.EditorAssetLibrary.does_asset_exist(asset_path):
            imported.append(asset_path)
        else:
            missing.append(asset_path)

    unreal.log("[OMEGA OBJ Import] Imported assets found: %d/%d" % (len(imported), len(expected_assets)))
    for path in imported:
        unreal.log("[OMEGA OBJ Import] " + path)
    if missing:
        for path in missing:
            unreal.log_error("[OMEGA OBJ Import] Missing after import: " + path)
        raise RuntimeError("OBJ import incomplete. Inspect Interchange/OBJ importer messages.")

    for destination in ASSET_GROUPS:
        unreal.EditorAssetLibrary.save_directory(destination, only_if_is_dirty=False, recursive=True)
    return imported

import_city_meshes()
