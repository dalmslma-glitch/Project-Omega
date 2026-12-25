"""Read-only audit of imported human meshes and animation clip coverage.

Run inside Unreal Editor 5.6 with the Python Editor Script Plugin enabled.
This reports actual imported assets; it does not create an Animation Blueprint,
retarget clips, or certify visual/gameplay quality.
"""
import json
import os
import re
import unreal

ROOT = "/Game/Characters"
REPORT_PATH = os.path.join(unreal.Paths.project_saved_dir(), "OmegaHumanAnimationAudit.json")
CLIP_GROUPS = {
    "locomotion": {
        "idle": ("idle", "stand"),
        "walk": ("walk", "walking"),
        "run": ("run", "sprint", "jog"),
    },
    "jump": {
        "jump": ("jump", "takeoff"),
        "fall": ("fall", "falling"),
        "land": ("land", "landing"),
    },
    "crouch": {
        "crouch_idle": ("crouch_idle", "crouched_idle", "crouch"),
        "crouch_walk": ("crouch_walk", "crouch_walking"),
    },
    "combat": {
        "aim": ("aim", "aiming"),
        "fire": ("fire", "shoot", "firing"),
        "reload": ("reload", "reloading"),
    },
}


def log(message):
    unreal.log("[OMEGA Character QA] " + str(message))


def safe_property(obj, name, default=None):
    try:
        return obj.get_editor_property(name)
    except Exception:
        return default


def object_path(obj):
    try:
        return obj.get_path_name() if obj else ""
    except Exception:
        return str(obj) if obj else ""


def normalized_name(value):
    return re.sub(r"[^a-z0-9]+", "_", str(value).lower()).strip("_")


def inspect_skeletal_mesh(mesh):
    issues = []
    if not mesh:
        return ["Missing SkeletalMesh"]
    try:
        lod_count = len(mesh.get_editor_property("lod_info"))
    except Exception:
        lod_count = 0
    if lod_count < 3:
        issues.append("LOD count below target (found %s, target 3)" % lod_count)
    if not safe_property(mesh, "skeleton"):
        issues.append("No Skeleton assigned")
    if not safe_property(mesh, "physics_asset"):
        issues.append("No Physics Asset assigned")
    if not safe_property(mesh, "materials"):
        issues.append("No material slots assigned")
    if not safe_property(mesh, "morph_targets"):
        issues.append("No facial morph targets detected; review face animation needs")
    return issues


def inspect_animation_sequences(asset_data):
    registry = unreal.AssetRegistryHelpers.get_asset_registry()
    assets = registry.get_assets_by_path(ROOT, recursive=True)
    sequences = []
    for data in assets:
        class_path = safe_property(data, "asset_class_path")
        if str(safe_property(class_path, "asset_name", "")) != "AnimSequence":
            continue
        sequence = data.get_asset()
        if not sequence:
            continue
        name = normalized_name(sequence.get_name())
        skeleton = safe_property(sequence, "skeleton")
        try:
            play_length = float(sequence.get_play_length())
        except Exception:
            play_length = None
        sequences.append({
            "name": sequence.get_name(),
            "path": object_path(sequence),
            "skeleton": object_path(skeleton),
            "play_length_seconds": play_length,
            "normalized_name": name,
        })
    return sequences


def classify_clip_coverage(sequences):
    names = [row["normalized_name"] for row in sequences]
    coverage = {}
    for group, clips in CLIP_GROUPS.items():
        coverage[group] = {}
        for clip_name, aliases in clips.items():
            matched = [
                row["path"] for row in sequences
                if any(alias in row["normalized_name"] for alias in aliases)
            ]
            coverage[group][clip_name] = matched
    return coverage


def run_audit():
    registry = unreal.AssetRegistryHelpers.get_asset_registry()
    assets = registry.get_assets_by_path(ROOT, recursive=True)
    skeletal_assets = [
        data for data in assets
        if str(safe_property(safe_property(data, "asset_class_path"), "asset_name", "")) == "SkeletalMesh"
    ]
    mesh_rows = []
    for data in skeletal_assets:
        mesh = data.get_asset()
        if not mesh:
            continue
        skeleton = safe_property(mesh, "skeleton")
        mesh_rows.append({
            "mesh": object_path(mesh),
            "skeleton": object_path(skeleton),
            "issues": inspect_skeletal_mesh(mesh),
        })

    sequences = inspect_animation_sequences(assets)
    coverage = classify_clip_coverage(sequences)
    skeletons = sorted(set(row["skeleton"] for row in mesh_rows + sequences if row["skeleton"]))
    compatible = len(skeletons) <= 1
    required_locomotion = coverage.get("locomotion", {})
    missing_locomotion = [name for name, paths in required_locomotion.items() if not paths]
    report = {
        "root": ROOT,
        "skeletal_meshes": mesh_rows,
        "animation_sequence_count": len(sequences),
        "animation_sequences": sequences,
        "skeleton_paths": skeletons,
        "single_skeleton_group": compatible,
        "clip_coverage": coverage,
        "missing_locomotion_clips": missing_locomotion,
        "animation_blueprint_configured": False,
        "animation_ready": bool(sequences) and compatible and not missing_locomotion,
        "limitations": [
            "clip name matching is heuristic and requires manual review",
            "no Animation Blueprint graph is created or assigned",
            "no IK retargeting, pose validation, or playback test is performed",
            "mesh LOD, physics, materials, facial rig, and Android performance need manual QA",
        ],
    }

    os.makedirs(os.path.dirname(REPORT_PATH), exist_ok=True)
    with open(REPORT_PATH, "w", encoding="utf-8") as handle:
        json.dump(report, handle, ensure_ascii=False, indent=2)

    log("Skeletal meshes=%s; animation sequences=%s; skeleton groups=%s" %
        (len(mesh_rows), len(sequences), len(skeletons)))
    for row in sequences:
        log("CLIP: %s | Skeleton=%s | length=%s" %
            (row["path"], row["skeleton"], row["play_length_seconds"]))
    for group, clips in coverage.items():
        missing = [name for name, paths in clips.items() if not paths]
        log("%s coverage: %s" % (group, "complete" if not missing else "missing " + ", ".join(missing)))
    if not compatible:
        log("BLOCKER: animation sequences and character meshes reference multiple Skeleton assets.")
    if missing_locomotion:
        log("NOT READY: missing named locomotion clips: " + ", ".join(missing_locomotion))
    if not sequences:
        log("NOT READY: no imported AnimSequence assets were found.")
    log("Report saved: " + REPORT_PATH)
    log("This audit is read-only; Animation Blueprint creation, retargeting and playback QA remain separate gates.")


run_audit()
