# Run inside Unreal Editor 5.6 with Python Editor Script and Interchange enabled.
# Imports the nine additional user-provided squad character GLBs.
# The player-controlled commander remains infantry-soldier.glb; these are squad/NPC variants.
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
DESTINATIONS = {
    "desert-soldier.glb": "/Game/Characters/HumanSquad/DesertSoldier",
    "field-officer.glb": "/Game/Characters/HumanSquad/FieldOfficer",
    "jungle-scout.glb": "/Game/Characters/HumanSquad/JungleScout",
    "combat-engineer.glb": "/Game/Characters/HumanSquad/CombatEngineer",
    "combat-medic.glb": "/Game/Characters/HumanSquad/CombatMedic",
    "navy-sailor.glb": "/Game/Characters/HumanSquad/NavySailor",
    "paratrooper.glb": "/Game/Characters/HumanSquad/Paratrooper",
    "radio-operator.glb": "/Game/Characters/HumanSquad/RadioOperator",
    "winter-soldier.glb": "/Game/Characters/HumanSquad/WinterSoldier",
}

def import_character(filename, destination):
    source = os.path.join(PROJECT_DIR, filename)
    if not os.path.isfile(source) or os.path.getsize(source) < 1024:
        unreal.log_error("[OMEGA Squad Import] Missing or invalid source: " + filename)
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
        unreal.log_error("[OMEGA Squad Import] Interchange failed: " + filename)
        return False
    paths = [asset.get_path_name() for asset in imported_objects if asset]
    if not paths:
        paths = unreal.EditorAssetLibrary.list_assets(destination, recursive=True, include_folder=False)
    if not paths:
        unreal.log_error("[OMEGA Squad Import] No assets found after import: " + filename)
        return False
    class_counts = {}
    for path in paths:
        asset = unreal.EditorAssetLibrary.load_asset(path)
        if asset:
            kind = asset.get_class().get_name()
            class_counts[kind] = class_counts.get(kind, 0) + 1
    if class_counts.get("SkeletalMesh", 0) == 0 or class_counts.get("Skeleton", 0) == 0:
        unreal.log_error("[OMEGA Squad Import] SkeletalMesh/Skeleton not confirmed for " + filename + ": " + str(class_counts))
        return False
    unreal.EditorAssetLibrary.save_directory(destination, only_if_is_dirty=False, recursive=True)
    unreal.log("[OMEGA Squad Import] PASS " + filename + " -> " + destination + " | " + str(class_counts))
    return True

def main():
    passed = 0
    failed = 0
    for filename, destination in DESTINATIONS.items():
        try:
            if import_character(filename, destination):
                passed += 1
            else:
                failed += 1
        except Exception as exc:
            unreal.log_error("[OMEGA Squad Import] " + filename + " raised: " + str(exc))
            failed += 1
    unreal.log("[OMEGA Squad Import] Summary: passed=" + str(passed) + "; failed=" + str(failed))
    if failed:
        raise RuntimeError("One or more squad character GLBs failed import; inspect Output Log.")

main()
