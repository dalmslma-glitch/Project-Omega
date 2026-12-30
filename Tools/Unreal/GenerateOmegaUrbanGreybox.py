# PROJECT OMEGA — Unreal Editor Python procedural city greybox generator
# Run ONLY inside Unreal Editor 5.6 with Python Editor Script Plugin enabled.
# Requires the 35 source meshes to be imported first with ImportOmegaProceduralCityMeshes.py.
# Generates a fictional city greybox populated with the actual imported building blockout meshes.
import json
import os
import random
import unreal

ROOT = unreal.Paths.project_dir()
CONFIG = os.path.join(ROOT, "Config", "OmegaUrbanGreyboxLayout.json")
LEVEL_PATH = "/Game/Worlds/UrbanPrototype/L_OmegaUrbanGreybox"
MESH_PATH = "/Engine/BasicShapes/Cube.Cube"

BUILDING_ASSETS = {
    "residential": [
        "Residential_ThreeStorey_WindowOpeningsFixed",
        "Apartment_FourStorey_WindowOpeningsFixed",
    ],
    "commercial": [
        "MarketShopfront_WindowOpeningsFixed",
    ],
    "industrial": [
        "IndustrialWarehouse_FrontOpeningsFixed",
        "Vehicle_Service_Garage_OpeningsFixed",
    ],
    "civic": [
        "Clinic_TwoStorey_WindowOpeningsFixed",
        "Public_School_Block_FacadeOpeningsFixed",
    ],
}

def log(message):
    unreal.log("[OMEGA City Greybox] " + str(message))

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
    component.set_collision_profile_name("BlockAll")
    actor.set_actor_scale3d(unreal.Vector(float(sx), float(sy), float(sz)))
    actor.set_actor_label(label)
    return actor

