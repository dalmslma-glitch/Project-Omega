# Run inside Unreal Editor 5.6 after ImportAllOmegaGLBAssets.py.
# Writes an evidence report for imported asset paths and Unreal asset classes.
# This audit does not validate pivots, skeleton compatibility, materials visually, animation playback, physics, or gameplay.
import json
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
MANIFEST_PATH = os.path.join(PROJECT_DIR, "Config", "VehicleAssetManifest.json")
REPORT_PATH = os.path.join(unreal.Paths.project_saved_dir(), "OmegaImportAudit.json")

CREW_TARGETS = {
    "infantry-soldier.glb": "/Game/Characters/Soldier/Infantry",
    "tank-crewman.glb": "/Game/Characters/Crew/TankCrewman",
    "military-pilot.glb": "/Game/Characters/Crew/MilitaryPilot",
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


def inspect_folder(label, source_file, destination, expected_kind):
    paths = unreal.EditorAssetLibrary.list_assets(
        destination, recursive=True, include_folder=False
    )
    rows = []
    counts = {}
    for path in paths:
        asset = unreal.EditorAssetLibrary.load_asset(path)
        if not asset:
            rows.append({"path": path, "load": "FAILED"})
            continue
        class_name = asset.get_class().get_name()
        counts[class_name] = counts.get(class_name, 0) + 1
        rows.append({"path": path, "class": class_name, "load": "OK"})

    if not rows:
        status = "NO_IMPORTED_ASSETS"
    elif expected_kind == "vehicle" and counts.get("StaticMesh", 0) == 0:
        status = "STATIC_MESH_NOT_CONFIRMED"
    elif expected_kind == "character" and counts.get("SkeletalMesh", 0) == 0:
        status = "SKELETAL_MESH_NOT_CONFIRMED"
    elif expected_kind == "character" and counts.get("Skeleton", 0) == 0:
        status = "SKELETON_ASSET_NOT_CONFIRMED"
    elif expected_kind == "character" and counts.get("AnimSequence", 0) == 0:
        status = "ANIMATION_CLIPS_NOT_CONFIRMED"
    else:
        status = "ASSETS_FOUND"

    unreal.log("[OMEGA Asset Audit] " + label + " | " + status +
               " | assets=" + str(len(rows)) + " | classes=" + json.dumps(counts))
    return {
        "label": label,
        "source_file": source_file,
        "destination": destination,
        "status": status,
        "asset_count": len(rows),
        "class_counts": counts,
        "assets": rows,
    }


def main():
    with open(MANIFEST_PATH, "r", encoding="utf-8") as handle:
        manifest = json.load(handle)

    results = []
    for vehicle in manifest.get("vehicles", []):
        source_file = vehicle.get("source_file")
        if not source_file:
            continue
        vehicle_id = vehicle["id"]
        results.append(inspect_folder(
            vehicle_id, source_file, "/Game/Vehicles/" + vehicle_id, "vehicle"
        ))

    for source_file, destination in CREW_TARGETS.items():
        results.append(inspect_folder(
            source_file, source_file, destination, "character"
        ))

    hard_failures = [
        row for row in results
        if row["status"] in ("NO_IMPORTED_ASSETS", "STATIC_MESH_NOT_CONFIRMED", "SKELETAL_MESH_NOT_CONFIRMED", "SKELETON_ASSET_NOT_CONFIRMED", "ANIMATION_CLIPS_NOT_CONFIRMED")
    ]
    rig_warnings = [
        row["label"] for row in results
        if row["status"] in ("SKELETAL_MESH_NOT_CONFIRMED", "SKELETON_ASSET_NOT_CONFIRMED", "ANIMATION_CLIPS_NOT_CONFIRMED")
    ]

    report = {
        "engine_target": "Unreal Engine 5.6",
        "report_type": "post_import_asset_inventory",
        "does_not_certify": [
            "skeleton compatibility",
            "animation playback",
            "node pivots and axes",
            "visual material quality",
            "collision and physics",
            "vehicle Blueprint assembly",
            "Android performance or packaging",
        ],
        "results": results,
        "hard_failures": [row["label"] for row in hard_failures],
        "rig_warnings": rig_warnings,
    }

    os.makedirs(os.path.dirname(REPORT_PATH), exist_ok=True)
    with open(REPORT_PATH, "w", encoding="utf-8") as handle:
        json.dump(report, handle, ensure_ascii=False, indent=2)

    unreal.log("[OMEGA Asset Audit] Report saved: " + REPORT_PATH)
    unreal.log("[OMEGA Asset Audit] Folders checked=" + str(len(results)) +
               "; hard failures=" + str(len(hard_failures)) +
               "; crew rig warnings=" + str(len(rig_warnings)))

    if hard_failures:
        raise RuntimeError("Imported asset audit found missing StaticMesh, SkeletalMesh, Skeleton, or AnimSequence assets. See " + REPORT_PATH)


main()
