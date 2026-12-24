"""Validate OMEGA character appearance Data Assets in Unreal Editor.

Run after importing licensed character assets and creating
OmegaCharacterAppearanceProfile Data Assets. Read-only: this script does
not modify or save project assets.
"""
import unreal

ROOT = "/Game/Characters"


def log(message):
    unreal.log("[OMEGA Appearance QA] " + str(message))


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
    body = safe_property(profile, "body_mesh")
    head = safe_property(profile, "head_mesh")
    animation_class = safe_property(profile, "body_animation_class")
    body_materials = safe_property(profile, "body_materials", []) or []
    head_materials = safe_property(profile, "head_materials", []) or []
    gear_parts = safe_property(profile, "gear_parts", []) or []

    if not body:
        issues.append("Required BodyMesh is not assigned")
        body_skeleton = None
    else:
        body_skeleton = safe_property(body, "skeleton")
        if not body_skeleton:
            issues.append("BodyMesh has no Skeleton")
        if not animation_class:
            issues.append("BodyAnimationClass is not assigned")
        if not (safe_property(body, "materials", []) or []):
            issues.append("BodyMesh has no material slots")

    if head:
        head_skeleton = safe_property(head, "skeleton")
        if not head_skeleton:
            issues.append("HeadMesh has no Skeleton")
        elif body_skeleton and object_path(head_skeleton) != object_path(body_skeleton):
            issues.append("HeadMesh skeleton differs from BodyMesh; leader-pose compatibility needs manual validation")
        if not (safe_property(head, "materials", []) or []):
            issues.append("HeadMesh has no material slots")
    elif head_materials:
        issues.append("HeadMaterials are set but HeadMesh is missing")

    for index, material in enumerate(body_materials):
        if not material:
            issues.append("BodyMaterials contains an empty entry at index %s" % index)
    for index, material in enumerate(head_materials):
        if not material:
            issues.append("HeadMaterials contains an empty entry at index %s" % index)

    for index, part in enumerate(gear_parts):
        mesh = safe_property(part, "mesh")
        socket_name = safe_property(part, "attach_socket")
        if not mesh:
            issues.append("GearParts[%s] has no StaticMesh" % index)
        if not socket_name or str(socket_name) in ("None", "NAME_None"):
            issues.append("GearParts[%s] has no AttachSocket" % index)
        elif body:
            find_socket = getattr(body, "find_socket", None)
            if callable(find_socket):
                try:
                    if not find_socket(socket_name):
                        issues.append("GearParts[%s] socket '%s' was not found on BodyMesh" %
                                      (index, socket_name))
                except Exception:
                    issues.append("GearParts[%s] socket could not be verified; inspect in editor" % index)

    return issues


def run():
    registry = unreal.AssetRegistryHelpers.get_asset_registry()
    assets = registry.get_assets_by_path(ROOT, recursive=True)
    profiles = []
    for data in assets:
        class_name = str(data.asset_class_path.asset_name)
        if class_name == "OmegaCharacterAppearanceProfile":
            asset = data.get_asset()
            if asset:
                profiles.append(asset)

    if not profiles:
        log("No OmegaCharacterAppearanceProfile assets found under %s" % ROOT)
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

    log("Profile audit complete. structural-pass=%s review=%s total=%s" %
        (passed, review, len(profiles)))
    log("This is not visual certification. Check skin/cloth quality, facial deformation, seams, socket alignment, animation, LODs, and Android performance manually.")


run()
