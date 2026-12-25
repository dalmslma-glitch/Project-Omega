# Run inside Unreal Editor with Python Editor Script Plugin enabled.
#
# Accepted source layout:
#   ProjectOmega/infantry-soldier.glb (uploaded project asset; preferred)
#   ProjectOmega/AssetsSource/HumanSquad/Soldier.glb
#   ProjectOmega/AssetsSource/HumanSquad/Military_Male_01 (1).glb (accepted)
#   ProjectOmega/AssetsSource/HumanSquad/Soldier.fbx   (fallback)
#   ProjectOmega/AssetsSource/HumanSquad/Animations/*.(glb|gltf|fbx)
#   ProjectOmega/AssetsSource/HumanSquad/LICENSE.txt (or ATTRIBUTION.txt)
#
# GLB/GLTF is handed to Unreal 5.6's default Interchange pipeline. Do not
# attach FBX-specific import options to a GLB task.
# Imports into /Game/Characters/HumanSquad. This script does not download assets.

import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
SOURCE_ROOT = os.path.join(PROJECT_DIR, "AssetsSource", "HumanSquad")
ROOT_INFANTRY_GLB_FILE = os.path.join(PROJECT_DIR, "infantry-soldier.glb")
GLB_FILE = os.path.join(SOURCE_ROOT, "Soldier.glb")
UPLOADED_GLB_FILE = os.path.join(SOURCE_ROOT, "Military_Male_01 (1).glb")
FBX_FILE = os.path.join(SOURCE_ROOT, "Soldier.fbx")
ANIMATION_DIR = os.path.join(SOURCE_ROOT, "Animations")
DESTINATION = "/Game/Characters/Soldier/Infantry"
ANIMATION_DESTINATION = DESTINATION + "/SourceAnimations"
MESH_ASSET_NAME = "SK_InfantrySoldier"
MIN_SOURCE_BYTES = 1024
SUPPORTED_ANIMATION_EXTENSIONS = (".glb", ".gltf", ".fbx")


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


def run_import(filename, destination_path, destination_name, import_options=None):
    task = unreal.AssetImportTask()
    task.filename = filename
    task.destination_path = destination_path
    task.destination_name = destination_name
    task.automated = True
    task.replace_existing = True
    task.save = True

    # GLB/GLTF must use Interchange's format-detected default pipeline.
    # FbxImportUI is only valid for the FBX legacy import path.
    if import_options is not None:
        task.options = import_options

    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks([task])
    imported_paths = list(task.imported_object_paths or [])
    if not imported_paths:
        imported_paths = unreal.EditorAssetLibrary.list_assets(
            destination_path, recursive=True, include_folder=False
        )
    if not imported_paths:
        fail("No assets were reported or found after import: " + filename)
    else:
        for asset_path in imported_paths:
            log("Imported/found: " + asset_path)
    return imported_paths


def make_fbx_mesh_options():
    options = unreal.FbxImportUI()
    options.import_mesh = True
    options.import_as_skeletal = True
    options.import_animations = False
    options.import_materials = True
    options.import_textures = True
    options.mesh_type_to_import = unreal.FBXImportType.FBXIT_SKELETAL_MESH
    return options


def make_fbx_animation_options():
    options = unreal.FbxImportUI()
    options.import_mesh = False
    options.import_as_skeletal = True
    options.import_animations = True
    options.import_materials = False
    options.import_textures = False
    # Preserve the FBX source skeleton; do not force an unverified target rig.
    options.skeleton = None
    return options


