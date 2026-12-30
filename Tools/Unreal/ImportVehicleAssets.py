# Run inside Unreal Editor 5.6 with Python Editor Script and Interchange plugins enabled.
# Imports manifest-mapped root GLB/glTF files and legacy per-vehicle FBX/GLB folders.
# This is source ingestion only; it does not create playable vehicle Blueprints.
import json, os, re, unreal
PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_ROOT = os.path.join(PROJECT_DIR, "AssetsSource", "Vehicles")
REPOSITORY_ROOT = os.path.abspath(PROJECT_DIR)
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
    result = manager.import_asset(DESTINATION_ROOT + "/" + vehicle_id, source_data, params)
    # Depending on the reflected overload, Python may return bool or (bool, objects).
    if isinstance(result, tuple):
        succeeded = bool(result[0]) if result else False
        imported_objects = result[1] if len(result) > 1 else []
    else:
        succeeded = bool(result)
        imported_objects = []
    if not succeeded:
        unreal.log_error("Interchange GLB/glTF import failed: " + filename)
        return False
    names = [asset.get_path_name() for asset in imported_objects if asset]
    if not names:
        names = unreal.EditorAssetLibrary.list_assets(
            DESTINATION_ROOT + "/" + vehicle_id, recursive=True, include_folder=False
        )
    if not names:
        unreal.log_error("Interchange reported success but no assets were found in " + vehicle_id)
        return False
    unreal.log("Imported/updated GLB/glTF assets: " + ", ".join(names))
    return True

def import_vehicle_file(filename, vehicle_id):
    unreal.EditorAssetLibrary.make_directory(DESTINATION_ROOT + "/" + vehicle_id)
    extension = os.path.splitext(filename)[1].lower()
    if extension in (".glb", ".gltf"):
        return import_gltf(filename, vehicle_id)
    if extension == ".fbx":
        return import_fbx(filename, vehicle_id)
    unreal.log_warning("Unsupported vehicle source: " + filename)
    return False

def main():
    imported_count = failed_count = pending_count = 0
    for vehicle in load_manifest():
        vehicle_id = vehicle.get("id", "")
        if not VALID_ID.match(vehicle_id):
            unreal.log_error("Invalid vehicle ID: " + str(vehicle_id))
            failed_count += 1
            continue
        found_files = []
        # Uploaded phone assets currently live in repository root; manifest maps each exact filename.
        root_filename = vehicle.get("source_file")
        if root_filename:
            root_path = os.path.join(REPOSITORY_ROOT, root_filename)
            if os.path.isfile(root_path):
                found_files.append(root_path)
            else:
                # Existing phone-uploaded GLBs are stored with the Godot intake assets.
                godot_asset_path = os.path.join(
                    REPOSITORY_ROOT, "Godot", "ProjectOmegaGodot", "Assets", root_filename
                )
                if os.path.isfile(godot_asset_path):
                    found_files.append(godot_asset_path)
        # Keep support for organized source folders and FBX kits.
        folder = os.path.join(SOURCE_ROOT, vehicle_id)
        if os.path.isdir(folder):
            for name in sorted(os.listdir(folder)):
                if name.lower().endswith((".glb", ".gltf", ".fbx")):
                    path = os.path.join(folder, name)
                    if path not in found_files:
                        found_files.append(path)
        if not found_files:
            unreal.log_warning("PENDING source file: " + vehicle_id)
            pending_count += 1
            continue
        for filename in found_files:
            if import_vehicle_file(filename, vehicle_id):
                imported_count += 1
            else:
                failed_count += 1
        unreal.EditorAssetLibrary.save_directory(DESTINATION_ROOT + "/" + vehicle_id, only_if_is_dirty=False, recursive=True)
    unreal.log("Vehicle import summary — imported source files: " + str(imported_count) + "; failed imports: " + str(failed_count) + "; pending assets: " + str(pending_count) + ". Inspect node hierarchy, pivots, scale, collision, materials, LODs and mobile performance.")
    if failed_count:
        raise RuntimeError("Vehicle import failed for " + str(failed_count) + " source file(s); see Output Log.")

main()
