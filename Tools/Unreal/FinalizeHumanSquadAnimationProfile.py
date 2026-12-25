"""Finalize a squad animation Data Asset from already-retargeted sequences.

Run inside Unreal Editor 5.6 after the source FBX clips have been imported,
retargeted, and saved under TARGET_ANIMATION_DIR. This script never retargets
clips and never assigns a sequence whose Skeleton differs from the character.
"""
import unreal

CHARACTER_MESH_PATH = "/Game/Characters/HumanSquad/SK_HumanSoldier.SK_HumanSoldier"
TARGET_ANIMATION_DIR = "/Game/Characters/HumanSquad/Animations"
PROFILE_PACKAGE_DIR = "/Game/Characters/HumanSquad"
PROFILE_ASSET_NAME = "DA_HumanSoldier_AnimationProfile"

# Set this after creating the Animation Blueprint derived from
# UOmegaCharacterAnimInstance. Leave empty to preserve the existing value.
ANIMATION_BLUEPRINT_CLASS_PATH = ""

# Only these already-retargeted sequence names are considered. Add turn clips
# after acquiring/creating them and retargeting them to the character Skeleton.
CLIP_CANDIDATES = {
    "Idle": ("Idle_relaxed", "Idle"),
    "Walk": ("Walk_forwards", "Walk"),
    "Run": ("Run_sprint", "Run_jog_forwards", "Run"),
    "TurnLeft": ("Turn_left", "TurnLeft", "Turn_in_place_left"),
    "TurnRight": ("Turn_right", "TurnRight", "Turn_in_place_right"),
    "JumpStart": ("Jump_take_off", "JumpStart"),
    "JumpLoop": ("Jump_in_the_air", "JumpLoop"),
    "JumpLand": ("Jump_landing", "JumpLand"),
    "GetUp": ("Move_get_up_from_the_ground", "GetUp"),
    "HitReact": ("Hit_knockback", "HitReact"),
    "Death": ("Death_fall_backwards", "Death"),
    "WeaponAim": ("Rifle_aim", "WeaponAim"),
    "WeaponFire": ("Rifle_fire", "WeaponFire"),
    "WeaponReload": ("Rifle_reload", "WeaponReload"),
    "CrouchIdle": ("Idle_crouching", "CrouchIdle"),
    "CrouchWalk": ("Walk_crouched_forwards", "CrouchWalk"),
    "ProneIdle": ("Prone_idle", "ProneIdle"),
    "ProneCrawl": ("Prone_crawl", "ProneCrawl"),
    "SniperAim": ("Sniper_aim", "Rifle_aim", "SniperAim"),
    "SniperFire": ("Sniper_fire", "Rifle_fire", "SniperFire"),
    "SniperReload": ("Sniper_reload", "Rifle_reload", "SniperReload"),
}


def log(message):
    unreal.log("[OMEGA Animation Finalizer] " + str(message))


def fail(message):
    unreal.log_error("[OMEGA Animation Finalizer] " + str(message))


def main():
    mesh = unreal.load_asset(CHARACTER_MESH_PATH)
    if not mesh or not isinstance(mesh, unreal.SkeletalMesh):
        fail("Character SkeletalMesh missing. Import the GLB first and confirm its asset path.")
        return

    target_skeleton = mesh.get_editor_property("skeleton")
    if not target_skeleton:
        fail("Character mesh has no Skeleton.")
        return

    registry = unreal.AssetRegistryHelpers.get_asset_registry()
    asset_data = registry.get_assets_by_path(TARGET_ANIMATION_DIR, recursive=False)
    sequences = {}
    for data in asset_data:
        asset = data.get_asset()
        if not asset or not isinstance(asset, unreal.AnimSequence):
            continue
        sequences[str(asset.get_name()).lower()] = asset

    if not sequences:
        fail("No approved AnimSequence assets found. Retarget clips first and save them under " + TARGET_ANIMATION_DIR)
        return

    chosen = {}
    rejected = []
    missing = []
    for property_name, aliases in CLIP_CANDIDATES.items():
        match = None
        for alias in aliases:
            candidate = sequences.get(alias.lower())
            if candidate:
                skeleton = candidate.get_editor_property("skeleton")
                if skeleton == target_skeleton:
                    match = candidate
                    break
                rejected.append("%s (Skeleton mismatch)" % candidate.get_name())
        if match:
            chosen[property_name] = match
        else:
            missing.append(property_name)

    profile_class = unreal.OmegaSquadAnimationProfile
    profile_path = PROFILE_PACKAGE_DIR + "/" + PROFILE_ASSET_NAME
    profile = unreal.load_asset(profile_path)
    if not profile:
        factory = unreal.DataAssetFactory()
        factory.set_editor_property("data_asset_class", profile_class)
        profile = unreal.AssetToolsHelpers.get_asset_tools().create_asset(
            PROFILE_ASSET_NAME, PROFILE_PACKAGE_DIR, profile_class, factory
        )
    if not profile:
        fail("Could not create/load OmegaSquadAnimationProfile Data Asset.")
        return

    editor_property_names = {
        "Idle": "idle",
        "Walk": "walk",
        "Run": "run",
        "TurnLeft": "turn_left",
        "TurnRight": "turn_right",
        "JumpStart": "jump_start",
        "JumpLoop": "jump_loop",
        "JumpLand": "jump_land",
        "GetUp": "get_up",
        "HitReact": "hit_react",
        "Death": "death",
        "WeaponAim": "weapon_aim",
        "WeaponFire": "weapon_fire",
        "WeaponReload": "weapon_reload",
        "CrouchIdle": "crouch_idle",
        "CrouchWalk": "crouch_walk",
        "ProneIdle": "prone_idle",
        "ProneCrawl": "prone_crawl",
        "SniperAim": "sniper_aim",
        "SniperFire": "sniper_fire",
        "SniperReload": "sniper_reload",
    }
    for property_name, sequence in chosen.items():
        profile.set_editor_property(editor_property_names[property_name], sequence)

    if ANIMATION_BLUEPRINT_CLASS_PATH:
        anim_class = unreal.load_class(None, ANIMATION_BLUEPRINT_CLASS_PATH)
        if anim_class:
            profile.set_editor_property("animation_blueprint_class", anim_class)
        else:
            fail("Configured Animation Blueprint class could not be loaded: " + ANIMATION_BLUEPRINT_CLASS_PATH)

    unreal.EditorAssetLibrary.save_loaded_asset(profile)
    log("Profile saved: " + profile.get_path_name())
    log("Approved target-skeleton clips assigned: %s" % len(chosen))
    for name in sorted(chosen):
        log("ASSIGNED %s -> %s" % (name, chosen[name].get_path_name()))
    for name in missing:
        log("MISSING %s: no matching retargeted clip found" % name)
    for name in rejected:
        log("REJECTED %s" % name)
    log("Check HasRequiredLocomotionClips() in the Data Asset; required turn clips and an AnimBP may still be missing.")
    log("This script links approved sequence references only. It does not create an Animation Blueprint state machine or perform retargeting.")


main()
