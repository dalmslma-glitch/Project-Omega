# Run inside Unreal Editor 5.6 after ImportAllOmegaGLBAssets.py.
# Conservative inventory of mesh LODs, assigned materials and texture dimensions.
# It does not certify PBR graph wiring or visual quality.
import json
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SPEC_PATH = os.path.join(PROJECT_DIR, "Config", "OmegaMobileVisualQuality.json")
REPORT_PATH = os.path.join(unreal.Paths.project_saved_dir(), "OmegaMobileVisualQualityAudit.json")
SCAN_ROOTS = ["/Game/Vehicles", "/Game/Characters"]
MESH_CLASSES = {"StaticMesh", "SkeletalMesh"}
TEXTURE_CLASSES = {"Texture2D", "TextureCube"}


def safe_editor_property(obj, property_name):
    try:
        return obj.get_editor_property(property_name)
    except Exception:
        return None


def mesh_lod_count(asset):
    getter = getattr(asset, "get_num_lods", None)
    if callable(getter):
        try:
            return int(getter())
        except Exception:
            return None
    return None


def assigned_material_count(asset):
    for property_name in ("static_materials", "materials"):
        values = safe_editor_property(asset, property_name)
        if values is None:
            continue
        count = 0
        for item in values:
            material = item
            try:
                material = item.get_editor_property("material_interface")
            except Exception:
                pass
            if material:
                count += 1
        return count
    return None


def inspect_asset(path):
    asset = unreal.EditorAssetLibrary.load_asset(path)
    if not asset:
        return {"path": path, "load": "FAILED"}
    class_name = asset.get_class().get_name()
    row = {"path": path, "class": class_name, "load": "OK"}
    if class_name in MESH_CLASSES:
        lods = mesh_lod_count(asset)
        materials = assigned_material_count(asset)
        row["lod_count"] = lods
        row["assigned_material_count"] = materials
        row["lod_status"] = "UNVERIFIED" if lods is None else ("PASS" if lods >= 2 else "REVIEW_REQUIRED")
        row["material_status"] = "UNVERIFIED" if materials is None else ("PASS" if materials > 0 else "MISSING_MATERIALS")
    elif class_name in TEXTURE_CLASSES:
        width = safe_editor_property(asset, "size_x")
        height = safe_editor_property(asset, "size_y")
        row["width"] = int(width) if width is not None else None
        row["height"] = int(height) if height is not None else None
        row["dimension_status"] = (
            "UNVERIFIED" if width is None or height is None else
            "REVIEW_4K_HERO_APPROVAL" if max(int(width), int(height)) > 2048 else
            "WITHIN_DEFAULT_MOBILE_TARGET"
        )
    return row


def main():
    with open(SPEC_PATH, "r", encoding="utf-8") as handle:
        spec = json.load(handle)
    paths = []
    for root in SCAN_ROOTS:
        try:
            paths.extend(unreal.EditorAssetLibrary.list_assets(root, recursive=True, include_folder=False) or [])
        except Exception as exc:
            unreal.log_warning("[OMEGA Visual Audit] Could not scan " + root + ": " + str(exc))
    rows = [inspect_asset(path) for path in sorted(set(paths))]
    mesh_rows = [row for row in rows if row.get("class") in MESH_CLASSES]
    texture_rows = [row for row in rows if row.get("class") in TEXTURE_CLASSES]
    review_rows = [row for row in mesh_rows if row.get("lod_status") != "PASS" or row.get("material_status") != "PASS"]
    texture_review = [row for row in texture_rows if row.get("dimension_status") == "REVIEW_4K_HERO_APPROVAL"]
    report = {
        "engine_target": spec.get("target"),
        "report_type": "mobile_3d_visual_quality_inventory",
        "policy": spec,
        "fully_3d_requirement": spec.get("rendering_direction") == "fully_3d_realistic",
        "asset_count": len(rows),
        "mesh_count": len(mesh_rows),
        "texture_count": len(texture_rows),
        "mesh_review_required": len(review_rows),
        "textures_requiring_4k_approval": len(texture_review),
        "mesh_assets": mesh_rows,
        "texture_assets": texture_rows,
        "limitations": [
            "PBR shader graph channel wiring requires visual/editor review",
            "LOD silhouette and transition quality require visual review",
            "texture compression and memory require Android cook/device profiling",
            "lighting, shadows and reflections require Android device QA",
            "this inventory does not prove assets are visually production-ready"
        ]
    }
    os.makedirs(os.path.dirname(REPORT_PATH), exist_ok=True)
    with open(REPORT_PATH, "w", encoding="utf-8") as handle:
        json.dump(report, handle, ensure_ascii=False, indent=2)
    unreal.log("[OMEGA Visual Audit] Saved: " + REPORT_PATH)
    unreal.log("[OMEGA Visual Audit] meshes=" + str(len(mesh_rows)) + "; textures=" + str(len(texture_rows)) + "; mesh items needing review=" + str(len(review_rows)) + "; 4K textures needing approval=" + str(len(texture_review)))
    unreal.log("[OMEGA Visual Audit] Inventory only: inspect PBR graphs, LOD transitions, mobile compression, lighting and Android performance.")


main()
