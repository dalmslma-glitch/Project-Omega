# Procedural facade surface survey

Run:

```bash
python3 Tools/World/AnalyzeProceduralFacadeSurfaces.py
```

The tool reads the four building OBJ sources used by the current urban greybox and reports large near-vertical planar surface groups, their approximate plane offsets, bounds, areas, face counts and material names. It is a geometry inventory only.

**Important:** the output does not detect doors/windows, infer hidden openings, identify the intended street-facing side, or place facade modules. Existing OBJ materials and face layout are not sufficient proof of a traversable opening. Review the source geometry in a mesh viewer or Unreal Editor before authoring any door/window/balcony placements. The tool deliberately records every candidate's opening status as unknown and disables automatic module placement.

An optional report file can be written with `--output <path>`; custom OBJ names can be supplied with `--meshes file1.obj file2.obj`.