def main():
    if os.path.isfile(ROOT_INFANTRY_GLB_FILE):
        source_file = ROOT_INFANTRY_GLB_FILE
    elif os.path.isfile(GLB_FILE):
        source_file = GLB_FILE
    elif os.path.isfile(UPLOADED_GLB_FILE):
        source_file = UPLOADED_GLB_FILE
    else:
        source_file = FBX_FILE
    if not os.path.isfile(source_file):
        fail("Missing infantry-soldier.glb in project root or Soldier.glb, Military_Male_01 (1).glb, Soldier.fbx in " + SOURCE_ROOT)
        raise RuntimeError("Infantry source file is missing.")

    source_size = os.path.getsize(source_file)
    if source_size < MIN_SOURCE_BYTES:
        fail("Character source is unexpectedly small (%s bytes)." % source_size)
        raise RuntimeError("Infantry source file is too small.")

    source_ext = os.path.splitext(source_file)[1].lower()
    if source_ext not in (".glb", ".fbx"):
        fail("Unsupported main character format: " + source_ext)
        raise RuntimeError("Unsupported infantry source format.")

    if not has_license_record():
        log("WARNING: no LICENSE/ATTRIBUTION/CREDITS file found beside the source.")
        log("Keep the creator's license and verify redistribution rights before shipping.")

    unreal.EditorAssetLibrary.make_directory(DESTINATION)
    unreal.EditorAssetLibrary.make_directory(ANIMATION_DESTINATION)

    mesh_options = make_fbx_mesh_options() if source_ext == ".fbx" else None
    imported_paths = run_import(
        source_file, DESTINATION, MESH_ASSET_NAME, mesh_options
    )

    discovered_paths = unreal.EditorAssetLibrary.list_assets(
        DESTINATION, recursive=True, include_folder=False
    )
    all_paths = sorted(set(imported_paths + list(discovered_paths or [])))
    skeleton_path = None
    skeletal_mesh_paths = []
    for asset_path in all_paths:
        asset = unreal.EditorAssetLibrary.load_asset(asset_path)
        if not asset:
            continue
        class_name = asset.get_class().get_name()
        if class_name == "Skeleton":
            skeleton_path = asset_path
        elif class_name == "SkeletalMesh":
            skeletal_mesh_paths.append(asset_path)

    if not skeleton_path or not skeletal_mesh_paths:
        fail("Imported folder must contain both a Skeleton and a SkeletalMesh. "
             "Check Interchange/GLTF support, the source rig, and the Unreal import log.")
        raise RuntimeError("Infantry GLB did not produce both Skeleton and SkeletalMesh assets.")

    skeleton = unreal.EditorAssetLibrary.load_asset(skeleton_path)
    if not skeleton:
        fail("Could not load imported Skeleton: " + skeleton_path)
        raise RuntimeError("Imported Skeleton could not be loaded.")

    # Count animation sequences produced by the main GLB import and verify
    # which ones reference the exact Skeleton assigned to the player mesh.
    player_mesh = unreal.EditorAssetLibrary.load_asset(skeletal_mesh_paths[0])
    player_skeleton = player_mesh.get_editor_property("skeleton") if player_mesh else None
    player_skeleton_path = player_skeleton.get_path_name() if player_skeleton else ""
    embedded_sequence_count = 0
    compatible_sequence_count = 0
    compatible_sequence_names = set()
    incompatible_sequence_paths = []
    for asset_path in all_paths:
        asset = unreal.EditorAssetLibrary.load_asset(asset_path)
        if not asset or asset.get_class().get_name() != "AnimSequence":
            continue
        embedded_sequence_count += 1
        sequence_skeleton = asset.get_editor_property("skeleton")
        sequence_skeleton_path = sequence_skeleton.get_path_name() if sequence_skeleton else ""
        if player_skeleton_path and sequence_skeleton_path == player_skeleton_path:
            compatible_sequence_count += 1
            compatible_sequence_names.add(asset.get_name())
            log("Player-compatible embedded clip: " + asset_path)
        else:
            incompatible_sequence_paths.append(asset_path)
            log("Clip uses a different source Skeleton; retarget review required: " + asset_path)

    animation_files = []
    if os.path.isdir(ANIMATION_DIR):
        animation_files = [
            name for name in sorted(os.listdir(ANIMATION_DIR))
            if name.lower().endswith(SUPPORTED_ANIMATION_EXTENSIONS)
            and os.path.isfile(os.path.join(ANIMATION_DIR, name))
        ]

    animation_asset_count = 0
    animation_success_count = 0
    animation_failure_count = 0
    required_locomotion = {"Idle", "Walk", "Run"}
    embedded_names = set()
    for asset_path in all_paths:
        asset = unreal.EditorAssetLibrary.load_asset(asset_path)
        if asset and asset.get_class().get_name() == "AnimSequence":
            embedded_names.add(asset.get_name())
    missing_embedded = sorted(required_locomotion - embedded_names)
    if source_ext == ".glb" and missing_embedded:
        fail("Required embedded locomotion clips were not imported: " + ", ".join(missing_embedded))
        raise RuntimeError("Infantry GLB import is missing required Idle/Walk/Run AnimSequence assets.")
    missing_compatible = sorted(required_locomotion - compatible_sequence_names)
    if source_ext == ".glb" and missing_compatible:
        fail("Required locomotion clips do not use the player's exact Skeleton: " + ", ".join(missing_compatible))
        raise RuntimeError("Infantry locomotion clips are not all compatible with the player Skeleton.")
    for filename in animation_files:
        animation_file = os.path.join(ANIMATION_DIR, filename)
        clip_name = os.path.splitext(filename)[0]
        extension = os.path.splitext(filename)[1].lower()
        if os.path.getsize(animation_file) < MIN_SOURCE_BYTES:
            fail("Animation source is unexpectedly small; skipped: " + filename)
            animation_failure_count += 1
            continue
        options = (
            make_fbx_animation_options()
            if extension == ".fbx" else None
        )
        try:
            paths = run_import(
                animation_file, ANIMATION_DESTINATION, clip_name, options
            )
        except Exception as exc:
            fail("Animation import raised an exception for %s: %s" % (filename, exc))
            animation_failure_count += 1
            continue
        if paths:
            animation_success_count += 1
            animation_asset_count += len(paths)
        else:
            animation_failure_count += 1

    unreal.EditorAssetLibrary.save_directory(
        DESTINATION, only_if_is_dirty=False, recursive=True
    )

    log("Import pass finished; this is not an in-editor acceptance test.")
    log("Source format: " + source_ext)
    log("Skeleton: " + skeleton_path)
    log("Skeletal-mesh-like returned paths: %s" % len(skeletal_mesh_paths))
    log("Embedded/imported AnimSequence assets found: %s" % embedded_sequence_count)
    log("Embedded clips compatible with player Skeleton: %s" % compatible_sequence_count)
    log("Embedded clips requiring skeleton review/retarget: %s" % len(incompatible_sequence_paths))
    if embedded_sequence_count and compatible_sequence_count == 0:
        log("ANIMATION STATUS: NOT READY - no imported embedded clip references the player's Skeleton.")
    log("Animation source files discovered: %s" % len(animation_files))
    log("Animation files imported with returned assets: %s" % animation_success_count)
    log("Animation files that failed or returned no assets: %s" % animation_failure_count)
    if animation_asset_count == 0:
        log("ANIMATION STATUS: NOT READY - add compatible licensed animation clips, then retarget and test them in Unreal.")
    log("Animation assets returned: %s" % animation_asset_count)
    log("Next: inspect the imported mesh, materials, skeleton and clips, then run "
        "AuditHumanCharacterAssets.py and AuditSquadAnimationProfiles.py.")
    log("FBX clips retain their source skeleton in SourceAnimations; use IK Rig/IK Retargeter after hierarchy review.")
    log("Verify bone hierarchy, reference pose, root motion, and animation playback in Unreal.")
    log("No AnimBP, retargeting, face rig, LODs, physics asset, or visual-quality "
        "certification is created by this importer.")


main()
