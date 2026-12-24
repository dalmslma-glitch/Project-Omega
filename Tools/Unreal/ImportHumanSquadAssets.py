# Run inside Unreal Editor with Python Editor Script Plugin enabled.
#
# Expected source layout:
#   ProjectOmega/AssetsSource/HumanSquad/Soldier.fbx
#   ProjectOmega/AssetsSource/HumanSquad/Animations/*.fbx
#   ProjectOmega/AssetsSource/HumanSquad/LICENSE.txt (or ATTRIBUTION.txt)
#
# The script imports assets into /Game/Characters/HumanSquad.
# It never downloads assets, bypasses licensing, or creates animation clips.

import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_ROOT = os.path.join(PROJECT_DIR, "AssetsSource", "HumanSquad")
MESH_FILE = os.path.join(SOURCE_ROOT, "Soldier.fbx")
ANIMATION_DIR = os.path.join(SOURCE_ROOT, "Animations")
DESTINATION = "/Game/Characters/HumanSquad"
ANIMATION_DESTINATION = DESTINATION + "/Animations"
MESH_ASSET_NAME = "SK_HumanSoldier"
MIN_SOURCE_BYTES = 1024


def log(message):
    unreal.log("[OMEGA Human Import] " + str(message))


def fail(message):
    unreal.log_error("[OMEGA Human Import] " + str(message))


def has_license_record():
    if not os.path.isdir(SOURCE_ROOT):
        return False
    accepted_prefixes = ("license", "licence", "attribution", "credits")
    for filename in os.listdir(SOURCE_ROOT):
        lowered = filename.lower()
        if lowered.startswith(accepted_prefixes) and os.path.isfile(
            os.path.join(SOURCE_ROOT, filename)
        ):
            return True
    return False


def run_import(filename, destination_path, destination_name, import_options):
    task = unreal.AssetImportTask()
    task.filename = filename
    task.destination_path = destination_path
    task.destination_name = destination_name
    task.automated = True
    task.replace_existing = True
    task.save = True
    task.options = import_options

    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
    imported_paths = list(task.imported_object_paths or [])
    if not imported_paths:
        fail("No assets were reported for import: " + filename)
    else:
        for asset_path in imported_paths:
            log("Imported: " + asset_path)
    return imported_paths


def make_mesh_options():
    options = unreal.FbxImportUI()
    options.import_mesh = True
    options.import_as_skeletal = True
    options.import_animations = False
    options.import_materials = True
    options.import_textures = True
    options.mesh_type_to_import = unreal.FBXImportType.FBXIT_SKELETAL_MESH
    return options


def make_animation_options(skeleton):
    options = unreal.FbxImportUI()
    options.import_mesh = False
    options.import_as_skeletal = True
    options.import_animations = True
    options.import_materials = False
    options.import_textures = False
    options.skeleton = skeleton
    return options


def main():
    if not os.path.isfile(MESH_FILE):
        fail("Missing licensed character FBX: " + MESH_FILE)
        return

    mesh_size = os.path.getsize(MESH_FILE)
    if mesh_size < MIN_SOURCE_BYTES:
        fail("Character FBX is unexpectedly small (%s bytes); refusing import." % mesh_size)
        return

    if not has_license_record():
        log("WARNING: no LICENSE/ATTRIBUTION/CREDITS record found beside the source FBX.")
        log("Import is allowed for local review, but do not redistribute or ship until rights are verified.")

    unreal.EditorAssetLibrary.make_directory(DESTINATION)
    unreal.EditorAssetLibrary.make_directory(ANIMATION_DESTINATION)

    imported_paths = run_import(
        MESH_FILE,
        DESTINATION,
        MESH_ASSET_NAME,
        make_mesh_options()
    )
    skeleton_path = next(
        (path for path in imported_paths if path.endswith("_Skeleton")),
        None
    )
    if not skeleton_path:
        fail("No Skeleton asset was returned. Check the FBX rig and Unreal import log.")
        return

    skeleton = unreal.load_asset(skeleton_path)
    if not skeleton:
        fail("Could not load imported Skeleton: " + skeleton_path)
        return

    animation_files = []
    if os.path.isdir(ANIMATION_DIR):
        animation_files = [
            name for name in sorted(os.listdir(ANIMATION_DIR))
            if name.lower().endswith(".fbx")
            and os.path.isfile(os.path.join(ANIMATION_DIR, name))
        ]

    animation_import_count = 0
    for filename in animation_files:
        animation_file = os.path.join(ANIMATION_DIR, filename)
        clip_name = os.path.splitext(filename)[0]
        paths = run_import(
            animation_file,
            ANIMATION_DESTINATION,
            clip_name,
            make_animation_options(skeleton)
        )
        if paths:
            animation_import_count += 1

    unreal.EditorAssetLibrary.save_directory(
        DESTINATION,
        only_if_is_dirty=False,
        recursive=True
    )

    log("Import pass finished.")
    log("Skeleton: " + skeleton_path)
    log("Animation FBX files discovered: %s" % len(animation_files))
    log("Animation files with returned assets: %s" % animation_import_count)
    log("Next: run AuditHumanCharacterAssets.py and AuditSquadAnimationProfiles.py.")
    log("This script does not create an AnimBP, retarget incompatible rigs, or certify visual quality.")


main()
