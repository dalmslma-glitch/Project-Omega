# Run inside Unreal Editor 5.6 with the Python Editor Script Plugin enabled.
# Imports manifest-approved FBX parts as Static Meshes under /Game/Vehicles/<vehicle_id>.
# This does not create vehicle Blueprints, physics, animation, or an Android build.
import json
import os
import re
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_ROOT = os.path.join(PROJECT_DIR, "AssetsSource", "Vehicles")
MANIFEST_PATH = os.path.join(PROJECT_DIR, "Config", "VehicleAssetManifest.json")
DESTINATION_ROOT = "/Game/Vehicles"
VALID_ID = re.compile(r"^[A-Za-z0-9_]+$")


def load_manifest():
    if not os.path.isfile(MANIFEST_PATH):
        raise RuntimeError("Vehicle manifest not found: " + MANIFEST_PATH)
    with open(MANIFEST_PATH, "r", encoding="utf-8") as handle:
        manifest = json.load(handle)
    if manifest.get("schema_version") != 1 or not manifest.get("vehicles"):
        raise RuntimeError("Invalid or empty vehicle asset manifest")
    return manifest["vehicles"]


def import_static_mesh(filename, vehicle_id):
    task = unreal.AssetImportTask()
    task.filename = filename
    task.destination_path = DESTINATION_ROOT + "/" + vehicle_id
    task.destination_name = os.path.splitext(os.path.basename(filename))[0]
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
        unreal.log_error("FBX import produced no asset: " + filename)
        return False
    unreal.log("Imported vehicle part(s): " + ", ".join(imported))
    return True


def main():
    vehicles = load_manifest()
    if not os.path.isdir(SOURCE_ROOT):
        unreal.log_warning("No vehicle source folder found: " + SOURCE_ROOT)
        return
    imported_count = 0
    failed_count = 0
    pending_count = 0
    for vehicle in vehicles:
        vehicle_id = vehicle.get("id", "")
        if not VALID_ID.match(vehicle_id):
            unreal.log_error("Invalid vehicle ID in manifest: " + str(vehicle_id))
            failed_count += 1
            continue
        folder = os.path.join(SOURCE_ROOT, vehicle_id)
        if not os.path.isdir(folder):
            unreal.log_warning("PENDING licensed source assets: " + vehicle_id)
            pending_count += 1
            continue
        fbx_by_stem = {}
        for name in sorted(os.listdir(folder)):
            if name.lower().endswith(".fbx"):
                fbx_by_stem[os.path.splitext(name)[0]] = os.path.join(folder, name)
        missing = sorted(set(vehicle.get("required_parts", [])) - set(fbx_by_stem))
        if missing:
            unreal.log_error("Incomplete kit " + vehicle_id + "; missing: " + ", ".join(missing))
            failed_count += 1
            continue
        if not fbx_by_stem:
            unreal.log_warning("No FBX files found for " + vehicle_id)
            pending_count += 1
            continue
        unreal.EditorAssetLibrary.make_directory(DESTINATION_ROOT + "/" + vehicle_id)
        for filename in fbx_by_stem.values():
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
        "Vehicle import summary — imported parts: " + str(imported_count) +
        "; failed kits/parts: " + str(failed_count) +
        "; pending licensed kits: " + str(pending_count) +
        ". Verify pivots, scale, collision, materials, LODs and mobile performance."
    )


main()
