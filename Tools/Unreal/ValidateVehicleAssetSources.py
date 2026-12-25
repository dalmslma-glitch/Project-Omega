#!/usr/bin/env python3
"""Validate mapped root GLBs and organized vehicle source folders; not an Unreal import test."""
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
    doc=json.loads(data[20:20+chunk_length].decode("utf-8").rstrip(" \\t\\r\\n\\x00"))
    return sorted({n.get("name","") for n in doc.get("nodes",[]) if isinstance(n,dict) and n.get("name")})

def validate_model(path, label, errors):
    try:
        if path.suffix.lower()==".glb":
            nodes=read_glb_nodes(path)
            print(f"GLB OK: {label}; named nodes: {len(nodes)}")
            if nodes: print("  nodes: "+", ".join(nodes[:30]))
        elif path.suffix.lower()==".gltf":
            doc=json.loads(path.read_text(encoding="utf-8"))
            if not isinstance(doc.get("asset"),dict) or doc["asset"].get("version")!="2.0":
                raise ValueError("expected glTF 2.0 metadata")
            print(f"glTF JSON OK: {label}")
    except (OSError,ValueError,UnicodeDecodeError,json.JSONDecodeError) as exc:
        errors.append(f"{label}: invalid model: {exc}")

def main():
    manifest=json.loads(MANIFEST.read_text(encoding="utf-8"))
    if manifest.get("schema_version")!=1: raise SystemExit("FAIL: unsupported manifest schema")
    vehicles=manifest.get("vehicles",[])
    if not vehicles: raise SystemExit("FAIL: empty vehicle manifest")
    errors=[]; mapped=0; missing=[]; folder_count=0
    for vehicle in vehicles:
        vid=vehicle["id"]
        source_file=vehicle.get("source_file")
        if source_file:
            root_path=ROOT/source_file
            if root_path.is_file():
                mapped+=1
                validate_model(root_path,source_file,errors)
            else:
                missing.append(source_file)
        folder=SOURCE_ROOT/vid
        if folder.is_dir():
            folder_count+=1
            models=[p for p in folder.iterdir() if p.suffix.lower() in (".glb",".gltf")]
            for path in models: validate_model(path,f"{vid}/{path.name}",errors)
            fbxs=list(folder.glob("*.fbx"))+list(folder.glob("*.FBX"))
            if fbxs and not models:
                absent=sorted(set(vehicle.get("required_parts",[]))-{p.stem for p in fbxs})
                if absent: errors.append(f"{vid}: missing required FBX parts: {', '.join(absent)}")
            if not models and not fbxs: print("PENDING: "+vid+" has no supported model file")
    if errors:
        for error in errors: print("FAIL:",error)
        raise SystemExit(1)
    print(f"PASS: manifest valid ({len(vehicles)} planned vehicle entries)")
    print(f"Mapped root GLBs/glTF files present: {mapped}")
    print(f"Organized source folders present: {folder_count}")
    if missing: print("PENDING mapped source files: "+", ".join(missing))
    print("NOTE: file validation only; Unreal import, hierarchy, pivots, materials, physics, gameplay and Android QA remain required.")

if __name__=="__main__": main()
