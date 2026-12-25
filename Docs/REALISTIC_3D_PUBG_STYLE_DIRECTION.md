# PROJECT OMEGA — Realistic 3D Third-Person Shooter Direction

**Status:** User-confirmed production direction. This document supersedes the earlier 2D top-down art direction and 2D runtime migration plan as the target for future production work.
**Reference target:** A high-quality mobile tactical shooter experience comparable in broad presentation and control expectations to PUBG Mobile. This is an aspiration, not a claim of visual or feature parity.

## 1. Non-negotiable visual and camera direction

- Production game is fully 3D. Do not create 2D top-down sprites, flipbooks, or a direct top-down orthographic gameplay camera as the production target.
- Default gameplay camera: over-the-shoulder third person, with adjustable camera distance and shoulder offset.
- Optional first-person camera for aiming or player preference.
- Realistic human proportions, detailed clothing, equipment, skin, facial animation, physically based materials, believable lighting and animation.
- Realistic 3D weapons with appropriate attachment points, reload handling, recoil presentation, muzzle effects and animation integration.
- Large outdoor and indoor environments with terrain, roads, buildings, vegetation, cover, lighting, weather and atmospheric effects.
- 3D vehicles: cars, trucks, armored personnel carriers, tanks, helicopters and aircraft. Each vehicle requires its own movement, camera, entry/exit, passenger, damage and animation behavior appropriate to its type.
- Mobile-first rendering: scalable quality tiers, LODs, occlusion, texture streaming, efficient materials, baked lighting where appropriate, and thermal/memory profiling.

## 2. Existing implementation baseline

The repository already contains a 3D Unreal gameplay foundation:
- AProjectOmegaCharacter derives from ACharacter.
- It has third-person spring-arm/camera and a first-person camera, plus a camera toggle.
- It uses Unreal character movement and existing combat/health components.
- AProjectOmegaGameMode currently selects AProjectOmegaCharacter as its default pawn.
- Vehicle and air-vehicle pawn systems exist elsewhere in the source tree.

These are source-level observations only. They do not prove that the current project compiles, that all assets are present, or that an Android build is playable.

## 3. Production architecture priorities

1. Preserve and audit the existing 3D player controller, third-/first-person cameras, combat, health, mobile HUD and input before replacing anything.
2. Establish a production-quality 3D character pipeline: licensed skeletal meshes, skeleton/retargeting rules, locomotion blend spaces, aim offsets, weapon handling, hit reactions, down/death, and animation montages.
3. Establish a modular weapon pipeline with sockets, firing modes, ammunition, reloads, recoil, projectile/trace behavior, attachments, sound and effects.
4. Integrate ground vehicles and air vehicles through dedicated vehicle pawns, movement models, camera modes, seats, boarding/disembarking and damage.
5. Build representative 3D environments and mission spaces with collision, navigation, cover, lighting, streaming and performance budgets.
6. Complete mobile controls: movement joystick, camera look, aim, fire, reload, crouch, prone, jump, interaction, vehicle entry and squad commands.
7. Retain offline single-player as the current product scope unless the user explicitly changes it.

## 4. Asset, licensing and performance requirements

- Use genuine 3D production assets in Unreal-compatible formats and preserve their licenses and attribution records.
- Prefer source assets with sufficient detail; use LODs and platform-specific texture sizes rather than blindly forcing every asset to 4K.
- Hero characters and close-up vehicles need high-quality materials and animation; distant objects must use optimized LODs and sensible draw distances.
- Do not label placeholders, static renders, unrigged models or untested imports as finished playable assets.
- Do not use GLB/FBX files in production until skeleton, scale, materials, collision, animation, license and Unreal import have been checked.
- The user's real face/photo is not currently available in this working context. Keep any commander likeness as a replaceable customization slot; do not invent or claim to have imported the user's likeness.

## 5. Required vertical slices and release gates

### Slice A — Player
- One fully rigged realistic soldier.
- Third-person locomotion, turning, sprint, crouch, prone, jump, aim, fire, reload, hit and death animations.
- Working third-person camera and optional first-person aiming.
- Mobile controls and combat verified in Unreal.

### Slice B — Weapon
- At least one complete weapon with skeletal/mesh setup, firing, reload, recoil, muzzle flash, sound, ammunition and hit feedback.

### Slice C — Vehicle
- At least one drivable ground vehicle with camera, acceleration, steering, braking, collision, entry/exit and damage.
- Then expand to APC/tank with turret and weapon operation.

### Slice D — Air vehicle
- At least one controllable helicopter or aircraft with flight controls, camera, landing, collision and passenger/crew behavior.

### Slice E — World and Android
- A representative 3D combat map with buildings, terrain, cover, navigation and mission flow.
- Successful Unreal 5.6 compile, Android ARM64 package, installation and physical-device test.
- Record frame rate, memory, thermal behavior, load times and control usability on target Android hardware.

## 6. Audio and localization gate

All story scenes, mission dialogue, radio communications and key character lines must have separately recorded and integrated Arabic, Turkish and English voice performances. A scenario is not complete until each language's audio is imported, assigned, triggered and tested in-game. Do not substitute text-only dialogue or generic placeholder audio for completed dubbing.

## 7. Superseded 2D work

The earlier 2D direction documents and 2D-specific classes are retained in repository history for traceability, but are no longer the production target. Do not extend the 2D top-down sprite pipeline for production. Audit references before removing or deactivating any code; preserve reusable gameplay logic and avoid deleting files blindly.

## 8. Truthful completion reporting

A GitHub commit or merged pull request is not an Unreal import, compile, runtime test, Android package or device test. Report each stage separately and only mark it complete when supported by actual evidence.
