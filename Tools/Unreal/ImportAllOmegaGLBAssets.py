# Run this single script inside Unreal Editor 5.6.
# Requires the Python Editor Script Plugin and Interchange framework/plugin.
# Imports the ten mapped vehicle/aircraft GLBs, player infantry, tank crewman and pilot.
# It does not create vehicle Blueprints, configure physics, or certify gameplay readiness.
import json
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
MANIFEST = os.path.join(PROJECT_DIR, "Config", "VehicleAssetManifest.json")
VEHICLE_IMPORTER = os.path.join(PROJECT_DIR, "Tools", "Unreal", "ImportVehicleAssets.py")
CREW_IMPORTER = os.path.join(PROJECT_DIR, "Tools", "Unreal", "ImportOmegaCrewAssets.py")
SQUAD_IMPORTER = os.path.join(PROJECT_DIR, "Tools", "Unreal", "ImportOmegaSquadCharacters.py")
HUMAN_IMPORTER = os.path.join(PROJECT_DIR, "Tools", "Unreal", "ImportHumanSquadAssets.py")
AUDIT_SCRIPT = os.path.join(PROJECT_DIR, "Tools", "Unreal", "AuditOmegaImportedAssets.py")
VISUAL_QUALITY_AUDIT_SCRIPT = os.path.join(PROJECT_DIR, "Tools", "Unreal", "AuditOmegaMobileVisualQuality.py")
VISUAL_QUALITY_SPEC = os.path.join(PROJECT_DIR, "Config", "OmegaMobileVisualQuality.json")
CREW_FILES = ("tank-crewman.glb", "military-pilot.glb")
SQUAD_FILES = ("desert-soldier.glb", "field-officer.glb", "jungle-scout.glb", "combat-engineer.glb", "combat-medic.glb", "navy-sailor.glb", "paratrooper.glb", "radio-operator.glb", "winter-soldier.glb")


def preflight():
    required = [MANIFEST, VEHICLE_IMPORTER, CREW_IMPORTER, SQUAD_IMPORTER, HUMAN_IMPORTER, AUDIT_SCRIPT, VISUAL_QUALITY_AUDIT_SCRIPT, VISUAL_QUALITY_SPEC]
    required.append(os.path.join(PROJECT_DIR, "infantry-soldier.glb"))
    required.extend(os.path.join(PROJECT_DIR, name) for name in CREW_FILES + SQUAD_FILES)
    missing = [path for path in required if not os.path.isfile(path)]
    if missing:
        for path in missing:
            unreal.log_error("[OMEGA Batch Import] Missing required file: " + path)
        return False

    with open(MANIFEST, "r", encoding="utf-8") as handle:
        manifest = json.load(handle)
    mapped = [
        vehicle["source_file"]
        for vehicle in manifest.get("vehicles", [])
        if vehicle.get("source_file")
    ]
    missing_models = [
        name for name in mapped
        if not os.path.isfile(os.path.join(PROJECT_DIR, name))
    ]
    if missing_models:
        for name in missing_models:
            unreal.log_error("[OMEGA Batch Import] Missing mapped model: " + name)
        return False

    if not hasattr(unreal, "InterchangeManager"):
        unreal.log_error("[OMEGA Batch Import] Interchange Python API is unavailable.")
        return False
    unreal.log("[OMEGA Batch Import] Preflight passed: " +
               str(len(mapped) + len(CREW_FILES) + len(SQUAD_FILES) + 1) + " mapped GLB sources found (including player infantry).")
    return True


def run_importer(path, label):
    unreal.log("[OMEGA Batch Import] Starting " + label)
    try:
        with open(path, "r", encoding="utf-8") as handle:
            source = handle.read()
        exec(compile(source, path, "exec"), {"__file__": path, "__name__": "__omega_import__"})
        unreal.log("[OMEGA Batch Import] Finished " + label +
                   "; review the detailed importer summary above.")
        return True
    except Exception as exc:
        unreal.log_error("[OMEGA Batch Import] " + label + " raised: " + str(exc))
        return False


def main():
    if not preflight():
        unreal.log_error("[OMEGA Batch Import] Aborted before import; fix missing files/API first.")
        return
    vehicle_ok = run_importer(VEHICLE_IMPORTER, "vehicles and aircraft")
    infantry_ok = run_importer(HUMAN_IMPORTER, "playable infantry soldier")
    crew_ok = run_importer(CREW_IMPORTER, "tank crew and pilot")
    squad_ok = run_importer(SQUAD_IMPORTER, "nine additional squad characters")
    audit_ok = run_importer(AUDIT_SCRIPT, "post-import asset audit") if vehicle_ok and infantry_ok and crew_ok and squad_ok else False
    visual_quality_ok = run_importer(VISUAL_QUALITY_AUDIT_SCRIPT, "mobile 3D visual-quality inventory") if vehicle_ok and infantry_ok and crew_ok and squad_ok and audit_ok else False
    if vehicle_ok and infantry_ok and crew_ok and squad_ok and audit_ok and visual_quality_ok:
        unreal.log("[OMEGA Batch Import] Import scripts and post-import inventory audit completed. Review OmegaImportAudit.json and OmegaMobileVisualQualityAudit.json; inspect PBR graphs, LODs, pivots, collision, lighting and gameplay in the editor.")
    else:
        unreal.log_error("[OMEGA Batch Import] Vehicle, infantry, crew, squad import, asset audit or mobile visual-quality inventory reported a failure. Review Output Log and Saved/OmegaImportAudit.json.")


main()
