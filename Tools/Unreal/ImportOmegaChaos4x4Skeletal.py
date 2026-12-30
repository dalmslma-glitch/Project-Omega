# Run inside Unreal Editor 5.6 with Python Editor Script Plugin enabled.
# Imports the Blender-generated FBX as a new Skeletal Mesh and requests a Physics Asset.
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE = os.path.join(
    PROJECT_DIR, "AssetsSource", "Vehicles", "omega_mrap_4x4",
    "OmegaMRAP4x4_Chaos_Skeletal.fbx"
)
DESTINATION = "/Game/Vehicles/omega_mrap_4x4"
ASSET_NAME = "SK_OmegaMRAP4x4_Chaos"


def main():
    if not os.path.isfile(SOURCE):
        raise RuntimeError("Missing Blender output FBX: " + SOURCE)

    skeletal_path = DESTINATION + "/" + ASSET_NAME
    if unreal.EditorAssetLibrary.does_asset_exist(skeletal_path):
        raise RuntimeError("Refusing to overwrite existing asset: " + skeletal_path)

    task = unreal.AssetImportTask()
    task.filename = SOURCE
    task.destination_path = DESTINATION
    task.destination_name = ASSET_NAME
    task.automated = True
    task.replace_existing = False
    task.save = True

    options = unreal.FbxImportUI()
    options.import_mesh = True
    options.import_as_skeletal = True
    options.import_animations = False
    options.import_materials = True
    options.import_textures = True
    options.mesh_type_to_import = unreal.FBXImportType.FBXIT_SKELETAL_MESH
    options.create_physics_asset = True
    task.options = options

    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
    imported = list(task.imported_object_paths)
    if not imported:
        raise RuntimeError("Skeletal FBX import produced no assets; inspect the Unreal Output Log.")

    unreal.log("Omega Chaos 4x4 skeletal import results:")
    for asset_path in imported:
        unreal.log("  " + asset_path)
    unreal.log_warning(
        "Import only: verify wheel bones, generated Physics Asset, chassis collision, "
        "wheel pivots and scale; then create the Wheel Controller Animation Blueprint."
    )


main()
