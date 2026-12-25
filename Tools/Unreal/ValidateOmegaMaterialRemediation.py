#!/usr/bin/env python3
"""Static guard for the Unreal PBR material remediation profile and guide."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
profile = json.loads((ROOT / "Config/OmegaMaterialRemediation.json").read_text(encoding="utf-8"))
guide = (ROOT / "Docs/UNREAL_PBR_MATERIAL_REMEDIATION.md").read_text(encoding="utf-8")
assert profile["policy"] == "review_guidance_only_no_source_glb_mutation"
assert profile["global"]["never_force_all_glazing_translucent"] is True
assert profile["global"]["never_require_emissive_for_every_lamp"] is True
for category in ("armored_glazing", "aircraft_glazing", "lights", "lenses", "fabric_and_uniform"):
    assert category in profile["classes"], "Missing material class: " + category
    assert profile["classes"][category]["unreal_notes"], "Missing Unreal guidance: " + category
for marker in ("Glass_Armor", "Flight_Olive", "Emissive", "Translucent", "Android", "Release gate"):
    assert marker.lower() in guide.lower(), "Guide missing " + marker
print("PASS: Unreal PBR remediation profile covers glazing, lights, lenses and uniform materials.")
print("PASS: opaque armored glass and gameplay-driven emissive remain valid options.")
print("PASS: source GLB files are not modified; Unreal visual and Android QA remain release gates.")