def spawn_building_mesh(mesh, label, x, y, yaw):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.StaticMeshActor,
        unreal.Vector(meters_to_cm(x), meters_to_cm(y), 0.0),
        unreal.Rotator(0.0, float(yaw), 0.0)
    )
    if not actor:
        raise RuntimeError("Could not spawn building mesh: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(mesh)
    component.set_collision_profile_name("BlockAll")
    component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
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

def nearest_district_style(x, y, districts):
    district = min(
        districts,
        key=lambda item: (float(item["center_m"][0]) - x) ** 2
                         + (float(item["center_m"][1]) - y) ** 2
    )
    style = district["building_style"]
    if style not in BUILDING_ASSETS:
        raise RuntimeError("Unsupported district building style: " + str(style))
    return district["id"], style

def spawn_prop_mesh(mesh, label, x, y, z=0.0, yaw=0.0):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.StaticMeshActor,
        unreal.Vector(meters_to_cm(x), meters_to_cm(y), meters_to_cm(z)),
        unreal.Rotator(0.0, float(yaw), 0.0)
    )
    if not actor:
        raise RuntimeError("Could not spawn city prop: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(mesh)
    component.set_collision_profile_name("BlockAll")
    component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
    actor.set_actor_label(label)
    return actor

def make_city():
    if not os.path.isfile(CONFIG):
        raise RuntimeError("Missing layout JSON: " + CONFIG)
    with open(CONFIG, "r", encoding="utf-8") as handle:
        data = json.load(handle)
    if data.get("status") != "PROCEDURAL_GREYBOX_LAYOUT_NOT_REAL_CITY_DATA":
        raise RuntimeError("Unexpected layout status; refusing to generate.")

    level_asset = LEVEL_PATH + "." + LEVEL_PATH.rsplit("/", 1)[-1]
    if unreal.EditorAssetLibrary.does_asset_exist(level_asset):
        raise RuntimeError("Refusing to overwrite existing level: " + level_asset)

    cube = unreal.EditorAssetLibrary.load_asset(MESH_PATH)
    if not cube:
        raise RuntimeError("Engine BasicShapes Cube not found: " + MESH_PATH)

    # Require the imported architectural meshes; do not silently substitute cubes.
    building_meshes = {}
    for style, asset_names in BUILDING_ASSETS.items():
        for asset_name in asset_names:
            asset_path = "/Game/Worlds/ModularCity/Buildings/" + asset_name + "." + asset_name
            mesh = unreal.EditorAssetLibrary.load_asset(asset_path)
            if not mesh:
                raise RuntimeError(
                    "Required building mesh is not imported: " + asset_path
                    + ". Run ImportOmegaProceduralCityMeshes.py first."
                )
            building_meshes[asset_name] = mesh

    checkpoint_path = "/Game/Worlds/ModularCity/Buildings/MilitaryCheckpoint_GuardPassageOpen.MilitaryCheckpoint_GuardPassageOpen"\n    checkpoint_mesh = unreal.EditorAssetLibrary.load_asset(checkpoint_path)\n    if not checkpoint_mesh:\n        raise RuntimeError("Required corrected military checkpoint mesh is not imported: " + checkpoint_path)\n\n    # Require street-prop imports as well; do not silently omit city infrastructure.
    prop_names = [
        "Streetlight_Modular",
        "TrafficSignal_Modular",
        "JerseyBarrier_Modular",
        "StreetBollard_Modular",
    ]
    prop_meshes = {}
    for asset_name in prop_names:
        asset_path = "/Game/Worlds/ModularCity/Props/" + asset_name + "." + asset_name
        mesh = unreal.EditorAssetLibrary.load_asset(asset_path)
        if not mesh:
            raise RuntimeError(
                "Required city prop is not imported: " + asset_path
                + ". Run ImportOmegaProceduralCityMeshes.py first."
            )
        prop_meshes[asset_name] = mesh

    unreal.EditorLevelLibrary.new_level(LEVEL_PATH)
    log("Created new level: " + LEVEL_PATH)

    extent = float(data["generation"]["ground_extent_m"])
    spawn_cube(cube, "CITY_Ground_Greybox", 0, 0, -0.5, extent, extent, 1.0)

    grid = data["grid"]
    arterial_positions = grid["arterial_positions_m"]
    arterial_width = float(grid["arterial_width_m"])
    local_width = float(grid["local_road_width_m"])

    # Main roads form a connected orthogonal grid.
    for index, x in enumerate(arterial_positions):
        spawn_cube(cube, "Road_NS_%02d" % index, x, 0, 0.08,
                   arterial_width, extent, 0.16)
    for index, y in enumerate(arterial_positions):
        spawn_cube(cube, "Road_EW_%02d" % index, 0, y, 0.09,
                   extent, arterial_width, 0.18)

    # Sidewalk strips alongside every arterial.
    sidewalk = float(grid["sidewalk_width_m"])
    for index, x in enumerate(arterial_positions):
        for side in (-1, 1):
            spawn_cube(cube, "Walk_NS_%02d_%s" % (index, side),
                       x + side * (arterial_width/2 + sidewalk/2), 0, 0.18,
                       sidewalk, extent, 0.36)
    for index, y in enumerate(arterial_positions):
        for side in (-1, 1):
            spawn_cube(cube, "Walk_EW_%02d_%s" % (index, side),
                       0, y + side * (arterial_width/2 + sidewalk/2), 0.19,
                       extent, sidewalk, 0.38)

    # Secondary streets connect block interiors.
    centers = grid["block_centers_m"]
    for ix, x in enumerate(centers):
        for iy, y in enumerate(centers):
            spawn_cube(cube, "LocalRoad_X_%d_%d" % (ix, iy), x, y, 0.07,
                       360, local_width, 0.14)
            spawn_cube(cube, "LocalRoad_Y_%d_%d" % (ix, iy), x, y, 0.07,
                       local_width, 360, 0.14)

    # Place four real imported building meshes in each of the 16 blocks.
    # Their source dimensions are authored in centimetres and are left at 1:1 scale.
    rng = random.Random(int(grid["building_seed"]))
    offsets = [(-95, -95), (95, -95), (-95, 95), (95, 95)]
    districts = data.get("districts", [])
    if not districts:
        raise RuntimeError("No district definitions found in city layout.")
    building_count = 0
    style_counts = {}
    for ix, bx in enumerate(centers):
        for iy, by in enumerate(centers):
            for slot, (ox, oy) in enumerate(offsets):
                x = float(bx) + ox
                y = float(by) + oy
                district_id, style = nearest_district_style(x, y, districts)
                asset_name = rng.choice(BUILDING_ASSETS[style])
                mesh = building_meshes[asset_name]
                yaw = rng.choice([0, 90, 180, 270])
                label = "Building_%s_%d_%d_%02d_%s" % (
                    district_id, ix, iy, slot, asset_name
                )
                spawn_building_mesh(mesh, label, x, y, yaw)
                building_count += 1
                style_counts[style] = style_counts.get(style, 0) + 1

    # Streetlights on the sidewalks beside the main arterial grid.
    streetlight_count = 0
    streetlight_offsets = [-750, -250, 250, 750]
    for road_x in arterial_positions:
        for y in streetlight_offsets:
            for side in (-1, 1):
                spawn_prop_mesh(
                    prop_meshes["Streetlight_Modular"],
                    "Streetlight_NS_%02d_%d_%d" % (streetlight_count, int(y), side),
                    float(road_x) + side * (arterial_width / 2.0 + sidewalk / 2.0),
                    y, 0.0, 0.0
                )
                streetlight_count += 1
    for road_y in arterial_positions:
        for x in streetlight_offsets:
            for side in (-1, 1):
                spawn_prop_mesh(
                    prop_meshes["Streetlight_Modular"],
                    "Streetlight_EW_%02d_%d_%d" % (streetlight_count, int(x), side),
                    x,
                    float(road_y) + side * (arterial_width / 2.0 + sidewalk / 2.0),
                    0.0, 90.0
                )
                streetlight_count += 1

    # Traffic signals at the nine central arterial intersections.
    signal_count = 0
    for x in arterial_positions[1:-1]:
        for y in arterial_positions[1:-1]:
            for dx, dy, yaw in [(-1, -1, 0), (1, -1, 90), (1, 1, 180), (-1, 1, 270)]:
                spawn_prop_mesh(
                    prop_meshes["TrafficSignal_Modular"],
                    "TrafficSignal_%02d" % signal_count,
                    float(x) + dx * (arterial_width / 2.0 + 4.0),
                    float(y) + dy * (arterial_width / 2.0 + 4.0),
                    0.0, yaw
                )
                signal_count += 1

    # Bollards mark selected public/service POIs without blocking the road grid.
    bollard_count = 0
    for poi in data["points_of_interest"]:
        if poi.get("type") in ("market_square", "clinic", "command_post", "extraction"):
            px, py, _ = poi["position_m"]
            for dx, dy in [(-5, -5), (5, -5), (-5, 5), (5, 5)]:
                spawn_prop_mesh(
                    prop_meshes["StreetBollard_Modular"],
                    "Bollard_%02d" % bollard_count,
                    float(px) + dx, float(py) + dy, 0.0, 0.0
                )
                bollard_count += 1

    # Barriers form a small fictional control point near the north checkpoint.
    checkpoint = next((p for p in data["points_of_interest"] if p.get("type") == "checkpoint"), None)
    if checkpoint:
        cx, cy, _ = checkpoint["position_m"]
        for index, offset in enumerate([-7.5, -4.5, -1.5, 1.5, 4.5, 7.5]):
            spawn_prop_mesh(
                prop_meshes["JerseyBarrier_Modular"],
                "Checkpoint_Barrier_%02d" % index,
                float(cx) + offset, float(cy) - 12.0, 0.0, 0.0
            )

    # Modular security fence creates a controlled checkpoint perimeter with a vehicle gate.
    fence_path = "/Game/Worlds/ModularCity/Architecture/SecurityFence_Module.SecurityFence_Module"
    fence_mesh = unreal.EditorAssetLibrary.load_asset(fence_path)
    if not fence_mesh:
        raise RuntimeError(
            "Required checkpoint fence is not imported: " + fence_path
            + ". Run ImportOmegaProceduralCityMeshes.py first."
        )
    fence_count = 0
    if checkpoint:
        cx, cy, _ = checkpoint["position_m"]
        # Rear fence line: leave a 23 m central opening for the guard-room structure.
        for offset in [-14.85, -11.55, 11.55, 14.85]:
            spawn_prop_mesh(
                fence_mesh, "Checkpoint_Fence_Rear_%02d" % fence_count,
                float(cx) + offset, float(cy) + 20.0, 0.0, 0.0
            )
            fence_count += 1
        # Place the two-room checkpoint on the centreline; side returns stay outside its footprint.\n        spawn_building_mesh(checkpoint_mesh, "Checkpoint_GuardRooms_Corrected", float(cx), float(cy) + 15.0, 0.0)\n        # Side returns connect the rear fence to the barrier line, keeping the centre lane open.
        for side in (-1, 1):
            for index in range(10):
                spawn_prop_mesh(
                    fence_mesh, "Checkpoint_Fence_Side_%d_%02d" % (side, index),
                    float(cx) + side * 16.75,
                    float(cy) - 10.35 + index * 3.3,
                    0.0, 90.0
                )
                fence_count += 1

    # POI markers: editor-visible TargetPoints for later mission/actor binding.
    for poi in data["points_of_interest"]:
        spawn_marker(poi["id"], poi["position_m"], unreal.TargetPoint)

    start = data["points_of_interest"][0]["position_m"]
    spawn_marker("PlayerStart_OmegaUrban", start, unreal.PlayerStart)

    nav = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.NavMeshBoundsVolume,
        unreal.Vector(0.0, 0.0, 500.0),
        unreal.Rotator(0.0, 0.0, 0.0)
    )
    if nav:
        nav.set_actor_scale3d(unreal.Vector(2200.0, 2200.0, 20.0))
        nav.set_actor_label("NAV_OmegaUrban_Greybox")
    else:
        raise RuntimeError("Could not spawn NavMeshBoundsVolume.")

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
    log("Imported building meshes placed: %d" % building_count)
    log("Streetlights: %d | traffic signals: %d | bollards: %d | checkpoint barriers: %d | fence panels: %d" % (streetlight_count, signal_count, bollard_count, 6 if checkpoint else 0, fence_count))
    log("District distribution: " + json.dumps(style_counts, sort_keys=True))
    log("POI anchors generated: %d" % len(data["points_of_interest"]))
    log("NOTE: source meshes use placeholder materials and still require visual, collision, NavMesh and Android QA.")
    return {
        "level": LEVEL_PATH,
        "buildings": building_count,
        "districts": style_counts,
        "pois": len(data["points_of_interest"]),
        "streetlights": streetlight_count,
        "traffic_signals": signal_count,
        "bollards": bollard_count,
        "checkpoint_barriers": 6 if checkpoint else 0,
        "checkpoint_fence_panels": fence_count,
        "saved": bool(saved),
    }

make_city()
