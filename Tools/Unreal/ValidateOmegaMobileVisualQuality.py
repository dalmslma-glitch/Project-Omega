#!/usr/bin/env python3
"""Static checks for the PROJECT OMEGA fully-3D mobile visual quality policy."""
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]


def require(text, marker, label):
    if marker not in text:
        raise SystemExit("FAIL: " + label + " missing: " + marker)


def main():
    spec = json.loads((ROOT / "Config/OmegaMobileVisualQuality.json").read_text(encoding="utf-8"))
    assert spec["rendering_direction"] == "fully_3d_realistic"
    assert spec["materials"]["workflow"] == "PBR"
    assert spec["textures"]["default_max_dimension"] == 2048
    assert spec["textures"]["hero_asset_max_dimension"] == 4096
    assert spec["geometry"]["require_lod_for_mobile_release"] is True
    assert spec["geometry"]["require_no_flat_character_sprites"] is True
    assert spec["geometry"]["require_no_2d_gameplay_maps"] is True
    assert spec["lighting"]["mobile_forward_rendering"] is True
    audit = (ROOT / "Tools/Unreal/AuditOmegaMobileVisualQuality.py").read_text(encoding="utf-8")
    for marker in ("get_num_lods", "assigned_material_count", "size_x", "OmegaMobileVisualQualityAudit.json", "PBR shader graph channel wiring requires visual/editor review"):
        require(audit, marker, "mobile visual quality audit")
    batch = (ROOT / "Tools/Unreal/ImportAllOmegaGLBAssets.py").read_text(encoding="utf-8")
    require(batch, "VISUAL_QUALITY_AUDIT_SCRIPT", "batch visual audit path")
    require(batch, "visual_quality_ok", "batch visual audit result")
    print("PASS: fully-3D PBR, mobile texture, LOD and lighting requirements are defined.")
    print("PASS: Unreal batch runner includes the mobile visual-quality inventory audit.")
    print("NOTE: static checks do not prove PBR appearance, LOD quality, Android performance or in-game rendering.")


if __name__ == "__main__":
    main()
