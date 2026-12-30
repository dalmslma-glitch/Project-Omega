# PROJECT OMEGA — Replace selected Operation Zero greybox buildings with corrected modular meshes.
# Run inside Unreal Editor 5.6 AFTER importing city meshes and opening L_OperationZero_Training.
# This script removes only named greybox building actors; it preserves terrain, routes, POIs,
# mission actors, lighting, nav bounds, and every source asset.
import unreal

LEVEL_PATH = "/Game/Worlds/OperationZero/L_OperationZero_Training"
BUILDING_ROOT = "/Game/Worlds/ModularCity/Buildings"

# Existing greybox actor label -> imported mesh stem, local position in metres, uniform scale.
# Remaining large city buildings are intentionally reserved for a later urban showcase level.
PLACEMENTS = [
    ("OZ_Command_Barracks", "Residential_ThreeStorey_WindowOpeningsFixed",
     "OZ_Production_Barracks_Residential", (700, 390, 0), 0.78),
    ("OZ_Command_Store", "MarketShopfront_WindowOpeningsFixed",
     "OZ_Production_FieldSupplyShop", (620, 390, 0), 0.72),
    (None, "MilitaryCheckpoint_GuardPassageOpen",
     "OZ_Production_EntryCheckpoint", (700, 105, 0), 0.58),
    (None, "Vehicle_Service_Garage_OpeningsFixed",
     "OZ_Production_VehicleWorkshop", (1110, 520, 0), 0.62),
    (None, "IndustrialWarehouse_FrontOpeningsFixed",
     "OZ_Production_LogisticsWarehouse", (1190, 400, 0), 0.58),
    ("OZ_Rescue_Shelter", "Clinic_TwoStorey_WindowOpeningsFixed",
     "OZ_Production_RescueClinic", (1030, 930, 0), 0.62),
]

def fail(message):
    unreal.log_error("[OMEGA Building Integration] " + message)
    raise RuntimeError(message)

def mesh_asset(stem):
    path = BUILDING_ROOT + "/" + stem + "." + stem
    asset = unreal.EditorAssetLibrary.load_asset(path)
    if not asset:
        fail("Missing imported Static Mesh: " + path)
    return asset

def actor_label(actor):
    return actor.get_actor_label()

def remove_actor_by_label(label):
    matches = [a for a in unreal.EditorLevelLibrary.get_all_level_actors()
               if actor_label(a) == label]
    for actor in matches:
        if not unreal.EditorLevelLibrary.destroy_actor(actor):
            fail("Could not remove greybox actor: " + label)
    return len(matches)

def spawn_building(stem, label, position_m, scale, mesh):
    location = unreal.Vector(position_m[0] * 100.0,
                             position_m[1] * 100.0,
                             position_m[2] * 100.0)
    actor = unreal.EditorLevelLibrary.spawn_actor_from_class(
        unreal.StaticMeshActor, location, unreal.Rotator(0, 0, 0))
    if not actor:
        fail("Could not spawn production building: " + label)
    component = actor.get_editor_property("static_mesh_component")
    component.set_static_mesh(mesh)
    component.set_collision_enabled(unreal.CollisionEnabled.QUERY_AND_PHYSICS)
    component.set_collision_profile_name("BlockAll")
    actor.set_actor_scale3d(unreal.Vector(scale, scale, scale))
    actor.set_actor_label(label)
    return actor

def integrate():
    if not unreal.EditorAssetLibrary.does_asset_exist(
            LEVEL_PATH + ".L_OperationZero_Training"):
        fail("Operation Zero map asset is missing: " + LEVEL_PATH)
    # Verify every mesh before touching any actor in the level.
    loaded = [(old_label, stem, new_label, pos, scale, mesh_asset(stem))
              for old_label, stem, new_label, pos, scale in PLACEMENTS]

    # Load the intended level explicitly to avoid editing another open map.
    if not unreal.EditorLoadingAndSavingUtils.load_map(LEVEL_PATH):
        fail("Could not load " + LEVEL_PATH)

    for old_label, stem, new_label, pos, scale, mesh in loaded:
        if old_label:
            remove_actor_by_label(old_label)
        # Idempotent reruns replace only actors created by this integration script.
        remove_actor_by_label(new_label)
        spawn_building(stem, new_label, pos, scale, mesh)

    if not unreal.EditorLevelLibrary.save_current_level():
        fail("Unreal did not confirm saving the integrated level.")
    unreal.log("[OMEGA Building Integration] SUCCESS: %d corrected buildings placed." %
               len(loaded))
    unreal.log("[OMEGA Building Integration] Original source meshes and unrelated level actors preserved.")
    unreal.log("[OMEGA Building Integration] Visual fit, overlap, lighting, NavMesh and Android QA remain required.")
    return len(loaded)

integrate()
