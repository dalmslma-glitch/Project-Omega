# PROJECT OMEGA — Vehicle and Aircraft Asset Intake

**Target:** Unreal Engine 5.6, Android ARM64, offline single-player, realistic third-person 3D presentation.

## Planned vehicle families
The authoritative starter list is `Config/VehicleAssetManifest.json`: utility 4x4, cargo truck, APC, IFV, main battle tank, armored recovery vehicle, transport/scout helicopters and fixed-wing transport aircraft.

## Accepted formats and source layout
Place original or properly licensed files under `AssetsSource/Vehicles/<vehicle_id>/`. Accepted formats: **GLB, glTF 2.0 and FBX**.

For a GLB vehicle, place its complete `.glb` file in the matching vehicle folder. The validator checks the GLB container and reports named glTF nodes. A valid GLB does not prove that turret, wheels, rotors or doors are separate, correctly pivoted or independently animatable. Preserve the source hierarchy; do not merge meshes before import.

For FBX kits, use separately named parts matching the manifest, e.g. Hull.fbx, Turret.fbx, Barrel.fbx and Track_Left.fbx.

## Unreal Engine 5.6 import
Run `Tools/Unreal/ImportVehicleAssets.py` inside Unreal Editor 5.6 with the Python Editor Script Plugin and Interchange plugins enabled. GLB/glTF uses `InterchangeManager.import_asset`; FBX kits use the FBX import task. Destination: `/Game/Vehicles/<vehicle_id>/`.

This is an editor-side ingestion tool, not runtime importing. Actual import behavior must be verified in Unreal for every model. A single merged mesh cannot provide independently animated parts without splitting it in a 3D authoring tool.

## CI scope
`Tools/Unreal/ValidateVehicleAssetSources.py` checks GLB v2 container structure and JSON nodes, glTF 2.0 metadata, and FBX kit filenames. It does not run Unreal, inspect geometry/pivots/materials, build vehicle Blueprints or prove gameplay.

## Completion gates
Verify license/attribution; inspect hierarchy, pivots, scale, axes, materials and collision in Unreal; create mobile LODs/textures; connect moving components to vehicle Pawns; implement seats, entry/exit, controls, damage and audio; package Android ARM64 and test on a physical phone.

**Verified status:** this change adds a GLB/glTF intake route and file-level validation. No downloaded vehicle binaries have yet been added to the repository, imported into Unreal, assembled into playable vehicles, or tested in an Android APK.
