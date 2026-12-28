#!/usr/bin/env python3
"""Convert sourced WGS84 GeoJSON to local Unreal centimetres (X east, Y north, Z up)."""
import argparse, hashlib, json, math
from pathlib import Path

R=6371008.8
DEPTH={"Point":0,"MultiPoint":1,"LineString":1,"MultiLineString":2,"Polygon":2,"MultiPolygon":3}

def valid(lon,lat):
    if any(isinstance(v,bool) or not isinstance(v,(int,float)) or not math.isfinite(v) for v in (lon,lat)) or not -180<=lon<=180 or not -90<=lat<=90:
        raise ValueError("Invalid WGS84 longitude/latitude")

def project(lon,lat,lon0,lat0):
    valid(lon,lat); valid(lon0,lat0)
    lam,phi,lam0,phi0=map(math.radians,(lon,lat,lon0,lat0))
    dl=(lam-lam0+math.pi)%(2*math.pi)-math.pi
    cc=max(-1,min(1,math.sin(phi0)*math.sin(phi)+math.cos(phi0)*math.cos(phi)*math.cos(dl)))
    c=math.acos(cc)
    if c<1e-12: return 0.0,0.0
    sc=math.sin(c)
    if abs(sc)<1e-12: raise ValueError("Point is near the antipode of the local origin")
    k=c/sc
    return R*k*math.cos(phi)*math.sin(dl), R*k*(math.cos(phi0)*math.sin(phi)-math.sin(phi0)*math.cos(phi)*math.cos(dl))

def position(p,lon0,lat0):
    if not isinstance(p,list) or len(p)<2: raise ValueError("Malformed GeoJSON position")
    e,n=project(p[0],p[1],lon0,lat0)
    z=p[2] if len(p)>2 else 0.0
    if isinstance(z,bool) or not isinstance(z,(int,float)) or not math.isfinite(z): raise ValueError("Elevation must be finite metres")
    return [round(e*100,3),round(n*100,3),round(z*100,3)]

def nested(v,d,lon0,lat0):
    if d==0:return position(v,lon0,lat0)
    if not isinstance(v,list) or not v:raise ValueError("Empty or malformed coordinate array")
    return [nested(x,d-1,lon0,lat0) for x in v]

def convert(doc,lon0,lat0):
    if not isinstance(doc,dict) or doc.get("type")!="FeatureCollection" or not isinstance(doc.get("features"),list) or not doc["features"]:raise ValueError("Expected non-empty GeoJSON FeatureCollection")
    seen=set(); out=[]
    for i,f in enumerate(doc["features"]):
        if not isinstance(f,dict) or f.get("type")!="Feature" or not isinstance(f.get("properties"),dict):raise ValueError(f"Malformed feature {i}")
        props=f["properties"]; fid=props.get("feature_id",f.get("id"))
        if not isinstance(fid,(str,int)) or isinstance(fid,bool) or str(fid) in seen:raise ValueError(f"Missing or duplicate feature_id at {i}")
        seen.add(str(fid)); geom=f.get("geometry")
        if not isinstance(geom,dict) or geom.get("type") not in DEPTH:raise ValueError(f"Unsupported geometry at {i}")
        out.append({"type":"Feature","id":str(fid),"properties":props,"geometry":{"type":geom["type"],"coordinates":nested(geom.get("coordinates"),DEPTH[geom["type"]],lon0,lat0)}})
    return {"type":"FeatureCollection","coordinate_system":"Unreal local centimetres; X=east,Y=north,Z=up","features":out}

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument("geojson",type=Path);p.add_argument("--origin-lon",type=float,required=True);p.add_argument("--origin-lat",type=float,required=True);p.add_argument("--output",type=Path,required=True);a=p.parse_args()
    valid(a.origin_lon,a.origin_lat); raw=a.geojson.read_bytes(); result=convert(json.loads(raw.decode("utf-8")),a.origin_lon,a.origin_lat)
    payload=(json.dumps(result,ensure_ascii=False,separators=(",",":"))+"\\n").encode("utf-8");a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_bytes(payload)
    print(json.dumps({"status":"STAGING_CONVERTED","origin":{"longitude":a.origin_lon,"latitude":a.origin_lat},"axis":"X=east,Y=north,Z=up","units":"centimetres","projection":"spherical azimuthal-equidistant","input_sha256":hashlib.sha256(raw).hexdigest(),"output_sha256":hashlib.sha256(payload).hexdigest(),"warning":"Staging conversion only; not Unreal asset import or survey validation."},indent=2))
if __name__=="__main__":main()
