# PROJECT OMEGA — Procedural City Source Meshes

This folder contains four generated, editable Wavefront OBJ source meshes and matching MTL material definitions. These are actual polygon mesh source assets, not screenshots or planning diagrams.

## Included meshes
- `Residential_ThreeStorey.obj` — three-storey residential block with facade details, window/glazing elements, balconies and stair/floor geometry.
- `MarketShopfront.obj` — two-level shopfront mass with large glazed frontage, sign/canopy and service entrance.
- `IndustrialWarehouse.obj` — large industrial shed with loading bay, clerestory glazing and structural members.
- `MilitaryCheckpoint.obj` — fortified gatehouse, barrier elements and sandbag positions.

## Coordinate and material convention
- OBJ coordinates are centimetres, Z up; origin at ground-level centre.
- MTL files define neutral placeholder material slots. They are not final PBR textures or calibrated material instances.
- Geometry is procedural and fictional. It is not based on real buildings, licensed GIS or satellite imagery.

## Import
Run `Tools/Unreal/ImportOmegaProceduralCityMeshes.py` inside Unreal Editor 5.6 after enabling Python Editor Script Plugin and the available Interchange OBJ importer. The script imports the four OBJ files to `/Game/Worlds/ModularCity/Buildings` and checks whether the resulting Static Mesh assets exist.

If OBJ import is unavailable in the selected editor installation, enable the Interchange OBJ importer/plugin or import the OBJ files through the editor's supported mesh import workflow. Inspect material assignments, normals, collision, pivots and scale after import.

## Validation boundary
`Tools/World/ValidateOmegaProceduralCityMeshes.py` checks the OBJ/MTL source syntax and face indices without Unreal. It does not prove successful Unreal import, collision generation, lighting quality, walkable interiors, runtime performance, or Android packaging. The current meshes are a first modular architecture batch and need visual review and production art refinement.
