#!/usr/bin/env python3
"""Validate the PROJECT OMEGA naturalistic world art-direction contract."""
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CONFIG = ROOT / "Config/OmegaWorldArtDirection.json"
GUIDE = ROOT / "Docs/NATURALISTIC_WORLD_ART_DIRECTION.md"
HEX = re.compile(r"^#[0-9A-Fa-f]{6}$")


def main():
    spec = json.loads(CONFIG.read_text(encoding="utf-8"))
    guide = GUIDE.read_text(encoding="utf-8")
    assert spec["direction"] == "photorealistic_natural_cinematic"
    assert spec["status"] == "approved_art_direction_policy_not_a_rendered_or_imported_asset_claim"
    palettes = spec["palettes"]
    required = {
        "forest", "mediterranean_countryside", "desert", "mountain",
        "coast_and_water", "urban_stone_and_concrete", "military_materials",
        "sky_and_atmosphere"
    }
    assert required.issubset(palettes), "Missing required environment palette"
    for name, palette in palettes.items():
        assert palette.get("description"), f"{name}: missing palette description"
        colors = palette.get("colors", {})
        assert len(colors) >= 5, f"{name}: palette must contain at least five anchors"
        for token, value in colors.items():
            assert HEX.fullmatch(value), f"{name}.{token}: invalid sRGB hex {value}"
        assert palette.get("avoid"), f"{name}: missing anti-pattern guidance"
    assert len(spec["global_rules"]) >= 8
    assert len(spec["dynamic_conditions"]) >= 7
    assert len(spec["material_families"]) >= 7
    for marker in (
        "PBR", "Android", "golden hour", "Armored glazing", "Release gate",
        "does not create or recolor assets"
    ):
        assert marker.lower() in guide.lower(), f"Guide missing {marker}"
    mobile = json.loads((ROOT / "Config/OmegaMobileVisualQuality.json").read_text(encoding="utf-8"))
    assert spec["mobile_rendering"]["texture_policy_ref"] == "Config/OmegaMobileVisualQuality.json"
    assert spec["mobile_rendering"]["pbr_remediation_ref"] == "Config/OmegaMaterialRemediation.json"
    assert mobile["materials"]["workflow"] == "PBR"
    print("PASS: eight environment palettes and naturalistic color tokens are valid.")
    print("PASS: material, lighting, weather and Android art-direction gates are present.")
    print("NOTE: this validates policy data only; Unreal rendering and device QA remain required.")


if __name__ == "__main__":
    main()
