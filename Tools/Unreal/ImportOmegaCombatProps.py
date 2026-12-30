"""Import fictional Omega combat prop OBJ blockouts in Unreal Editor 5.6."""
import os
import unreal
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", "AssetsSource", "CombatProps"))
DESTINATION = "/Game/Combat/Props"
EXPECTED = [
    "Omega_Assault_Rifle_GameProp.obj",
    "Omega_Sidearm_GameProp.obj",
    "Omega_Marksman_Rifle_GameProp.obj",
    "Omega_Rocket_Launcher_GameProp.obj",
    "Omega_Fictional_Missile_GameProp.obj",
    "Omega_Armored_Patrol_Vehicle_Blockout.obj",
    "Omega_Armored_Transport_Vehicle_Blockout.obj",
    "Syrian_Shahin_UAV_Visual_Blockout.obj",
    "Base_Watchtower_Blockout.obj",
    "Guard_Booth_Blockout.obj",
    "Perimeter_Wall_Module.obj",
    "Base_Entry_Gate_Blockout.obj",
    "Sandbag_Barricade_Module.obj",
    "Aircraft_Hangar_Blockout.obj",
]
def run():
    tasks=[]
    for filename in EXPECTED:
        source=os.path.join(ROOT,filename)
        if not os.path.isfile(source): raise RuntimeError("Missing source mesh: "+source)
        task=unreal.AssetImportTask(); task.filename=source; task.destination_path=DESTINATION
        task.destination_name=os.path.splitext(filename)[0]
        task.automated=True; task.replace_existing=False; task.save=True; tasks.append(task)
    unreal.AssetToolsHelpers.get_asset_tools().import_asset_tasks(tasks)
    missing=[name for name in EXPECTED if not unreal.EditorAssetLibrary.does_asset_exist(DESTINATION+"/"+os.path.splitext(name)[0])]
    if missing: raise RuntimeError("Import incomplete: "+", ".join(missing))
    unreal.log("Imported %d Omega combat prop source meshes"%len(EXPECTED))
run()
