"""Audit imported OMEGA human character assets inside Unreal Editor.

Run from Unreal Editor Python after importing licensed character assets.
This tool reports readiness; it does not create or modify assets.
"""
import unreal

ROOT = "/Game/Characters"
MIN_LODS = 3
RECOMMENDED_TEXTURE_SIZE = 2048


def log(message):
    unreal.log("[OMEGA Character QA] " + str(message))


def inspect_skeletal_mesh(mesh):
    issues = []
    if not mesh:
        return ["Missing SkeletalMesh"]
    try:
        lod_count = len(mesh.get_editor_property("lod_info"))
    except Exception:
        lod_count = 0
    if lod_count < MIN_LODS:
        issues.append("LOD count below target (found %s, target %s)" % (lod_count, MIN_LODS))
    try:
        if not mesh.get_editor_property("skeleton"):
            issues.append("No Skeleton assigned")
    except Exception:
        issues.append("Could not verify Skeleton")
    try:
        if not mesh.get_editor_property("physics_asset"):
            issues.append("No Physics Asset assigned")
    except Exception:
        issues.append("Could not verify Physics Asset")
    try:
        if not mesh.get_editor_property("materials"):
            issues.append("No material slots assigned")
    except Exception:
        issues.append("Could not inspect material slots")
    try:
        if not mesh.get_editor_property("morph_targets"):
            issues.append("No facial morph targets detected; review face animation needs")
    except Exception:
        issues.append("Could not inspect morph targets")
    return issues


def run_audit():
    registry = unreal.AssetRegistryHelpers.get_asset_registry()
    assets = registry.get_assets_by_path(ROOT, recursive=True)
    skeletal_assets = [data for data in assets if str(data.asset_class_path.asset_name) == "SkeletalMesh"]
    if not skeletal_assets:
        log("No SkeletalMesh assets found under %s" % ROOT)
        return
    passed = 0
    review = 0
    for data in skeletal_assets:
        mesh = data.get_asset()
        issues = inspect_skeletal_mesh(mesh)
        if issues:
            review += 1
            log("REVIEW: %s" % mesh.get_path_name())
            for issue in issues:
                log("  - " + issue)
        else:
            passed += 1
            log("BASE CHECKS PASS: %s" % mesh.get_path_name())
    log("Audit complete. Base-check pass=%s review=%s total=%s" %
        (passed, review, len(skeletal_assets)))
    log("This is not a visual quality certification. Manually review faces, skin, cloth, rig, animation, LOD transitions, and Android performance.")


run_audit()
