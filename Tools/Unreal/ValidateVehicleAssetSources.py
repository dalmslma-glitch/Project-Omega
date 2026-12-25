#!/usr/bin/env python3
"""Validate GLB v2 containers and manifest node-name mappings; not an Unreal import test."""
import json, struct
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
MANIFEST=ROOT/"Config"/"VehicleAssetManifest.json"
SOURCE_ROOT=ROOT/"AssetsSource"/"Vehicles"
GLB_MAGIC=0x46546C67
GLB_JSON_CHUNK=0x4E4F534A

def read_model_nodes(path):
    if path.suffix.lower()==".glb":
        data=path.read_bytes()
        if len(data)<20: raise ValueError("file is too small")
        magic,version,total=struct.unpack_from("<III",data,0)
        if magic!=GLB_MAGIC or version!=2 or total!=len(data): raise ValueError("invalid GLB header/version/length")
        chunk_length,chunk_type=struct.unpack_from("<II",data,12)
        if chunk_type!=GLB_JSON_CHUNK or 20+chunk_length>len(data): raise ValueError("invalid JSON chunk")
        doc=json.loads(data[20:20+chunk_length].decode("utf-8").rstrip(" \\t\\r\\n\\x00"))
    elif path.suffix.lower()==".gltf":
        doc=json.loads(path.read_text(encoding="utf-8"))
        if doc.get("asset",{}).get("version")!="2.0": raise ValueError("expected glTF 2.0")
    else:
        return None
    return {n.get("name","") for n in doc.get("nodes",[]) if isinstance(n,dict) and n.get("name")}

def main():
    manifest=json.loads(MANIFEST.read_text(encoding="utf-8"))
    if manifest.get("schema_version")!=1 or not manifest.get("vehicles"): raise SystemExit("FAIL: invalid manifest")
    errors=[]; mapped=0; pending=[]
    for vehicle in manifest["vehicles"]:
        vid=vehicle["id"]; source=vehicle.get("source_file")
        paths=[]
        if source and (ROOT/source).is_file(): paths.append(ROOT/source)
        folder=SOURCE_ROOT/vid
        if folder.is_dir(): paths.extend(p for p in folder.iterdir() if p.suffix.lower() in (".glb",".gltf"))
        if not paths:
            if source: pending.append(source)
            continue
        for path in paths:
            try:
                nodes=read_model_nodes(path)
                if nodes is None: continue
                mapped+=1
                required=set(vehicle.get("required_parts",[]))
                moving=set(vehicle.get("moving_parts",[]))
                missing=sorted(required-nodes)
                unknown=sorted(moving-nodes)
                print("GLB OK:",path.name,"named nodes:",len(nodes))
                print("  nodes:",", ".join(sorted(nodes)[:40]))
                if missing: errors.append("%s: required manifest nodes absent: %s"%(path.name,", ".join(missing)))
                if unknown: errors.append("%s: moving manifest nodes absent: %s"%(path.name,", ".join(unknown)))
                if not missing and not unknown:
                    print("  PASS: required and moving node names match manifest")
            except (OSError,ValueError,UnicodeDecodeError,json.JSONDecodeError) as exc:
                errors.append("%s: invalid model: %s"%(path.name,exc))
    if errors:
        for error in errors: print("FAIL:",error)
        raise SystemExit(1)
    print("PASS: manifest node mapping validated for",mapped,"model files")
    if pending: print("PENDING source files:",", ".join(pending))
    print("NOTE: node-name presence does not validate pivots, axes, animation, collision, or runtime assembly.")
if __name__=="__main__": main()
