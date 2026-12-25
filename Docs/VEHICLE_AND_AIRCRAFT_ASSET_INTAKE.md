# PROJECT OMEGA — Vehicle and Aircraft Asset Intake

**Target:** Unreal Engine 5.6, Android ARM64, offline single-player, realistic third-person 3D presentation.

## Planned vehicle families

The authoritative starter list is `Config/VehicleAssetManifest.json`. It defines stable IDs, expected FBX part names and components intended to move independently.

- Utility 4x4 and tactical jeep.
- Cargo / troop transport truck.
- Armored personnel carrier (APC).
- Infantry fighting vehicle (IFV).
- Main battle tank.
- Armored recovery vehicle.
- Transport and scout helicopters.
- Fixed-wing transport aircraft.

Additional mission vehicles can be added to the manifest as their asset kits are approved.

## Required source layout

Place only original or properly licensed FBX files under:

```
AssetsSource/Vehicles/<vehicle_id>/
```

Use the exact part names in the manifest, for example:

```
AssetsSource/Vehicles/omega_main_battle_tank/
  Hull.fbx
  Turret.fbx
  Barrel.fbx
  Track_Left.fbx
  Track_Right.fbx
```

For a helicopter, keep the fuselage, main rotor, tail rotor and landing gear as separate meshes. A single merged mesh cannot provide independently animated parts.

## Import path

Run `Tools/Unreal/ImportVehicleAssets.py` inside Unreal Editor 5.6 with the Python Editor Script Plugin enabled. The importer reads the manifest, checks that every required FBX part exists for each supplied kit, skips incomplete kits, and imports the available parts as Static Meshes under `/Game/Vehicles/<vehicle_id>/`. Optional FBX parts in a kit folder are imported too.

The current helper is an ingestion utility only. After import, a vehicle Blueprint must assign the meshes to the existing ground/air vehicle Pawn component slots and configure model-specific pivots, collision, seats, cameras and controls. Tank tracks require a proper left/right tread presentation and tracked movement implementation; rotating a whole track mesh is not final tread animation. Helicopters require flight tuning and rotor/landing-gear pivots. Fixed-wing aircraft require their own flight model and touch-control QA.

## CI source-layout check

`Tools/Unreal/ValidateVehicleAssetSources.py` checks the manifest and any source folders that have been supplied. Missing folders are reported as pending licensed assets, not falsely treated as completed vehicles. If a folder is present but required part files are missing, CI fails.

## Quality and release gates

For each vehicle, before calling it complete:
1. Verify asset license and record attribution.
2. Inspect scale, forward/up axes, pivots, normals, materials and collision in Unreal.
3. Create appropriate LODs and Android texture/material budgets.
4. Assign independent wheel/track/turret/barrel/rotor/door/ramp components.
5. Configure the correct movement model, enter/exit, driver/passenger seats and squad boarding.
6. Test camera, touch HUD, audio, damage, save/load and mission interactions in PIE.
7. Package Android ARM64, install on a physical device, and measure frame time, memory and thermals.

**Current verified state:** the repository already has generic ground/air vehicle Pawn code, passenger hooks, moving-component hooks, an FBX importer and earlier vehicle design documents. At this intake pass, no vehicle source meshes exist under `AssetsSource/Vehicles/`; therefore no truck, APC, tank, helicopter or aircraft mesh has been imported or visually verified. This change adds a structured asset manifest and CI source-layout validation, not finished 3D vehicle assets or a playable vehicle build.
