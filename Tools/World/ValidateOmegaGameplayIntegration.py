"""Validate source-level gameplay integration references for PROJECT OMEGA."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "Config" / "OmegaGameplayIntegrationManifest.json"


def validate():
    errors = []
    if not MANIFEST.is_file():
        raise SystemExit("Missing gameplay integration manifest")
    data = json.loads(MANIFEST.read_text(encoding="utf-8"))
    for system in data.get("systems", []):
        for relative in system.get("source", []):
            if not (ROOT / relative).is_file():
                errors.append("missing system source: " + relative)
    for binding in data.get("asset_bindings", []):
        if not (ROOT / binding["source"]).is_file():
            errors.append("missing asset source: " + binding["source"])
    generator = ROOT / "Tools" / "Unreal" / "GenerateOperationZeroTrainingGreybox.py"
    population = ROOT / "Tools" / "Unreal" / "PopulateOperationZeroGameplayActors.py"
    if not generator.is_file():
        errors.append("missing Operation Zero generator")
    if not population.is_file():
        errors.append("missing Operation Zero actor population script")
    status = data.get("status", "")
    if not status.endswith("_NOT_RUNTIME_VERIFIED"):
        errors.append("unsafe status: source integration must remain explicitly not runtime verified")
    if errors:
        raise SystemExit("\n".join(errors))
    print("PASS: gameplay integration manifest, system source references, asset bindings and Operation Zero scripts")
    print("NOTE: source audit only; Unreal compile, map generation and runtime remain unverified")


if __name__ == "__main__":
    validate()
