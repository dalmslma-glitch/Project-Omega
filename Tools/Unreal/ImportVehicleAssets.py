# Run inside Unreal Editor with the Python Editor Script Plugin enabled.
#
# Expected source layout:
#   ProjectOmega/AssetsSource/Vehicles/<VehicleId>/*.fbx
#
# Each FBX is imported as a Static Mesh into:
#   /Game/Vehicles/<VehicleId>
#
# Use descriptive file names, for example:
#   Body.fbx, Turret.fbx, Wheel_FL.fbx, Wheel_FR.fbx, Rotor_Main.fbx
#
# This is an asset-ingestion helper only. It does not create vehicle physics,
# skeletal rigs, seats, animation blueprints, gameplay Pawns, or Android builds.
# Only import assets whose license permits use in this project.

import os
import re
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_ROOT = os.path.join(PROJECT_DIR, "AssetsSource", "Vehicles")
DESTINATION_ROOT = "/Game/Vehicles"
VALID_ID = re.compile(r"^[A-Za-z0-9_]+$")


def import_static_mesh(filename, vehicle_id):
    destination = DESTINATION_ROOT + "/" + vehicle_id
    asset_name = os.path.splitext(os.path.basename(filename))[0]

    task = unreal.AssetImportTask()
    task.filename = filename
    task.destination_path = destination
    task.destination_name = asset_name
    task.automated = True
    task.replace_existing = True
    task.save = True

    options = unreal.FbxImportUI()
    options.import_mesh = True
    options.import_as_skeletal = False
    options.import_animations = False
    options.import_materials = True
    options.import_textures = True
    options.mesh_type_to_import = unreal.FBXImportType.FBXIT_STATIC_MESH
    task.options = options

    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
    imported = list(task.imported_object_paths)
    if not imported:
        unreal.log_error("Vehicle FBX import produced no asset: " + filename)
        return False

    unreal.log("Imported vehicle asset(s): " + ", ".join(imported))
    return True


def main():
    if not os.path.isdir(SOURCE_ROOT):
        unreal.log_warning(
            "No vehicle source folder found. Add licensed FBX files under: "
            + SOURCE_ROOT
        )
        return

    imported_count = 0
    failed_count = 0

    for vehicle_id in sorted(os.listdir(SOURCE_ROOT)):
        vehicle_folder = os.path.join(SOURCE_ROOT, vehicle_id)
        if not os.path.isdir(vehicle_folder):
            continue
        if not VALID_ID.match(vehicle_id):
            unreal.log_warning("Skipping invalid vehicle folder name: " + vehicle_id)
            continue

        fbx_files = [
            os.path.join(vehicle_folder, name)
            for name in sorted(os.listdir(vehicle_folder))
            if name.lower().endswith(".fbx")
        ]
        if not fbx_files:
            unreal.log_warning("No FBX files found for vehicle: " + vehicle_id)
            continue

        unreal.EditorAssetLibrary.make_directory(
            DESTINATION_ROOT + "/" + vehicle_id
        )
        for filename in fbx_files:
            if import_static_mesh(filename, vehicle_id):
                imported_count += 1
            else:
                failed_count += 1

        unreal.EditorAssetLibrary.save_directory(
            DESTINATION_ROOT + "/" + vehicle_id,
            only_if_is_dirty=False,
            recursive=True
        )

    unreal.log(
        "Vehicle asset import finished. Imported files: "
        + str(imported_count)
        + "; failed files: "
        + str(failed_count)
        + ". Review scale, pivots, collision, materials, LODs and mobile cost."
    )


main()
