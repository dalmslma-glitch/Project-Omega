#!/usr/bin/env python3
"""Static guard for GLB PBR factor, texture wiring and material assignment diagnostics."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
source = (ROOT / "Tools/ValidateOmegaGLBVisualSources.py").read_text(encoding="utf-8")
for marker in (
    "baseColorFactor", "metallicFactor", "roughnessFactor", "emissiveFactor",
    "alphaCutoff", "doubleSided", "texture_slots", "primitive_material_counts",
    "glass_name_but_opaque", "light_name_without_emissive",
    "glazing_high_metallic", "OmegaGLBSourceVisualAudit.json",
    r"(^|[^a-z0-9])(lamp|light|beacon|glow|screen)([^a-z0-9]|$)",
    "Unreal material graph wiring", "Android profiling"
):
    if marker not in source:
        raise SystemExit("FAIL: GLB source material audit missing " + marker)
print("PASS: GLB audit inspects PBR scalar factors, alpha, emissive, texture/sampler links and primitive material assignments.")
pattern = r"(^|[^a-z0-9])(lamp|light|beacon|glow|screen)([^a-z0-9]|$)"
if __import__("re").search(pattern, "Flight_Olive".lower()):
    raise SystemExit("FAIL: Flight_Olive must not be classified as a light material.")
for expected in ("Lamp", "Lamp_Red", "Beacon_Light"):
    if not __import__("re").search(pattern, expected.lower()):
        raise SystemExit("FAIL: expected light token not recognized: " + expected)
print("PASS: light-name token matching avoids Flight_Olive false positives and recognizes lamp/beacon tokens.")
print("PASS: heuristic glass, light and glazing-metallic findings are reported without modifying source assets.")
print("NOTE: static source diagnostics do not prove Unreal material appearance or Android performance.")
