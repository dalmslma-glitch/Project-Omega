# PROJECT OMEGA — Unreal Editor Python procedural city greybox generator
# Run ONLY inside Unreal Editor 5.6 with the Python Editor Script Plugin enabled.
# This creates a NEW level and simple Engine BasicShapes cube actors. It does not
# create final art, custom meshes, interiors, materials, AI, or a shippable city.
import json
import os
import random
import unreal

ROOT = unreal.Paths.project_dir()
CONFIG = os.path.join(ROOT, "Config", "OmegaUrbanGreyboxLayout.json")
LEVEL_PATH = "/Game/Worlds/UrbanPrototype/L_OmegaUrbanGreybox"
MESH_PATH = "/Engine/BasicShapes/Cube.Cube"
MATERIAL_PATH = "/Engine/BasicShapes/BasicShapeMaterial.BasicShapeMaterial"

def log(message):
    unreal.log("[OMEGA City Greybox] " + str(message))

def fail(message):
    unreal.log_error("[OMEGA City Greybox] " + str(message))

def meters_to_cm(value):
    return float(value) * 100.0

def spawn_cube(mesh, label, x, y, z, sx, sy, sz):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.StaticMeshActor,
        unreal.Vector(meters_to_cm(x), meters_to_cm(y), meters_to_cm(z)),
        unreal.Rotator(0.0, 0.0, 0.0)
    )
    if not actor:
        raise RuntimeError("Could not spawn actor: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(mesh)
    actor.set_actor_scale3d(unreal.Vector(float(sx), float(sy), float(sz)))
    actor.set_actor_label(label)
    return actor

def spawn_marker(label, position_m, actor_class):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        actor_class,
        unreal.Vector(*(meters_to_cm(v) for v in position_m)),
        unreal.Rotator(0.0, 0.0, 0.0)
    )
    if not actor:
        raise RuntimeError("Could not spawn marker: " + label)
    actor.set_actor_label(label)
    return actor

