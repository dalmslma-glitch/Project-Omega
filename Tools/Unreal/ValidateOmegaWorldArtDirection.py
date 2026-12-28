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
    region_ids = {
        "SY_DAMASCUS_METRO", "SY_HOMS_REGION", "SY_ALEPPO_METRO", "SY_LATAKIA_REGION",
        "SY_RURAL_DAMASCUS", "SY_HAMA_REGION", "SY_TARTUS_REGION", "SY_IDLIB_REGION",
        "SY_DEIR_EZ_ZOR_REGION", "SY_RAQAA_REGION", "SY_HASAKAH_REGION", "SY_DARAA_REGION",
        "SY_SUWAYDA_REGION", "SY_QUNEITRA_REGION"
    }
    assert set(spec["region_profiles"]) == region_ids, "Every Syrian region must have one visual profile"
    for region_id, profile_ids in spec["region_profiles"].items():
        assert profile_ids and all(profile_id in palettes for profile_id in profile_ids), f"{region_id}: unknown palette"
    manifest = json.loads((ROOT / "Config/WorldRegionManifest.json").read_text(encoding="utf-8"))
    manifest_profiles = {region["id"]: region.get("visual_profile_id") for region in manifest["regions"]}
    assert set(manifest_profiles) == region_ids, "World manifest region coverage mismatch"
    assert all(value in region_ids for value in manifest_profiles.values()), "Invalid regional visual profile ID"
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
