# Run inside Unreal Editor 5.6 with Python Editor Script and Interchange enabled.
# Imports crew GLBs and requires a SkeletalMesh, Skeleton and compatible Idle/Walk/Run clips.
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
DESTINATIONS = {
    "tank-crewman.glb": "/Game/Characters/Crew/TankCrewman",
    "military-pilot.glb": "/Game/Characters/Crew/MilitaryPilot",
}
REQUIRED_CLIPS = {"Idle", "Walk", "Run"}


def import_character(filename, destination):
    source = os.path.join(PROJECT_DIR, filename)
    if not os.path.isfile(source) or os.path.getsize(source) < 1024:
        unreal.log_error("[OMEGA Crew Import] Missing or invalid source: " + filename)
        return False
    unreal.EditorAssetLibrary.make_directory(destination)
    manager = unreal.InterchangeManager.get_interchange_manager_scripted()
    source_data = unreal.InterchangeManager.create_source_data(source)
    params = unreal.ImportAssetParameters()
    params.is_automated = True
    params.replace_existing = True
    result = manager.import_asset(destination, source_data, params)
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
    paths.extend(unreal.EditorAssetLibrary.list_assets(destination, recursive=True, include_folder=False) or [])
    paths = sorted(set(paths))
    if not paths:
        unreal.log_error("[OMEGA Crew Import] No assets found after import: " + filename)
        return False

    meshes, skeletons, sequences = [], [], []
    for path in paths:
        asset = unreal.EditorAssetLibrary.load_asset(path)
        if not asset:
            continue
        kind = asset.get_class().get_name()
        if kind == "SkeletalMesh":
            meshes.append(asset)
        elif kind == "Skeleton":
            skeletons.append(asset)
        elif kind == "AnimSequence":
            sequences.append(asset)
    if not meshes or not skeletons:
        unreal.log_error("[OMEGA Crew Import] SkeletalMesh/Skeleton not confirmed: " + filename)
        return False

    mesh_skeleton = meshes[0].get_editor_property("skeleton")
    mesh_skeleton_path = mesh_skeleton.get_path_name() if mesh_skeleton else ""
    compatible = set()
    for sequence in sequences:
        sequence_skeleton = sequence.get_editor_property("skeleton")
        sequence_skeleton_path = sequence_skeleton.get_path_name() if sequence_skeleton else ""
        if mesh_skeleton_path and sequence_skeleton_path == mesh_skeleton_path:
            compatible.add(sequence.get_name())
    missing = sorted(REQUIRED_CLIPS - compatible)
    if missing:
        unreal.log_error("[OMEGA Crew Import] Missing compatible Idle/Walk/Run clips for " + filename + ": " + ", ".join(missing))
        return False
    unreal.EditorAssetLibrary.save_directory(destination, only_if_is_dirty=False, recursive=True)
    unreal.log("[OMEGA Crew Import] PASS " + filename + " | compatible clips=" + ", ".join(sorted(REQUIRED_CLIPS)))
    return True


def main():
    success = failed = 0
    for filename, destination in DESTINATIONS.items():
        try:
            if import_character(filename, destination):
                success += 1
            else:
                failed += 1
        except Exception as exc:
            unreal.log_error("[OMEGA Crew Import] Failed " + filename + ": " + str(exc))
            failed += 1
    unreal.log("[OMEGA Crew Import] Summary: passed=" + str(success) + "; failed=" + str(failed))
    if failed:
        raise RuntimeError("Crew/pilot import failed skeletal, Skeleton or locomotion validation for " + str(failed) + " source file(s).")


main()
