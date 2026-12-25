# PROJECT OMEGA — Vetted Vehicle Model Sources

**Purpose:** shortlist of freely licensed 3D source models for the Unreal Engine 5.6 / Android vehicle pipeline.
**Status:** research and intake candidates only. None of the models below is currently committed to `AssetsSource/Vehicles/`, imported into Unreal, rigged to a gameplay Pawn, or device-tested.

## Priority source pack: ground vehicles

Source: https://vinish.dev/free-3d-models/military-vehicles

License: Creative Commons Attribution 4.0 (CC BY 4.0). Commercial use and modification are permitted with attribution. Keep the supplied credit line and mention modifications.

| Intended role | Candidate | Published geometry / moving nodes | Intake notes |
|---|---|---|---|
| Main battle tank | Main Battle Tank | 23,852 triangles; separate `Turret` and `Gun` nodes | Tracks are part of the hull mesh; use scrolling tread material or build a separate tread animation. |
| APC | 8x8 Armoured Carrier | 19,894 triangles; separate turret, gun and 8 wheel nodes | Rear ramp is described, but the page does not list it as a separate node. Verify before promising an animated ramp. |
| Tactical patrol vehicle | 4x4 Patrol Vehicle | 16,283 triangles; separate turret, gun and 4 wheel nodes | Good candidate for the jeep / patrol-car role. |
| Cargo truck | 6x6 Cargo Truck | 24,159 triangles; 6 separate wheel nodes | Cargo body is not listed as a separate node; verify before adding animated cargo-bed features. |

The models are original generic designs, not copies of real manufacturers' vehicles. The source page states real-scale dimensions, embedded materials/textures, and separate named parts. Download GLB from the source page; export FBX from Blender if using the current FBX-only import helper.

Suggested attribution:
- "Main Battle Tank" by vinish.dev (https://vinish.dev/free-3d-models/), CC BY 4.0
- "8x8 Armoured Carrier" by vinish.dev (https://vinish.dev/free-3d-models/), CC BY 4.0
- "4x4 Patrol Vehicle" by vinish.dev (https://vinish.dev/free-3d-models/), CC BY 4.0
- "6x6 Cargo Truck" by vinish.dev (https://vinish.dev/free-3d-models/), CC BY 4.0

## Priority source pack: helicopters

Source: https://vinish.dev/free-3d-models/helicopters

License: CC BY 4.0; include the individual model credit line in the game's credits.

Recommended candidates:
- Attack Helicopter: 16,697 triangles; separate `Main_Rotor` and `Tail_Rotor` nodes.
- Utility Helicopter: 16,922 triangles; separate `Main_Rotor` and `Tail_Rotor` nodes; sliding doors are described, but verify their actual node names before animation.
- Tandem Rotor Helicopter: 18,688 triangles; separate `Front_Rotor` and `Rear_Rotor` nodes.

The source describes rotor pivots as ready to spin. Confirm imported node hierarchy and pivots in Unreal before connecting them to `RotorComponents`.

## Priority source pack: aircraft

Source: https://vinish.dev/free-3d-models/aircraft

License: CC BY 4.0; retain attribution.

The source pack includes a light plane, jet airliner, fighter jet, helicopter, biplane, drone and balloon. Propellers, rotors, fans, control surfaces, canopies and wheels are separate nodes. Use the exact node names from the downloaded GLB when creating Unreal component bindings.

For a more complete aircraft set with animation clips, LOD1/LOD2 and collision scenes, evaluate:
https://vinish.dev/free-3d-models/premium-aircraft
The page states CC BY 4.0 and lists 71,014–159,136 triangles per model. Validate Android performance before selecting high-detail variants.

## Additional armored vehicle candidates

Source: https://vinish.dev/free-3d-models/armored-vehicles

License: CC BY 4.0. Useful candidates include a tracked IFV, 6x6 APC, tracked carrier, recovery vehicle, engineer vehicle and bridge layer. Important limitation: the source page says each model is a single merged mesh. Separate turrets, wheels and ramps must be split and pivoted in a DCC tool before gameplay animation.

## Intake gates before production use

1. Download the original archive and preserve its included credit file.
2. Record source URL, creator, exact license, original filename and SHA-256 in the asset ledger.
3. Inspect GLB node hierarchy, mesh count, materials, textures, scale and forward/up axes.
4. Export to FBX only if the current Unreal import path requires it; preserve node separation and pivots.
5. Create low/medium/high LODs and mobile texture variants; do not ship desktop-sized textures blindly.
6. Import into Unreal 5.6 and bind moving parts to the existing ground/air Pawn component slots.
7. Test wheel steering, turret yaw, gun elevation, tread presentation, doors/ramps, rotors and landing gear.
8. Profile on the target Android device before marking an asset production-ready.

## Current limitations

- The current `Tools/Unreal/ImportVehicleAssets.py` helper imports FBX files only.
- It checks manifest-required part filenames, but cannot prove that a model's pivots, geometry, collision or materials are correct.
- The source packs above are candidates, not downloaded or integrated assets.
- No Unreal Editor import, Blueprint assembly, Unreal compile, Android APK build or device test is claimed by this document.
