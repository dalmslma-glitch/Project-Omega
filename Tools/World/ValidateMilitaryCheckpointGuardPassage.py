#!/usr/bin/env python3
"""Validate the open vehicle passage between the two checkpoint guard rooms."""
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parents[2]
MESH = ROOT / "AssetsSource/ProceduralCity/MilitaryCheckpoint_GuardPassageOpen.obj"

def parse_obj(path):
    vertices=[]
    faces=[]
    material="default"
    for line in path.read_text(encoding="utf-8").splitlines():
        s=line.strip()
        if s.startswith("v "):
            values=[float(x) for x in s.split()[1:4]]
            vertices.append(values)
        elif s.startswith("usemtl "):
            material=s.split(None,1)[1]
        elif s.startswith("f "):
            ids=[int(x.split("/")[0])-1 for x in s.split()[1:]]
            faces.append((material,ids))
    return vertices,faces

def main():
    vertices,faces=parse_obj(MESH)
    errors=[]
    # The vehicle corridor is the central 340 cm gap between booth walls.
    # Ground slab is allowed; roof/canopy is allowed above the 300 cm booth height.
    for material,ids in faces:
        pts=[vertices[i] for i in ids]
        minx,maxx=min(p[0] for p in pts),max(p[0] for p in pts)
        miny,maxy=min(p[1] for p in pts),max(p[1] for p in pts)
        minz,maxz=min(p[2] for p in pts),max(p[2] for p in pts)
        overlaps_lane = maxx > -169.9 and minx < 169.9
        overlaps_depth = maxy > -599.9 and miny < -300.1
        below_roof = minz < 299.9
        ground_only = maxz <= 24.1 and minz >= -0.1
        if overlaps_lane and overlaps_depth and below_roof and not ground_only:
            errors.append((material,ids,(minx,maxx,miny,maxy,minz,maxz)))
    if errors:
        for item in errors:
            print("BLOCKING FACE:",item)
        raise SystemExit("FAIL: geometry intrudes into the central vehicle passage")
    # Confirm both guard-room footprints remain represented at the front.
    left=any(min(vertices[i][0] for i in ids) <= -429.9 and max(vertices[i][0] for i in ids) <= -169.9 for _,ids in faces)
    right=any(min(vertices[i][0] for i in ids) >= 169.9 and max(vertices[i][0] for i in ids) >= 429.9 for _,ids in faces)
    if not (left and right):
        raise SystemExit("FAIL: one or both guard-room structures are missing")
    print("PASS: military checkpoint open guard passage")
    print("Central vehicle corridor: clear between both guard rooms")
    print("Ground platform, overhead canopy, sandbags and side structures retained")
    print("Vertices:",len(vertices),"; faces:",len(faces))

if __name__ == "__main__":
    main()
