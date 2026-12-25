# Run inside Unreal Editor 5.6 with Python Editor Script and Interchange enabled.
# Imports the two user-uploaded GLB character sources from the project root.
# Source ingestion only: inspect the returned asset types and rig in the editor.
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
DESTINATIONS = {
    "tank-crewman.glb": "/Game/Characters/Crew/TankCrewman",
    "military-pilot.glb": "/Game/Characters/Crew/MilitaryPilot",
}

def import_character(filename, destination):
    source = os.path.join(PROJECT_DIR, filename)
    if not os.path.isfile(source):
        unreal.log_warning("[OMEGA Crew Import] Missing source: " + source)
        return False
    if os.path.getsize(source) < 1024:
        unreal.log_error("[OMEGA Crew Import] Source file is unexpectedly small: " + filename)
        return False
    unreal.EditorAssetLibrary.make_directory(destination)
    manager = unreal.InterchangeManager.get_interchange_manager_scripted()
    source_data = unreal.InterchangeManager.create_source_data(source)
    params = unreal.ImportAssetParameters()
    params.is_automated = True
    params.replace_existing = True
    result = manager.import_asset(destination, source_data, params)
    # Python reflection may expose the bool overload or (bool, imported_objects).
    if isinstance(result, tuple):
        succeeded = bool(result[0]) if result else False
        imported_objects = result[1] if len(result) > 1 else []
    else:
        succeeded = bool(result)
        imported_objects = []
    if not succeeded:
        unreal.log_error("[OMEGA Crew Import] Interchange failed for " + filename)
        return False
    paths = [asset.get_path_name() for asset in imported_objects if asset]
    if not paths:
        paths = unreal.EditorAssetLibrary.list_assets(
            destination, recursive=True, include_folder=False
        )
    if not paths:
        unreal.log_error("[OMEGA Crew Import] Import reported success but no assets were found for " + filename)
        return False
    unreal.log("[OMEGA Crew Import] " + filename + " -> " + ", ".join(paths))
    unreal.EditorAssetLibrary.save_directory(destination, only_if_is_dirty=False, recursive=True)
    return True

def main():
    success = 0
    failed = 0
    for filename, destination in DESTINATIONS.items():
        try:
            if import_character(filename, destination):
                success += 1
            else:
                failed += 1
        except Exception as exc:
            unreal.log_error("[OMEGA Crew Import] Failed " + filename + ": " + str(exc))
            failed += 1
    unreal.log("[OMEGA Crew Import] Summary: imported source files=" + str(success) + "; failed or missing=" + str(failed))
    unreal.log("[OMEGA Crew Import] This does not certify skeletal mesh type, skeleton compatibility, animation, or gameplay integration.")
    if failed:
        raise RuntimeError("Crew/pilot import failed for " + str(failed) + " source file(s); see Output Log.")

main()
