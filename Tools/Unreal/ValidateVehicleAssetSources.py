#!/usr/bin/env python3
"""Validate vehicle source layout and basic GLB container structure; not an Unreal import test."""
import json, struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
MANIFEST=ROOT/"Config"/"VehicleAssetManifest.json"
SOURCE_ROOT=ROOT/"AssetsSource"/"Vehicles"
GLB_MAGIC=0x46546C67
GLB_JSON_CHUNK=0x4E4F534A

def read_glb_nodes(path):
    data=path.read_bytes()
    if len(data)<20: raise ValueError("file is too small")
    magic,version,total=struct.unpack_from("<III",data,0)
    if magic!=GLB_MAGIC or version!=2 or total!=len(data): raise ValueError("invalid GLB header/version/length")
    chunk_length,chunk_type=struct.unpack_from("<II",data,12)
    if chunk_type!=GLB_JSON_CHUNK or 20+chunk_length>len(data): raise ValueError("invalid JSON chunk")
    doc=json.loads(data[20:20+chunk_length].decode("utf-8").rstrip(" \t\r\n\x00"))
    return sorted({n.get("name","") for n in doc.get("nodes",[]) if isinstance(n,dict) and n.get("name")})

def main():
    manifest=json.loads(MANIFEST.read_text(encoding="utf-8"))
    if manifest.get("schema_version")!=1: raise SystemExit("FAIL: unsupported manifest schema")
    vehicles=manifest.get("vehicles",[])
    if not vehicles: raise SystemExit("FAIL: empty vehicle manifest")
    available=0; missing_folders=[]; errors=[]
    for vehicle in vehicles:
        vid=vehicle["id"]; folder=SOURCE_ROOT/vid
        if not folder.is_dir(): missing_folders.append(vid); continue
        available+=1
        glbs=list(folder.glob("*.glb"))+list(folder.glob("*.GLB"))
        gltfs=list(folder.glob("*.gltf"))+list(folder.glob("*.GLTF"))
        fbxs=list(folder.glob("*.fbx"))+list(folder.glob("*.FBX"))
        for path in glbs:
            try:
                nodes=read_glb_nodes(path)
                print(f"GLB OK: {vid}/{path.name}; named nodes: {len(nodes)}")
                if nodes: print("  nodes: "+", ".join(nodes[:30]))
            except (OSError,ValueError,UnicodeDecodeError,json.JSONDecodeError) as exc: errors.append(f"{vid}/{path.name}: invalid GLB: {exc}")
        for path in gltfs:
            try:
                doc=json.loads(path.read_text(encoding="utf-8"))
                if not isinstance(doc.get("asset"),dict) or doc["asset"].get("version")!="2.0": raise ValueError("expected glTF 2.0 metadata")
                print(f"glTF JSON OK: {vid}/{path.name}")
            except (OSError,ValueError,json.JSONDecodeError) as exc: errors.append(f"{vid}/{path.name}: invalid glTF: {exc}")
        if fbxs and not (glbs or gltfs):
            missing=sorted(set(vehicle.get("required_parts",[]))-{p.stem for p in fbxs})
            if missing: errors.append(f"{vid}: missing required FBX parts: {', '.join(missing)}")
        if not (glbs or gltfs or fbxs): print("PENDING: "+vid+" has no supported model file")
    if errors:
        for error in errors: print("FAIL:",error)
        raise SystemExit(1)
    print(f"PASS: vehicle manifest valid ({len(vehicles)} planned vehicles)")
    print(f"Source folders present: {available}/{len(vehicles)}")
    if missing_folders: print("PENDING licensed source assets: "+", ".join(missing_folders))
    print("NOTE: file validation only; Unreal import, hierarchy, pivots, materials, physics, gameplay and Android QA remain required.")

if __name__=="__main__": main()
