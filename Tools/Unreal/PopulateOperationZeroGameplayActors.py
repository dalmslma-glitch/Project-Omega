# PROJECT OMEGA — Populate Operation Zero with gameplay actor prototypes
# Run in Unreal Editor 5.6 AFTER GenerateOperationZeroTrainingGreybox.py and
# AFTER importing AssetsSource/CombatProps with ImportOmegaCombatProps.py.
# This places C++ prototype actors; it does not create final character art or mission logic.
import unreal

LEVEL_PATH = "/Game/Worlds/OperationZero/L_OperationZero_Training"
ASSET_ROOT = "/Game/Combat/Props/"

def required_class(path):
    cls = unreal.load_class(None, path)
    if not cls:
        raise RuntimeError("Required compiled C++ class unavailable: " + path + ". Compile the Unreal project first.")
    return cls

def required_mesh(name):
    mesh = unreal.EditorAssetLibrary.load_asset(ASSET_ROOT + name + "." + name)
    if not mesh:
        raise RuntimeError("Missing imported mesh: " + ASSET_ROOT + name)
    return mesh

def spawn(cls, label, xyz_m, yaw=0.0):
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        cls, unreal.Vector(xyz_m[0]*100.0, xyz_m[1]*100.0, xyz_m[2]*100.0),
        unreal.Rotator(0.0, yaw, 0.0))
    if not actor:
        raise RuntimeError("Failed to spawn " + label)
    actor.set_actor_label(label)
    return actor

def assign_visual(actor, mesh, component_class):
    component = actor.get_component_by_class(component_class)
    if not component:
        raise RuntimeError("Visual component missing on " + actor.get_actor_label())
    component.set_static_mesh(mesh)

def remove_existing_actor(label):
    for actor in unreal.EditorLevelLibrary.get_all_level_actors():
        if actor.get_actor_label() == label:
            if not unreal.EditorLevelLibrary.destroy_actor(actor):
                raise RuntimeError("Could not replace existing generated actor: " + label)

def populate():
    if not unreal.EditorLoadingAndSavingUtils.load_map(LEVEL_PATH):
        raise RuntimeError("Could not open Operation Zero map. Generate the greybox first.")
    enemy_class = required_class("/Script/ProjectOmega.OmegaEnemyCharacter")
    squad_class = required_class("/Script/ProjectOmega.OmegaSquadCharacter")
    ground_class = required_class("/Script/ProjectOmega.OmegaArcadeVehiclePawn")
    air_class = required_class("/Script/ProjectOmega.OmegaAirVehiclePawn")
    apc_mesh = required_mesh("Omega_Armored_Transport_Vehicle_Blockout")
    uav_mesh = required_mesh("Syrian_Shahin_UAV_Visual_Blockout")

    # Replace only actors owned by this script so repeated runs do not duplicate prototypes.
    generated_labels = [
        "OZ_Armored_Transport_Prototype", "OZ_Shahin_UAV_Prototype",
        "OZ_Enemy_Prototype_01", "OZ_Enemy_Prototype_02",
        "OZ_Enemy_Prototype_03", "OZ_Enemy_Prototype_04",
        "OZ_Squad_Prototype_01", "OZ_Squad_Prototype_02",
        "OZ_Squad_Prototype_03",
    ]
    for label in generated_labels:
        remove_existing_actor(label)

    # Ground transport and the Shahin-themed UAV visual prototype.
    # Keep the vehicle on the vehicle-pad POI; the garage is placed separately.
    apc = spawn(ground_class, "OZ_Armored_Transport_Prototype", [960, 440, 1.5], 90.0)
    assign_visual(apc, apc_mesh, unreal.StaticMeshComponent)
    uav = spawn(air_class, "OZ_Shahin_UAV_Prototype", [1080, 470, 15], 90.0)
    assign_visual(uav, uav_mesh, unreal.StaticMeshComponent)

    # AI pawns use their C++ default AI controller classes. Navigation must be built in Editor.
    enemy_points = [[390, 600, 1.5], [470, 650, 1.5], [1110, 900, 1.5], [1160, 960, 1.5]]
    for index, point in enumerate(enemy_points):
        spawn(enemy_class, "OZ_Enemy_Prototype_%02d" % (index+1), point, 180.0)
    squad_points = [[665, 360, 1.5], [690, 350, 1.5], [715, 360, 1.5]]
    for index, point in enumerate(squad_points):
        soldier = spawn(squad_class, "OZ_Squad_Prototype_%02d" % (index+1), point, 0.0)
        soldier.set_editor_property("formation_slot_index", index)

    if not unreal.EditorLevelLibrary.save_current_level():
        raise RuntimeError("Unreal did not confirm saving populated Operation Zero level.")
    unreal.log("[OMEGA Operation Zero] Added 1 armored transport, 1 Shahin-themed UAV, 4 enemy pawns and 3 squad pawns.")
    unreal.log("[OMEGA Operation Zero] Verify AI possession, NavMesh, mesh scale, collision, and all spawn locations manually.")
    unreal.log("[OMEGA Operation Zero] Character skeletal meshes/animations and mission progression remain unassigned.")
    return True

populate()
