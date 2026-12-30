#!/usr/bin/env python3
"""Static production preflight for Operation Zero; does not run Unreal or create a map."""
import ast
import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CONFIG = ROOT / "Config/OperationZeroTrainingRegion.template.json"
GENERATOR = ROOT / "Tools/Unreal/GenerateOperationZeroTrainingGreybox.py"
POPULATOR = ROOT / "Tools/Unreal/PopulateOperationZeroGameplayActors.py"
CITY_IMPORTER = ROOT / "Tools/Unreal/ImportOmegaProceduralCityMeshes.py"
COMBAT_IMPORTER = ROOT / "Tools/Unreal/ImportOmegaCombatProps.py"
BUILDING_INTEGRATOR = ROOT / "Tools/Unreal/IntegrateOperationZeroCorrectedBuildings.py"
OBJECTIVE_CPP = ROOT / "Source/ProjectOmega/OmegaMissionObjectiveActor.cpp"
OBJECTIVE_H = ROOT / "Source/ProjectOmega/OmegaMissionObjectiveActor.h"
DIRECTOR_CPP = ROOT / "Source/ProjectOmega/OmegaOperationZeroMissionDirector.cpp"
DIRECTOR_H = ROOT / "Source/ProjectOmega/OmegaOperationZeroMissionDirector.h"
TARGET_CPP = ROOT / "Source/ProjectOmega/OmegaTrainingTargetActor.cpp"
TARGET_H = ROOT / "Source/ProjectOmega/OmegaTrainingTargetActor.h"
SAVE_H = ROOT / "Source/ProjectOmega/OmegaSaveGame.h"
CHARACTER_H = ROOT / "Source/ProjectOmega/ProjectOmegaCharacter.h"

EXPECTED_OBJECTIVES = [
    "OZ_REACH_COMMAND_CAMP",
    "OZ_COMPLETE_INFANTRY_RANGE",
    "OZ_REACH_VEHICLE_PAD",
    "OZ_RESCUE_OUTPOST",
    "OZ_REACH_EXTRACTION",
]
EXPECTED_POIS = {
    "POI_PLAYER_START", "POI_COMMAND_CAMP", "POI_INFANTRY_RANGE",
    "POI_VEHICLE_PAD", "POI_RESCUE_OUTPOST", "POI_EXTRACTION_ZONE",
}
EXPECTED_BUILDINGS = {
    "Residential_ThreeStorey_WindowOpeningsFixed",
    "MarketShopfront_WindowOpeningsFixed",
    "MilitaryCheckpoint_GuardPassageOpen",
    "Vehicle_Service_Garage_OpeningsFixed",
    "IndustrialWarehouse_FrontOpeningsFixed",
    "Clinic_TwoStorey_WindowOpeningsFixed",
}
EXPECTED_COMBAT_MESHES = {
    "Omega_Armored_Transport_Vehicle_Blockout",
    "Syrian_Shahin_UAV_Visual_Blockout",
}


def require(condition, message):
    if not condition:
        raise SystemExit("FAIL: " + message)


def read(path):
    require(path.is_file(), "missing required file: " + str(path.relative_to(ROOT)))
    return path.read_text(encoding="utf-8")


def assigned_literal(tree, name):
    for node in ast.walk(tree):
        if isinstance(node, ast.Assign) and any(
            isinstance(target, ast.Name) and target.id == name for target in node.targets
        ):
            return node.value
    return None


