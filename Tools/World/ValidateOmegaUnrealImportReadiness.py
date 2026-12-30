#!/usr/bin/env python3
"""Static/source-file preflight for Unreal OBJ import and Operation Zero map creation."""
import ast
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CITY_IMPORTER = ROOT / "Tools/Unreal/ImportOmegaProceduralCityMeshes.py"
COMBAT_IMPORTER = ROOT / "Tools/Unreal/ImportOmegaCombatProps.py"
GREYBOX_GENERATOR = ROOT / "Tools/Unreal/GenerateOperationZeroTrainingGreybox.py"
PROJECT = ROOT / "ProjectOmega.uproject"

def require(condition, message):
    if not condition:
        raise SystemExit("FAIL: " + message)

def read(path):
    require(path.is_file(), "missing required file: " + str(path.relative_to(ROOT)))
    return path.read_text(encoding="utf-8")

def assigned(tree, name):
    for node in ast.walk(tree):
        if isinstance(node, (ast.Assign, ast.AnnAssign)):
            targets = node.targets if isinstance(node, ast.Assign) else [node.target]
            if any(isinstance(t, ast.Name) and t.id == name for t in targets):
                return node.value
    return None

def main():
    city_text = read(CITY_IMPORTER)
    combat_text = read(COMBAT_IMPORTER)
    generator_text = read(GREYBOX_GENERATOR)
    project_text = read(PROJECT)

    city_tree = ast.parse(city_text, filename=str(CITY_IMPORTER))
    combat_tree = ast.parse(combat_text, filename=str(COMBAT_IMPORTER))
    ast.parse(generator_text, filename=str(GREYBOX_GENERATOR))

    groups_node = assigned(city_tree, "ASSET_GROUPS")
    combat_node = assigned(combat_tree, "EXPECTED")
    require(groups_node is not None and combat_node is not None,
            "importer source manifests are not statically discoverable")
    groups = ast.literal_eval(groups_node)
    combat_files = ast.literal_eval(combat_node)
    city_files = [name for names in groups.values() for name in names]

    require(len(city_files) == 35 and len(set(city_files)) == 35,
            "city importer must declare 35 unique OBJ source meshes")
    require(len(combat_files) == 14 and len(set(combat_files)) == 14,
            "combat importer must declare 14 unique OBJ source meshes")
    require(len(groups.get("/Game/Worlds/ModularCity/Buildings", [])) == 8,
            "expected eight corrected building meshes in city importer")

    city_root = ROOT / "AssetsSource/ProceduralCity"
    combat_root = ROOT / "AssetsSource/CombatProps"
    missing_city = [name for name in city_files if not (city_root / name).is_file()]
    missing_combat = [name for name in combat_files if not (combat_root / name).is_file()]
    require(not missing_city, "missing city OBJ sources: " + ", ".join(missing_city))
    require(not missing_combat, "missing combat OBJ sources: " + ", ".join(missing_combat))

    require('replace_existing", False' in city_text or '"replace_existing", False' in city_text,
            "city importer must not overwrite existing imported assets")
    require("task.replace_existing=False" in combat_text,
            "combat importer must not overwrite existing imported assets")
    require("task.destination_name=os.path.splitext(filename)[0]" in combat_text,
            "combat importer must set deterministic asset names")
    require("len(expected_assets) != 35" in city_text,
            "city importer count guard missing")
    require("import_asset_tasks(tasks)" in city_text and "import_asset_tasks(tasks)" in combat_text,
            "one or more Unreal import task submissions are missing")
    require("does_asset_exist(asset_path)" in city_text,
            "city importer does not verify imported asset existence")
    require("does_asset_exist(DESTINATION" in combat_text,
            "combat importer does not verify imported asset existence")

    require("does_asset_exist(LEVEL_PATH + \".L_OperationZero_Training\")" in generator_text,
            "greybox generator must refuse to overwrite an existing level")
    require("new_level(LEVEL_PATH)" in generator_text and "save_current_level()" in generator_text,
            "greybox level creation/save gate missing")
    require('"Name": "PythonScriptPlugin",\n      "Enabled": true' in project_text,
            "PythonScriptPlugin is not enabled in project descriptor")
    require('"Name": "EditorScriptingUtilities",\n      "Enabled": true' in project_text,
            "EditorScriptingUtilities is not enabled in project descriptor")

    print("PASS: Unreal OBJ import and Operation Zero creation source preflight")
    print("Source files present: 35/35 city meshes + 14/14 combat meshes")
    print("Import manifests: 8 corrected buildings + 14 combat prototypes")
    print("Safety: deterministic names, no overwrite of imported meshes, existing-map overwrite guard")
    print("LIMIT: Unreal Editor import execution, .uasset/.umap creation, plugin runtime, mesh scale/material/collision QA and Android build were not tested.")

if __name__ == "__main__":
    main()
