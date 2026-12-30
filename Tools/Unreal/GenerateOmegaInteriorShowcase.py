# PROJECT OMEGA — Unreal Editor 5.6 interior showcase blockout
# Run inside Unreal Editor after ImportOmegaProceduralCityMeshes.py.
# Creates a separate, fictional modular interior test level; it does not modify the urban greybox.
import unreal

LEVEL_PATH = "/Game/Worlds/ModularCity/Interiors/L_OmegaInteriorShowcase"
CUBE_PATH = "/Engine/BasicShapes/Cube.Cube"
INTERIOR_PATH = "/Game/Worlds/ModularCity/Interiors/"

REQUIRED_MESHES = [
    "Interior_Door_Assembly", "Ceiling_Light_Fixture",
    "Kitchen_Counter_Module", "Kitchen_Sink_Unit",
    "Office_Desk_Modular", "Dining_Table_Set",
    "Storage_Cabinet_Modular", "Bathroom_Fixture_Set",
    "Barracks_Bunk_Bed", "Military_Locker_Unit",
    "Field_Equipment_Crate", "Command_Radio_Console",
    "Workshop_Bench", "Server_Rack_Unit",
]

def cm(meters):
    return float(meters) * 100.0

def spawn_box(cube, label, x, y, z, sx, sy, sz):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.StaticMeshActor,
        unreal.Vector(cm(x), cm(y), cm(z)),
        unreal.Rotator(0.0, 0.0, 0.0))
    if not actor:
        raise RuntimeError("Could not spawn room blockout: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(cube)
    component.set_collision_profile_name("BlockAll")
    component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
    actor.set_actor_scale3d(unreal.Vector(float(sx), float(sy), float(sz)))
    actor.set_actor_label(label)
    return actor

def spawn_furniture(meshes, mesh_name, label, x, y, z=0.0, yaw=0.0, scale=1.0):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.StaticMeshActor,
        unreal.Vector(cm(x), cm(y), cm(z)),
        unreal.Rotator(0.0, float(yaw), 0.0))
    if not actor:
        raise RuntimeError("Could not spawn interior prop: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(meshes[mesh_name])
    component.set_collision_profile_name("BlockAll")
    component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
    actor.set_actor_scale3d(unreal.Vector(scale, scale, scale))
    actor.set_actor_label(label)
    return actor

def build_interior_showcase():
    asset_path = LEVEL_PATH + "." + LEVEL_PATH.rsplit("/", 1)[-1]
    if unreal.EditorAssetLibrary.does_asset_exist(asset_path):
        raise RuntimeError("Refusing to overwrite existing level: " + asset_path)

    cube = unreal.EditorAssetLibrary.load_asset(CUBE_PATH)
    if not cube:
        raise RuntimeError("Engine cube missing: " + CUBE_PATH)

    meshes = {}
    for name in REQUIRED_MESHES:
        path = INTERIOR_PATH + name + "." + name
        mesh = unreal.EditorAssetLibrary.load_asset(path)
        if not mesh:
            raise RuntimeError("Required imported interior mesh missing: " + path)
        meshes[name] = mesh

    unreal.EditorLevelLibrary.new_level(LEVEL_PATH)

    # 24 x 18 m single-storey room shell. Cube dimensions are 100 cm at unit scale.
    spawn_box(cube, "Interior_Floor_Blockout", 0, 0, -0.10, 24.0, 18.0, 0.20)
    spawn_box(cube, "Interior_Ceiling_Blockout", 0, 0, 4.10, 24.0, 18.0, 0.20)
    # Front wall is split around a real 2 m doorway opening; the door mesh is not
    # simply layered over a solid wall. A lintel closes the wall above the frame.
    spawn_box(cube, "Interior_Front_Wall_Left", -6.5, -9.0, 2.0, 11.0, 0.25, 4.0)
    spawn_box(cube, "Interior_Front_Wall_Right", 6.5, -9.0, 2.0, 11.0, 0.25, 4.0)
    spawn_box(cube, "Interior_Front_Door_Lintel", 0.0, -9.0, 3.25, 2.0, 0.25, 1.5)
    spawn_box(cube, "Interior_Rear_Wall", 0.0, 9.0, 2.0, 24.0, 0.25, 4.0)
    for x in (-12.0, 12.0):
        spawn_box(cube, "Interior_Perimeter_Wall_X_%s" % int(x), x, 0, 2.0, 0.25, 18.0, 4.0)

    # Three open functional bays; short partitions preserve 2 m circulation gaps.
    spawn_box(cube, "Partition_Barracks_Left", -4.0, -5.8, 1.5, 0.18, 6.4, 3.0)
    spawn_box(cube, "Partition_Command_Centre", 4.0, 5.8, 1.5, 0.18, 6.4, 3.0)
    spawn_box(cube, "Partition_Service_Bay", 0.0, 0.0, 1.5, 8.0, 0.18, 3.0)

    # Entry door and lighting placeholders.
    spawn_furniture(meshes, "Interior_Door_Assembly", "Door_Entry_Showcase", 0.0, -8.65, 0.0, 0.0)
    for index, (x, y) in enumerate([(-7, -5), (0, -5), (7, -5), (-7, 5), (0, 5), (7, 5)]):
        spawn_furniture(meshes, "Ceiling_Light_Fixture", "Ceiling_Light_%02d" % index, x, y, 3.85)

    # Barracks bay: sleeping, lockers and personal equipment.
    spawn_furniture(meshes, "Barracks_Bunk_Bed", "Barracks_Bunk_A", -8.5, -5.5, 0.0, 90.0)
    spawn_furniture(meshes, "Barracks_Bunk_Bed", "Barracks_Bunk_B", -8.5, 1.5, 0.0, 90.0)
    spawn_furniture(meshes, "Military_Locker_Unit", "Barracks_Locker_A", -10.3, -2.0)
    spawn_furniture(meshes, "Military_Locker_Unit", "Barracks_Locker_B", -10.3, 0.0)
    spawn_furniture(meshes, "Field_Equipment_Crate", "Barracks_Equipment_Crate", -6.0, 2.0)

    # Command bay: radio console, office desk and server equipment.
    spawn_furniture(meshes, "Command_Radio_Console", "Command_Radio_Console_Main", 7.0, 6.5, 0.0, 180.0)
    spawn_furniture(meshes, "Office_Desk_Modular", "Command_Officer_Desk", 8.5, 2.5, 0.0, 180.0)
    spawn_furniture(meshes, "Server_Rack_Unit", "Command_Server_Rack_A", 10.0, 6.5, 0.0, 180.0)
    spawn_furniture(meshes, "Server_Rack_Unit", "Command_Server_Rack_B", 10.0, 4.0, 0.0, 180.0)
    spawn_furniture(meshes, "Storage_Cabinet_Modular", "Command_Storage", 6.0, 2.0)

    # Shared service bay: dining, kitchen, maintenance and washroom fixtures.
    spawn_furniture(meshes, "Kitchen_Counter_Module", "Kitchen_Counter", -1.5, -6.5, 0.0, 90.0)
    spawn_furniture(meshes, "Kitchen_Sink_Unit", "Kitchen_Sink", 1.5, -6.5, 0.0, 90.0)
    spawn_furniture(meshes, "Dining_Table_Set", "Dining_Table", 3.0, -5.0)
    spawn_furniture(meshes, "Workshop_Bench", "Maintenance_Workbench", 7.0, -5.5, 0.0, 90.0)
    spawn_furniture(meshes, "Bathroom_Fixture_Set", "Washroom_Fixture_Set", 9.5, -6.0, 0.0, 180.0)

    # Basic sun/sky actors make the level inspectable; final lighting is a later art pass.
    sun = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.DirectionalLight, unreal.Vector(0.0, 0.0, 1200.0),
        unreal.Rotator(-45.0, -35.0, 0.0))
    if sun:
        sun.set_actor_label("Interior_Showcase_Sun")
    sky = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.SkyLight, unreal.Vector(0.0, 0.0, 500.0),
        unreal.Rotator(0.0, 0.0, 0.0))
    if sky:
        sky.set_actor_label("Interior_Showcase_Sky")

    nav = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.NavMeshBoundsVolume, unreal.Vector(0.0, 0.0, 250.0),
        unreal.Rotator(0.0, 0.0, 0.0))
    if not nav:
        raise RuntimeError("Could not create interior NavMesh bounds.")
    nav.set_actor_scale3d(unreal.Vector(2600.0, 2000.0, 500.0))
    nav.set_actor_label("NAV_Interior_Showcase")

    if not unreal.EditorLevelLibrary.save_current_level():
        raise RuntimeError("Unreal did not confirm saving the interior showcase level.")
    unreal.log("[OMEGA Interior] Saved " + asset_path)
    unreal.log("[OMEGA Interior] Required imported meshes placed: %d" % len(REQUIRED_MESHES))
    unreal.log("[OMEGA Interior] NOTE: blockout room and prop placement require visual, collision, NavMesh and Android QA.")

build_interior_showcase()
