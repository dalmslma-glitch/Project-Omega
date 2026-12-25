# Run inside Unreal Editor 5.6 with the Python Editor Script Plugin enabled.
# Supports GLB/glTF through Interchange and legacy FBX part kits.
# This imports source assets only; it does not assemble playable vehicle Blueprints.
import json, os, re, unreal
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

def import_fbx(filename, vehicle_id):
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
    unreal.log("Imported FBX part(s): " + ", ".join(imported))
    return True

def import_gltf(filename, vehicle_id):
    manager = unreal.InterchangeManager.get_interchange_manager_scripted()
    source_data = unreal.InterchangeManager.create_source_data(filename)
    params = unreal.ImportAssetParameters()
    params.is_automated = True
    params.replace_existing = True
    imported = manager.import_asset(DESTINATION_ROOT + "/" + vehicle_id, source_data, params)
    if not imported:
        unreal.log_error("Interchange GLB/glTF import failed: " + filename)
        return False
    names = [asset.get_path_name() for asset in imported if asset]
    unreal.log("Imported GLB/glTF objects: " + ", ".join(names))
    return bool(names)

def main():
    imported_count = failed_count = pending_count = 0
    for vehicle in load_manifest():
        vehicle_id = vehicle.get("id", "")
        if not VALID_ID.match(vehicle_id):
            unreal.log_error("Invalid vehicle ID: " + str(vehicle_id))
            failed_count += 1
            continue
        folder = os.path.join(SOURCE_ROOT, vehicle_id)
        if not os.path.isdir(folder):
            unreal.log_warning("PENDING licensed source assets: " + vehicle_id)
            pending_count += 1
            continue
        names = sorted(os.listdir(folder))
        gltf_files = [os.path.join(folder, n) for n in names if n.lower().endswith((".glb", ".gltf"))]
        fbx_by_stem = {os.path.splitext(n)[0]: os.path.join(folder, n) for n in names if n.lower().endswith(".fbx")}
        if gltf_files:
            unreal.EditorAssetLibrary.make_directory(DESTINATION_ROOT + "/" + vehicle_id)
            for filename in gltf_files:
                if import_gltf(filename, vehicle_id): imported_count += 1
                else: failed_count += 1
        if fbx_by_stem:
            missing = sorted(set(vehicle.get("required_parts", [])) - set(fbx_by_stem))
            if missing:
                unreal.log_error("Incomplete FBX kit " + vehicle_id + "; missing: " + ", ".join(missing))
                failed_count += 1
            else:
                unreal.EditorAssetLibrary.make_directory(DESTINATION_ROOT + "/" + vehicle_id)
                for filename in fbx_by_stem.values():
                    if import_fbx(filename, vehicle_id): imported_count += 1
                    else: failed_count += 1
        if not gltf_files and not fbx_by_stem:
            unreal.log_warning("No GLB/glTF/FBX source files found for " + vehicle_id)
            pending_count += 1
        unreal.EditorAssetLibrary.save_directory(DESTINATION_ROOT + "/" + vehicle_id, only_if_is_dirty=False, recursive=True)
    unreal.log("Vehicle import summary — imported source files: " + str(imported_count) + "; failed imports/kits: " + str(failed_count) + "; pending kits: " + str(pending_count) + ". Inspect node hierarchy, pivots, scale, collision, materials, LODs and mobile performance.")

main()
