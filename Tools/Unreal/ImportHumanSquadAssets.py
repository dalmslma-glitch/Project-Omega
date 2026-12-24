# Run inside Unreal Editor with Python Editor Script Plugin enabled.
# Expected source layout:
#   ProjectOmega/AssetsSource/HumanSquad/Soldier.fbx
#   ProjectOmega/AssetsSource/HumanSquad/Animations/*.fbx  (optional)
#
# The script imports assets into /Game/Characters/HumanSquad.
# It does not download third-party assets or grant their licenses.

import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_ROOT = os.path.join(PROJECT_DIR, "AssetsSource", "HumanSquad")
MESH_FILE = os.path.join(SOURCE_ROOT, "Soldier.fbx")
ANIMATION_DIR = os.path.join(SOURCE_ROOT, "Animations")
DESTINATION = "/Game/Characters/HumanSquad"
MESH_ASSET_NAME = "SK_HumanSoldier"


def run_import(filename, destination_name, import_options):
    task = unreal.AssetImportTask()
    task.filename = filename
    task.destination_path = DESTINATION
    task.destination_name = destination_name
    task.automated = True
    task.replace_existing = True
    task.save = True
    task.options = import_options
    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
    return list(task.imported_object_paths)


def main():
    if not os.path.isfile(MESH_FILE):
        unreal.log_error(
            "Human squad FBX missing. Place the licensed character file at: " + MESH_FILE
        )
        return

    unreal.EditorAssetLibrary.make_directory(DESTINATION)

    mesh_options = unreal.FbxImportUI()
    mesh_options.import_mesh = True
    mesh_options.import_as_skeletal = True
    mesh_options.import_animations = True
    mesh_options.import_materials = True
    mesh_options.import_textures = True
    mesh_options.mesh_type_to_import = unreal.FBXImportType.FBXIT_SKELETAL_MESH

    imported_paths = run_import(MESH_FILE, MESH_ASSET_NAME, mesh_options)
    skeleton_path = next(
        (path for path in imported_paths if path.endswith("_Skeleton")),
        None
    )
    if not skeleton_path:
        unreal.log_error(
            "FBX import did not return a Skeleton asset. Check the FBX rig and import log."
        )
        return

    skeleton = unreal.load_asset(skeleton_path)
    if not skeleton:
        unreal.log_error("Could not load imported skeleton: " + skeleton_path)
        return

    if os.path.isdir(ANIMATION_DIR):
        for filename in sorted(os.listdir(ANIMATION_DIR)):
            if not filename.lower().endswith(".fbx"):
                continue
            animation_file = os.path.join(ANIMATION_DIR, filename)
            animation_options = unreal.FbxImportUI()
            animation_options.import_mesh = False
            animation_options.import_as_skeletal = True
            animation_options.import_animations = True
            animation_options.import_materials = False
            animation_options.import_textures = False
            animation_options.skeleton = skeleton
            run_import(
                animation_file,
                os.path.splitext(filename)[0],
                animation_options
            )

    unreal.EditorAssetLibrary.save_directory(DESTINATION, only_if_is_dirty=False, recursive=True)
    unreal.log("Human squad asset import finished. Review skeleton, materials, scale, and animation retargeting.")


main()
