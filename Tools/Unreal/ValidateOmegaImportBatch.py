#!/usr/bin/env python3
"""Static guard for truthful Unreal batch-import failure propagation.

This checks Python source structure only. It does not execute Unreal Editor,
Interchange imports, asset audits, gameplay, or Android packaging.
"""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
TOOLS = ROOT / "Tools" / "Unreal"


def require(text, marker, label):
    if marker not in text:
        raise SystemExit("FAIL: " + label + " is missing: " + marker)


def main():
    vehicle = (TOOLS / "ImportVehicleAssets.py").read_text(encoding="utf-8")
    crew = (TOOLS / "ImportOmegaCrewAssets.py").read_text(encoding="utf-8")
    squad = (TOOLS / "ImportOmegaSquadCharacters.py").read_text(encoding="utf-8")
    batch = (TOOLS / "ImportAllOmegaGLBAssets.py").read_text(encoding="utf-8")
    audit = (TOOLS / "AuditOmegaImportedAssets.py").read_text(encoding="utf-8")

    require(vehicle, "if failed_count:", "vehicle importer failure gate")
    require(vehicle, 'raise RuntimeError("Vehicle import failed', "vehicle importer exception")
    require(crew, "if failed:", "crew/pilot importer failure gate")
    require(crew, 'raise RuntimeError("Crew/pilot import failed', "crew/pilot importer exception")
    require(squad, "if failed:", "squad importer failure gate")
    require(squad, 'raise RuntimeError("One or more squad character GLBs failed import', "squad importer exception")

    require(batch, 'audit_ok = run_importer(AUDIT_SCRIPT', "post-import audit invocation")
    require(batch, "if vehicle_ok and infantry_ok and crew_ok and squad_ok else False",
            "audit must be skipped when any importer fails")
    require(batch, "except Exception as exc:", "batch exception handling")
    require(audit, 'counts.get("AnimSequence", 0) == 0', "character animation asset audit")
    require(audit, 'raise RuntimeError("Imported asset audit found missing StaticMesh', "audit hard-failure propagation")

    print("PASS: vehicle, crew, squad, and audit failures propagate through the batch runner.")
    print("NOTE: this is a static source check; Unreal Editor import and Android build remain untested.")


if __name__ == "__main__":
    main()
