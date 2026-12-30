"""Static validation for fictional Omega combat prop OBJ/MTL source files."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]/"AssetsSource"/"CombatProps"
EXPECTED=[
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
def validate():
    errors=[]
    for filename in EXPECTED:
        path=ROOT/filename
        if not path.is_file(): errors.append("missing "+filename); continue
        lines=path.read_text(encoding="utf-8").splitlines(); verts=sum(x.startswith("v ") for x in lines); faces=[x for x in lines if x.startswith("f ")]; mp=path.with_suffix(".mtl")
        material_refs=[x.split(maxsplit=1)[1].strip() for x in lines if x.startswith("mtllib ")]
        if material_refs != [mp.name]: errors.append(filename+": missing or incorrect mtllib reference")
        if not mp.is_file(): errors.append(filename+": missing material library")
        defs={x[7:].strip() for x in mp.read_text(encoding="utf-8").splitlines() if x.startswith("newmtl ")} if mp.exists() else set()
        used={x[7:].strip() for x in lines if x.startswith("usemtl ")}
        for face in faces:
            for token in face[2:].split():
                idx=int(token.split("/")[0])
                if idx<1 or idx>verts: errors.append(filename+": invalid face index")
        if not verts or not faces: errors.append(filename+": empty geometry")
        if used-defs: errors.append(filename+": undefined material "+str(used-defs))
    if errors: raise SystemExit("\\n".join(errors))
    print("PASS: %d fictional combat prop OBJ meshes"%len(EXPECTED))
if __name__=="__main__": validate()
