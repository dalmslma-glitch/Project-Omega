"""Read-only audit for OMEGA squad animation profile Data Assets.

Run inside Unreal Editor with the Python Editor Script Plugin enabled.
Scans /Game/Characters recursively. It never modifies or saves assets.
"""
import unreal

ROOT = "/Game/Characters"

CLIP_GROUPS = {
    "Locomotion": ("idle", "walk", "run", "turn_left", "turn_right"),
    "Crouch": ("crouch_idle", "crouch_walk"),
    "Prone": ("prone_idle", "prone_crawl"),
    "Sniper": ("sniper_aim", "sniper_fire", "sniper_reload"),
}


def log(message):
    unreal.log("[OMEGA Animation QA] " + str(message))


def safe_property(obj, name, default=None):
    try:
        return obj.get_editor_property(name)
    except Exception:
        return default


def object_path(obj):
    try:
        return obj.get_path_name() if obj else "<none>"
    except Exception:
        return str(obj) if obj else "<none>"


def audit_profile(profile):
    issues = []
    animation_class = safe_property(profile, "animation_blueprint_class")
    if not animation_class:
        issues.append("AnimationBlueprintClass is not assigned")

    sequence_skeletons = {}
    for group_name, property_names in CLIP_GROUPS.items():
        missing = []
        for property_name in property_names:
            sequence = safe_property(profile, property_name)
            if not sequence:
                missing.append(property_name)
                continue

            skeleton = safe_property(sequence, "skeleton")
            if not skeleton:
                issues.append("%s clip '%s' has no readable Skeleton" %
                              (group_name, property_name))
                continue
            sequence_skeletons.setdefault(object_path(skeleton), []).append(
                "%s.%s" % (group_name, property_name)
            )

        if missing:
            if group_name == "Locomotion":
                issues.append("Required locomotion clips missing: " + ", ".join(missing))
            else:
                log("OPTIONAL GROUP INCOMPLETE on %s: %s missing %s" %
                    (object_path(profile), group_name, ", ".join(missing)))

    if len(sequence_skeletons) > 1:
        for skeleton_path, clips in sequence_skeletons.items():
            log("SKELETON GROUP %s: %s" % (skeleton_path, ", ".join(clips)))
        issues.append("Animation sequences reference multiple Skeleton assets")

    return issues


def run():
    registry = unreal.AssetRegistryHelpers.get_asset_registry()
    assets = registry.get_assets_by_path(ROOT, recursive=True)
    profiles = []

    for asset_data in assets:
        class_path = safe_property(asset_data, "asset_class_path")
        class_name = str(safe_property(class_path, "asset_name", ""))
        if class_name == "OmegaSquadAnimationProfile":
            profile = asset_data.get_asset()
            if profile:
                profiles.append(profile)

    if not profiles:
        log("No OmegaSquadAnimationProfile assets found under %s" % ROOT)
        return

    passed = 0
    review = 0
    for profile in profiles:
        issues = audit_profile(profile)
        if issues:
            review += 1
            log("REVIEW: %s" % object_path(profile))
            for issue in issues:
                log("  - " + issue)
        else:
            passed += 1
            log("STRUCTURE CHECKS PASS: %s" % object_path(profile))

    log("Audit complete. structural-pass=%s review=%s total=%s" %
        (passed, review, len(profiles)))
    log("This is structural QA only. Validate AnimBP target skeleton, retargeting, pose quality, transitions, root motion, and in-game playback manually.")


run()
