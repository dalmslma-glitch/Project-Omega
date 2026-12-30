# PROJECT OMEGA — Operation Zero training region greybox generator
# Run only inside Unreal Editor 5.6 with Python Editor Script Plugin enabled.
# Creates a NEW fictional 1.4 km training level; no real-world coordinates.
# Geometry is a navigable greybox made from Engine BasicShapes, not final terrain art.
import json
import os
import unreal

PROJECT_DIR = unreal.Paths.project_dir()
CONFIG_PATH = os.path.join(PROJECT_DIR, "Config", "OperationZeroTrainingRegion.template.json")
LEVEL_PATH = "/Game/Worlds/OperationZero/L_OperationZero_Training"
CUBE_PATH = "/Engine/BasicShapes/Cube.Cube"

def log(message):
    unreal.log("[OMEGA Operation Zero] " + str(message))

def cm(value):
    return float(value) * 100.0

def spawn_box(mesh, label, center_m, size_m, z_offset_m=0.0):
    location = unreal.Vector(cm(center_m[0]), cm(center_m[1]), cm(center_m[2] + z_offset_m))
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(unreal.StaticMeshActor, location, unreal.Rotator(0, 0, 0))
    if not actor:
        raise RuntimeError("Could not spawn greybox actor: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(mesh)
    component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
    component.set_collision_profile_name("BlockAll")
    actor.set_actor_scale3d(unreal.Vector(float(size_m[0]), float(size_m[1]), float(size_m[2])))
    actor.set_actor_label(label)
    return actor

def spawn_marker(actor_class, label, position_m):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        actor_class,
        unreal.Vector(cm(position_m[0]), cm(position_m[1]), cm(position_m[2])),
        unreal.Rotator(0, 0, 0))
    if not actor:
        raise RuntimeError("Could not spawn marker: " + label)
    actor.set_actor_label(label)
    return actor

