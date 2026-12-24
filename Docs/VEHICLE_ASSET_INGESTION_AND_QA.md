# Project Omega — Vehicle Asset Ingestion & Quality Gate

**Status:** Import tooling and catalog asset slots added. No third-party vehicle meshes are bundled, and no drivable vehicle is claimed complete.

## 1. Supported source layout

Place only licensed FBX source assets in the project workspace:

```
ProjectOmega/
  AssetsSource/
    Vehicles/
      omega_brdm_recon/
        Body.fbx
        Turret.fbx
        Wheel_FL.fbx
        Wheel_FR.fbx
        Wheel_RL.fbx
        Wheel_RR.fbx
      omega_main_tank/
        Hull.fbx
        Turret.fbx
        Track_Left.fbx
        Track_Right.fbx
      omega_transport_helicopter/
        Fuselage.fbx
        Rotor_Main.fbx
        Rotor_Tail.fbx
```

Run `Tools/Unreal/ImportVehicleAssets.py` from the Unreal Editor Python console with the Python Editor Script Plugin enabled. Each FBX is imported as a Static Mesh into `/Game/Vehicles/<VehicleId>/`.

The script does not download assets, bypass licenses, create a skeletal rig, configure Chaos physics, generate final materials, create a vehicle Pawn, or package an APK. Animated components must later be attached to a correctly rigged vehicle Pawn or imported through a dedicated skeletal animation workflow.

## 2. Catalog assignment

`FOmegaVehicleDefinition` now provides soft-reference slots for:
- Main static vehicle mesh.
- Optional skeletal rig mesh for animated components.
- Optional Animation Blueprint class.
- Optional separate static component meshes such as wheels, tracks and rotor blades.
- The eventual playable vehicle Pawn class.

These are asset references only. Empty references remain valid during early development; a catalog entry is not evidence of a playable vehicle.

## 3. Visual acceptance standard

Every production vehicle should have:
- Original or properly licensed high-quality geometry; no placeholder cubes as final art.
- Clean pivots, consistent scale, sensible collision and readable silhouette.
- PBR materials with Android-appropriate texture variants and material counts.
- LOD chain and tested screen-size transitions.
- Separate moving parts where gameplay presentation requires them.
- Project Omega markings that do not imitate another game's branding.
- Interior/seat presentation for vehicles shown with a human crew.
- Damage presentation that is authored for the fictional game.

Target source textures may be authored at 2K–4K where justified, but Android runtime variants must be profiled and reduced to fit device memory and bandwidth. Do not force every mobile asset to load 4K textures.

## 4. First playable vehicle order

1. Utility 4x4: establish enter/exit, camera, touch steering and passenger attachment.
2. Armored reconnaissance car: reuse the proven wheeled interaction contract and add squad seats.
3. Tracked armored vehicle: dedicated tracked movement and turret presentation.
4. Transport helicopter: separate flight controls, rotor presentation and passenger flow.
5. Recon drone: remote camera, finite battery, return and recovery.
6. Expand to support, amphibious and mission-specific vehicles after the vertical slice passes QA.

## 5. Required QA before a vehicle is called complete

- FBX import log has no failed assets; scale and pivots are checked in Unreal.
- Meshes, materials, collisions, LODs and moving parts are visually inspected.
- Correct movement model is configured for wheeled, tracked, rotorcraft or fixed-wing class.
- Driver/passenger seat ownership, enter/exit and squad boarding work.
- Touch controls, camera transitions, audio, durability and save/load are tested in PIE.
- Android ARM64 package installs and runs on a physical phone.
- Frame time, memory, thermal behavior and control usability are recorded.

**Current truth:** This pass adds an Unreal Editor static-mesh import helper and richer catalog asset references. It does not include imported vehicle binaries, playable vehicle Pawns, finished physics, or a tested Android build.