def main():
    data = json.loads(read(CONFIG))
    generator_text = read(GENERATOR)
    populator_text = read(POPULATOR)
    city_importer_text = read(CITY_IMPORTER)
    combat_importer_text = read(COMBAT_IMPORTER)
    building_text = read(BUILDING_INTEGRATOR)
    objective_cpp = read(OBJECTIVE_CPP)
    objective_h = read(OBJECTIVE_H)
    director_cpp = read(DIRECTOR_CPP)
    director_h = read(DIRECTOR_H)
    target_cpp = read(TARGET_CPP)
    target_h = read(TARGET_H)
    save_h = read(SAVE_H)
    character_h = read(CHARACTER_H)

    require(data.get("status") == "GREYBOX_DESIGN_SPEC_NOT_AN_UNREAL_MAP",
            "configuration must continue to identify itself as a design spec, not a map")
    require(data.get("engine_target") == "Unreal Engine 5.6", "unexpected engine target")
    bounds = data.get("bounds_m", {})
    require(bounds.get("min") == [0, 0, -80] and bounds.get("max") == [1400, 1400, 420],
            "Operation Zero bounds changed; review generator coordinate assumptions")

    pois = data.get("points_of_interest", [])
    poi_ids = [poi.get("id") for poi in pois]
    require(set(poi_ids) == EXPECTED_POIS and len(poi_ids) == len(EXPECTED_POIS),
            "six unique required POI definitions are not present")
    poi_by_id = {poi["id"]: poi for poi in pois}
    for poi in pois:
        coords = poi.get("center_m")
        require(isinstance(coords, list) and len(coords) == 3,
                "invalid coordinate tuple for " + str(poi.get("id")))
        require(all(isinstance(v, (int, float)) for v in coords),
                "non-numeric coordinates for " + str(poi.get("id")))
        require(0 <= coords[0] <= 1400 and 0 <= coords[1] <= 1400,
                "POI lies outside XY bounds: " + poi["id"])
    route_graph = data.get("route_graph", [])
    require(len(route_graph) == 4, "expected four authored route links")
    for route in route_graph:
        require(route.get("from") in poi_by_id and route.get("to") in poi_by_id,
                "route has an unknown endpoint: " + str(route.get("id")))

    generator_tree = ast.parse(generator_text, filename=str(GENERATOR))
    populator_tree = ast.parse(populator_text, filename=str(POPULATOR))
    building_tree = ast.parse(building_text, filename=str(BUILDING_INTEGRATOR))
    require('"/Game/Worlds/OperationZero/L_OperationZero_Training"' in generator_text,
            "generator map path mismatch")
    require("new_level(LEVEL_PATH)" in generator_text and "save_current_level()" in generator_text,
            "generator must create and save the intended level")
    require("generate()" in generator_text, "generator entry point is not invoked")
    require("unreal.PlayerStart" in generator_text and "unreal.NavMeshBoundsVolume" in generator_text,
            "PlayerStart or NavMesh bounds generation missing")
    require("unreal.TargetPoint" in generator_text, "POI marker generation missing")
    require("QUERY_AND_PHYSICS" in generator_text and "BlockAll" in generator_text,
            "greybox collision setup missing")
    require("training_targets_required" in generator_text,
            "mission director target requirement is not configured")

    objective_specs = assigned_literal(generator_tree, "objective_specs")
    require(isinstance(objective_specs, (ast.List, ast.Tuple)) and len(objective_specs.elts) == 5,
            "generator must define five ordered objective triggers")
    objective_ids = [elt.elts[0].value for elt in objective_specs.elts
                     if isinstance(elt, ast.Tuple) and elt.elts
                     and isinstance(elt.elts[0], ast.Constant)]
    require(objective_ids == EXPECTED_OBJECTIVES,
            "generator objective IDs/order do not match the mission director sequence")
    require("b_complete_on_player_overlap" in generator_text,
            "objective overlap completion configuration missing")

    for poi_id in EXPECTED_POIS:
        require(poi_id in generator_text, "generator does not place " + poi_id)
    require("POI_PLAYER_START" in generator_text and "PlayerStart_OperationZero" in generator_text,
            "player spawn is not tied to the configured start POI")

    require("ObjectiveSequence" in director_cpp and all(x in director_cpp for x in EXPECTED_OBJECTIVES),
            "C++ mission director objective sequence is incomplete")
    require("CanAcceptObjective" in director_cpp and "HandleObjectiveCompleted" in director_cpp,
            "ordered objective acceptance/binding logic missing")
    require("OnObjectiveCompleted.AddUniqueDynamic" in director_cpp,
            "mission director does not bind objective completion events")
    require("NotifyTrainingTargetDestroyed" in director_cpp and "TrainingTargetsRequired" in director_cpp,
            "training target completion gate missing")
    require("OperationZeroCompletedObjectiveIds" in director_cpp and
            "SaveCampaignProgress" in director_cpp and "LoadCampaignProgress" in director_cpp,
            "Operation Zero save/load persistence references missing")
    require("OperationZeroCompletedObjectiveIds" in save_h,
            "save-game schema does not contain Operation Zero progress")

    require("SetGenerateOverlapEvents(true)" in objective_cpp and
            "OnComponentBeginOverlap.AddDynamic" in objective_cpp,
            "objective trigger overlap event setup missing")
    require("ECC_Pawn" in objective_cpp and "AProjectOmegaCharacter" in objective_cpp,
            "objective trigger does not filter for the player character")
    require("bCompleteOnPlayerOverlap" in objective_h,
            "objective actor overlap property missing")
    require("CanAcceptTrainingTargetDamage" in target_cpp and "TakeDamage" in target_cpp,
            "training target mission lock/damage path missing")
    require("NotifyTrainingTargetDestroyed" in target_cpp and "Destroy()" in target_cpp,
            "training target destruction notification missing")
    require("MaximumHealth" in target_h and "StaticMeshComponent" in target_h,
            "damageable target component/health fields missing")
    require("TouchMove" in character_h and "TouchAim" in character_h,
            "mobile character controls references missing")

    require("populate()" in populator_text, "gameplay actor population entry point is not invoked")
    require("load_map(LEVEL_PATH)" in populator_text and "save_current_level()" in populator_text,
            "population script must explicitly load and save Operation Zero")
    require("remove_existing_actor(label)" in populator_text,
            "prototype population must replace its own exact labels on rerun")
    require('"OZ_Production_VehicleWorkshop", (1110, 520, 0)' in building_text,
            "vehicle workshop must remain clear of the armored transport spawn pad")
    require('"OZ_Armored_Transport_Prototype", [960, 440, 1.5]' in populator_text,
            "armored transport prototype must remain anchored to the vehicle-pad POI")
    for class_name in (
        "OmegaEnemyCharacter", "OmegaSquadCharacter",
        "OmegaArcadeVehiclePawn", "OmegaAirVehiclePawn",
    ):
        require(class_name in populator_text, "missing gameplay actor class reference: " + class_name)
    for mesh_name in EXPECTED_COMBAT_MESHES:
        require(mesh_name in populator_text and mesh_name + ".obj" in combat_importer_text,
                "required prototype mesh is not wired to the combat importer: " + mesh_name)
    require("AssetsSource" in combat_importer_text and "import_asset_tasks" in combat_importer_text,
            "combat source importer path/task setup missing")

    for mesh_name in EXPECTED_BUILDINGS:
        require(mesh_name + ".obj" in city_importer_text,
                "corrected building is absent from city importer: " + mesh_name)
        require(mesh_name in building_text,
                "corrected building is absent from Operation Zero integration: " + mesh_name)
    placements = assigned_literal(building_tree, "PLACEMENTS")
    require(isinstance(placements, (ast.List, ast.Tuple)) and len(placements.elts) == 6,
            "expected six corrected production building placements")
    require("load_map(LEVEL_PATH)" in building_text and "save_current_level()" in building_text,
            "building integration must explicitly load and save Operation Zero")

    print("PASS: Operation Zero static production readiness preflight")
    print("Config: 6 unique POIs | 4 route links | 5 ordered objectives")
    print("Gameplay: mission director, overlap triggers, 3-target gate and save/load references")
    print("Editor pipeline: greybox generator, rerunnable actor population and 6 corrected building placements")
    print("Placement safety: vehicle workshop separated from armored transport spawn pad")
    print("Prototype imports: armored transport + Shahin UAV source mappings")
    print("LIMIT: no Unreal compile, asset import, .umap generation, NavMesh build, visual QA or Android runtime test was performed.")


if __name__ == "__main__":
    main()