def generate():
    if not os.path.isfile(CONFIG_PATH):
        raise RuntimeError("Missing Operation Zero config: " + CONFIG_PATH)
    with open(CONFIG_PATH, "r", encoding="utf-8") as handle:
        data = json.load(handle)
    if data.get("status") != "GREYBOX_DESIGN_SPEC_NOT_AN_UNREAL_MAP":
        raise RuntimeError("Unexpected source status; refusing to generate from changed schema.")
    if unreal.EditorAssetLibrary.does_asset_exist(LEVEL_PATH + ".L_OperationZero_Training"):
        raise RuntimeError(
            "Operation Zero level already exists. Refusing to overwrite it; duplicate/backup the map "
            "and use a reviewed migration script for subsequent changes."
        )
    mesh = unreal.EditorAssetLibrary.load_asset(CUBE_PATH)
    if not mesh:
        raise RuntimeError("Engine BasicShapes Cube is unavailable.")
    unreal.EditorLevelLibrary.new_level(LEVEL_PATH)
    log("Created new level " + LEVEL_PATH)

    bounds = data["bounds_m"]
    width = float(bounds["max"][0] - bounds["min"][0])
    depth = float(bounds["max"][1] - bounds["min"][1])
    spawn_box(mesh, "OZ_ValleyFloor_Greybox", [width/2, depth/2, -18], [width, depth, 36])

    # Mountain ridges and slopes are intentionally coarse stepped masses.
    terrain = [
        ("OZ_WestRidge_Lower", [170, 760, 45], [340, 900, 90]),
        ("OZ_WestRidge_Upper", [230, 820, 105], [260, 620, 120]),
        ("OZ_NorthRidge_Lower", [760, 1300, 95], [780, 180, 190]),
        ("OZ_NorthRidge_Upper", [760, 1350, 190], [620, 100, 190]),
        ("OZ_EastSlope_Lower", [1300, 760, 35], [200, 760, 70]),
        ("OZ_EastSlope_Upper", [1350, 780, 95], [100, 520, 120]),
    ]
    for label, center, size in terrain:
        spawn_box(mesh, label, center, size)

    # Training roads and footpaths: visual greybox strips with collision.
    routes = [
        ("OZ_Road_Camp_VehiclePad", [830, 415, 1], [300, 18, 2]),
        ("OZ_Road_VehiclePad_Rescue", [995, 680, 2], [18, 500, 3]),
        ("OZ_Trail_Camp_Range", [560, 455, 1], [300, 12, 2]),
        ("OZ_Trail_Rescue_Extraction", [875, 1020, 3], [360, 12, 2]),
    ]
    for label, center, size in routes:
        spawn_box(mesh, label, center, size)

    # Simple training compound masses; final modular meshes replace these.
    structures = [
        ("OZ_Command_Barracks", [700, 390, 2], [18, 13, 4]),
        ("OZ_Command_Store", [620, 390, 1.5], [5, 7, 3]),
        ("OZ_Range_Backstop", [420, 520, 2.8], [220, 12, 5.6]),
        ("OZ_Rescue_Shelter", [1030, 930, 1.2], [10, 8, 2.4]),
        ("OZ_Extraction_Pad", [720, 1110, 0.2], [11, 9, 0.4]),
    ]
    for label, center, size in structures:
        spawn_box(mesh, label, center, size)

    poi_positions = {
        "POI_PLAYER_START": [690, 180, 2],
        "POI_COMMAND_CAMP": [700, 390, 2],
        "POI_INFANTRY_RANGE": [420, 520, 2],
        "POI_VEHICLE_PAD": [960, 440, 2],
        "POI_RESCUE_OUTPOST": [1030, 930, 2],
        "POI_EXTRACTION_ZONE": [720, 1110, 2],
    }
    for poi_id, position in poi_positions.items():
        spawn_marker(unreal.TargetPoint, poi_id, position)
    spawn_marker(unreal.PlayerStart, "PlayerStart_OperationZero", poi_positions["POI_PLAYER_START"])

    # Place the ordered mission director and objective trigger actors directly in the level.
    director_class = unreal.load_class(None, "/Script/ProjectOmega.OmegaOperationZeroMissionDirector")
    objective_class = unreal.load_class(None, "/Script/ProjectOmega.OmegaMissionObjectiveActor")
    target_class = unreal.load_class(None, "/Script/ProjectOmega.OmegaTrainingTargetActor")
    if not director_class or not objective_class or not target_class:
        raise RuntimeError("Operation Zero C++ mission classes are unavailable. Compile the ProjectOmega Editor target first.")

    director = unreal.EditorLevelLibrary.spawn_actor_from_class(
        director_class, unreal.Vector(cm(700), cm(700), cm(35)), unreal.Rotator(0, 0, 0))
    if not director:
        raise RuntimeError("Could not spawn Operation Zero mission director.")
    director.set_actor_label("OZ_MissionDirector")
    director.set_editor_property("training_targets_required", 3)

    objective_specs = [
        ("OZ_REACH_COMMAND_CAMP", "COMMAND CAMP", poi_positions["POI_COMMAND_CAMP"], True),
        ("OZ_COMPLETE_INFANTRY_RANGE", "INFANTRY RANGE", poi_positions["POI_INFANTRY_RANGE"], False),
        ("OZ_REACH_VEHICLE_PAD", "VEHICLE PAD", poi_positions["POI_VEHICLE_PAD"], True),
        ("OZ_RESCUE_OUTPOST", "RESCUE OUTPOST", poi_positions["POI_RESCUE_OUTPOST"], True),
        ("OZ_REACH_EXTRACTION", "EXTRACTION", poi_positions["POI_EXTRACTION_ZONE"], True),
    ]
    for objective_id, title, position, complete_on_overlap in objective_specs:
        # Objective triggers sit at playable ground height, not the POI marker reference height.
        objective_z_m = 1.8
        objective = unreal.EditorLevelLibrary.spawn_actor_from_class(
            objective_class,
            unreal.Vector(cm(position[0]), cm(position[1]), cm(objective_z_m)),
            unreal.Rotator(0, 0, 0))
        if not objective:
            raise RuntimeError("Could not spawn objective actor: " + objective_id)
        objective.set_actor_label("OZ_Objective_" + objective_id)
        objective.set_editor_property("objective_id", unreal.Name(objective_id))
        objective.set_editor_property("objective_name", unreal.Text(title))
        objective.set_editor_property("b_complete_on_player_overlap", complete_on_overlap)

    # Three damageable targets are aligned across the infantry range.
    target_mesh = unreal.EditorAssetLibrary.load_asset("/Engine/BasicShapes/Cylinder.Cylinder")
    if not target_mesh:
        raise RuntimeError("Engine BasicShapes Cylinder is unavailable for training target visuals.")
    target_positions = [[350, 465, 1.2], [420, 465, 1.2], [490, 465, 1.2]]
    for index, position in enumerate(target_positions):
        target = unreal.EditorLevelLibrary.spawn_actor_from_class(
            target_class,
            unreal.Vector(cm(position[0]), cm(position[1]), cm(position[2])),
            unreal.Rotator(0, 0, 0))
        if not target:
            raise RuntimeError("Could not spawn training target %02d" % (index + 1))
        target.set_actor_label("OZ_Range_Target_%02d" % (index + 1))
        target_mesh_component = target.get_component_by_class(unreal.StaticMeshComponent)
        if not target_mesh_component:
            raise RuntimeError("Training target has no StaticMeshComponent.")
        target_mesh_component.set_static_mesh(target_mesh)
        target_mesh_component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
        target_mesh_component.set_collision_profile_name("BlockAll")
        target.set_actor_scale3d(unreal.Vector(0.45, 0.45, 1.25))
        target.set_editor_property("maximum_health", 60.0)

    nav = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.NavMeshBoundsVolume, unreal.Vector(cm(700), cm(700), cm(160)), unreal.Rotator(0, 0, 0))
    if nav:
        nav.set_actor_scale3d(unreal.Vector(1450, 1450, 5))
        nav.set_actor_label("NAV_OperationZero_Training")
    else:
        raise RuntimeError("Failed to create NavMeshBoundsVolume.")

    sun = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.DirectionalLight, unreal.Vector(0, 0, cm(900)), unreal.Rotator(-38, -32, 0))
    if sun:
        sun.set_actor_label("LIGHT_OperationZero_Sun")
    sky = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.SkyLight, unreal.Vector(0, 0, cm(500)), unreal.Rotator(0, 0, 0))
    if sky:
        sky.set_actor_label("LIGHT_OperationZero_Sky")

    if not unreal.EditorLevelLibrary.save_current_level():
        raise RuntimeError("Unreal did not confirm saving Operation Zero level.")
    log("Saved " + LEVEL_PATH + ".L_OperationZero_Training")
    log("Greybox complete: 6 POI markers, PlayerStart, 6 terrain masses, 4 route strips.")
    log("Mission setup: 1 director, 5 ground-level objective triggers, 3 damageable range targets.")
    log("REMAINING: compile C++, build NavMesh, validate actor properties/collision, replace greybox masses and run Android QA.")
    return LEVEL_PATH

generate()