def make_city():
    if not os.path.isfile(CONFIG):
        raise RuntimeError("Missing layout JSON: " + CONFIG)
    with open(CONFIG, "r", encoding="utf-8") as handle:
        data = json.load(handle)
    if data.get("status") != "PROCEDURAL_GREYBOX_LAYOUT_NOT_REAL_CITY_DATA":
        raise RuntimeError("Unexpected layout status; refusing to generate.")
    mesh = unreal.EditorAssetLibrary.load_asset(MESH_PATH)
    if not mesh:
        raise RuntimeError("Engine BasicShapes Cube not found: " + MESH_PATH)

    # Always create a new map path; never overwrite an existing authored level.
    unreal.EditorLevelLibrary.new_level(LEVEL_PATH)
    log("Created new level: " + LEVEL_PATH)

    extent = float(data["generation"]["ground_extent_m"])
    spawn_cube(mesh, "CITY_Ground_Greybox", 0, 0, -0.5, extent, extent, 1.0)

    grid = data["grid"]
    arterial_positions = grid["arterial_positions_m"]
    arterial_width = float(grid["arterial_width_m"])
    local_width = float(grid["local_road_width_m"])
    # Main roads form a connected orthogonal grid.
    for index, x in enumerate(arterial_positions):
        spawn_cube(mesh, "Road_NS_%02d" % index, x, 0, 0.08,
                   arterial_width, extent, 0.16)
    for index, y in enumerate(arterial_positions):
        spawn_cube(mesh, "Road_EW_%02d" % index, 0, y, 0.09,
                   extent, arterial_width, 0.18)

    # Sidewalk strips alongside every arterial. Simple blockout geometry.
    sidewalk = float(grid["sidewalk_width_m"])
    for index, x in enumerate(arterial_positions):
        for side in (-1, 1):
            spawn_cube(mesh, "Walk_NS_%02d_%s" % (index, side),
                       x + side * (arterial_width/2 + sidewalk/2), 0, 0.18,
                       sidewalk, extent, 0.36)
    for index, y in enumerate(arterial_positions):
        for side in (-1, 1):
            spawn_cube(mesh, "Walk_EW_%02d_%s" % (index, side),
                       0, y + side * (arterial_width/2 + sidewalk/2), 0.19,
                       extent, sidewalk, 0.38)

    # Secondary streets connect block interiors; each remains inside its block.
    centers = grid["block_centers_m"]
    for ix, x in enumerate(centers):
        for iy, y in enumerate(centers):
            spawn_cube(mesh, "LocalRoad_X_%d_%d" % (ix, iy), x, y, 0.07,
                       360, local_width, 0.14)
            spawn_cube(mesh, "LocalRoad_Y_%d_%d" % (ix, iy), x, y, 0.07,
                       local_width, 360, 0.14)

    # Deterministic, varied building masses in each of the 16 city blocks.
    rng = random.Random(int(grid["building_seed"]))
    count = 0
    height_min, height_max = data["generation"]["building_height_range_m"]
    offsets = [(-95, -95), (95, -95), (-95, 95), (95, 95)]
    for ix, bx in enumerate(centers):
        for iy, by in enumerate(centers):
            for slot, (ox, oy) in enumerate(offsets):
                width = rng.randint(38, 76)
                depth = rng.randint(38, 76)
                height = rng.randint(int(height_min), int(height_max))
                # Keep a generous street/building setback in the greybox.
                x = bx + ox
                y = by + oy
                count += 1
                spawn_cube(mesh, "Building_Block_%d_%d_%02d" % (ix, iy, slot),
                           x, y, height/2.0, width, depth, height)

    # POI markers: editor-visible TargetPoints for later mission/actor binding.
    for poi in data["points_of_interest"]:
        spawn_marker(poi["id"], poi["position_m"], unreal.TargetPoint)

    # Player start is separate from the labelled POI anchor.
    start = data["points_of_interest"][0]["position_m"]
    spawn_marker("PlayerStart_OmegaUrban", [start[0], start[1], start[2]], unreal.PlayerStart)

    # Broad navigation volume. Navigation must be built and inspected in Editor.
    nav = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.NavMeshBoundsVolume,
        unreal.Vector(0.0, 0.0, 500.0),
        unreal.Rotator(0.0, 0.0, 0.0)
    )
    if nav:
        nav.set_actor_scale3d(unreal.Vector(2200.0, 2200.0, 20.0))
        nav.set_actor_label("NAV_OmegaUrban_Greybox")
    else:
        log("WARNING: NavMeshBoundsVolume could not be spawned.")

    # Basic daylight setup. Final lighting/materials require art pass and device QA.
    sun = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.DirectionalLight,
        unreal.Vector(0.0, 0.0, 15000.0),
        unreal.Rotator(-45.0, -35.0, 0.0)
    )
    if sun:
        sun.set_actor_label("LIGHT_Sun_Greybox")
    sky = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.SkyLight,
        unreal.Vector(0.0, 0.0, 1000.0),
        unreal.Rotator(0.0, 0.0, 0.0)
    )
    if sky:
        sky.set_actor_label("LIGHT_Sky_Greybox")

    saved = unreal.EditorLevelLibrary.save_current_level()
    if not saved:
        raise RuntimeError("Unreal did not confirm saving the generated level.")
    log("SUCCESS: saved " + LEVEL_PATH + ".L_OmegaUrbanGreybox")
    log("Building masses generated: %d" % count)
    log("POI anchors generated: %d" % len(data["points_of_interest"]))
    log("IMPORTANT: greybox only. Build NavMesh, add gameplay actors, replace cube masses with licensed modular assets, then test.")
    return {"level": LEVEL_PATH, "buildings": count, "pois": len(data["points_of_interest"]), "saved": bool(saved)}

make_city()
