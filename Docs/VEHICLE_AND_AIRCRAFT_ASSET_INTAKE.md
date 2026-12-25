# PROJECT OMEGA — Vehicle and Aircraft Asset Intake

**Target:** Unreal Engine 5.6, Android ARM64, offline single-player, realistic third-person 3D presentation.

## Uploaded root-level GLB intake
The first phone upload batch is stored in the repository root. `Config/VehicleAssetManifest.json` maps each exact `.glb` filename to a vehicle ID. The importer reads those mapped files directly from the repository root and imports them under `/Game/Vehicles/<vehicle_id>/`.

Mapped uploaded files:
- `quadcopter-drone.glb` — quadcopter drone.
- `jet-fighter.glb` — fixed-wing fighter.
- `executive-helicopter.glb` — executive helicopter.
- `utility-helicopter.glb` — utility helicopter.
- `tandem-rotor-helicopter.glb` — tandem-rotor helicopter.
- `attack-helicopter.glb` — attack helicopter.
- `cargo-truck-6x6.glb` — 6x6 cargo truck.
- `mrap-4x4.glb` — 4x4 MRAP.
- `apc-8x8.glb` — 8x8 armored personnel carrier.
- `battle-tank.glb` — main battle tank.

The two uploaded character files (`tank-crewman.glb` and `military-pilot.glb`) are character assets, not vehicle assets; they require the character intake pipeline.

## Organized source layout
For future assets, use `AssetsSource/Vehicles/<vehicle_id>/`. Accepted formats: **GLB, glTF 2.0 and FBX**. Preserve original node hierarchy. A valid GLB does not prove that wheels, turret, tracks, rotors or doors are separate or correctly pivoted.

## Unreal Engine 5.6 import
Run `Tools/Unreal/ImportVehicleAssets.py` inside Unreal Editor 5.6 with the Python Editor Script Plugin and Interchange plugins enabled. GLB/glTF uses Interchange; FBX kits use the FBX import task. This is editor-side ingestion only; it does not create playable vehicle Blueprints or gameplay.

## CI scope
`Tools/Unreal/ValidateVehicleAssetSources.py` checks mapped root-level GLB containers, named glTF nodes, glTF 2.0 metadata, and organized FBX kits. It does not run Unreal or verify geometry, pivots, materials, physics, gameplay or Android performance.

## Completion gates
Verify licenses/attribution; inspect hierarchy, pivots, scale, axes, materials and collision in Unreal; create mobile LODs/textures; connect moving components to vehicle Pawns; implement seats, entry/exit, controls, damage and audio; package Android ARM64 and test on a physical phone.

**Verified status:** the ten vehicle/aircraft GLB files and two character GLB files are present at repository root. The manifest/importer/validator update only prepares the ten vehicle files for Unreal intake. No Unreal import, playable vehicle assembly, Android package or device test has been completed.
