# Project Omega — Realistic 2D Visual Direction

**Status:** Approved visual direction and confirmed strict direct top-down camera; production art and runtime renderer are still pending.
**Decision:** Production-facing characters, vehicles, weapons and battlefield presentation should use realistic 2D artwork and animated sprite sequences, not 3D character or vehicle models.

## 1. Visual target

Use the user-approved cinematic tank reference as the art-direction benchmark:
- Photorealistic military appearance; no cartoon, toy, low-poly or flat-icon treatment.
- Detailed materials, camouflage, dirt, wear, lighting, smoke and battlefield atmosphere.
- Create source artwork at 4K (3840×2160) when the composition and asset justify it.
- Preserve native aspect ratio and sharpness. Do not upscale small source images to claim 4K.
- Prepare optimized runtime atlases and frame sizes for Android; 4K is a source/hero-background target, not a requirement for every sprite frame.

## 2. 2D animation approach

Use sprite sheets / flipbooks and layered 2D compositing from a strict direct top-down camera (looking vertically down onto the XY gameplay plane):
- Soldiers: directional movement sets, idle, walk, run, crouch, prone, aim, fire, reload, hit reaction and fall/death; use consistent camera angle, scale, lighting and foot-contact alignment across frames.
- Vehicles: separate layered artwork where useful (hull, turret, barrel, wheels/tracks, doors, ramp), with frame sequences or pivot-based 2D layer animation. Do not imply that a single still image can provide full movement.
- Tank: distinct hull movement, track animation, turret rotation and barrel elevation layers/sequences.
- Battlefield: 2D environment layers with parallax, particles and animated effects for depth; smoke, dust, fire and explosions should use optimized flipbooks.
- UI: 2D HUD and touch controls.

## 3. Asset pipeline and acceptance

1. Store licensed source artwork under `AssetsSource/2D/`, grouped by `Characters/`, `Vehicles/`, `Environments/`, `Effects/`.
2. Record source URL, author, license, attribution requirement and modification notes for every third-party asset.
3. Export runtime sprite sheets/atlases with consistent frame dimensions, transparent backgrounds where needed, pivot metadata and animation timing.
4. Validate that all frames align without jitter, silhouettes remain readable at phone resolution, and compression does not destroy detail.
5. Profile memory, draw calls, texture atlas size, frame pacing and thermal behavior on Android before approving an asset set.

## 4. Important architecture boundary

The existing repository contains Unreal C++ classes built around 3D `ACharacter`, `APawn`, static meshes, vehicle pivots and 3D camera components. This direction document does **not** convert those systems to 2D and does not claim the game currently renders as 2D.

Before implementation, the gameplay presentation must be migrated deliberately to a 2D-compatible scene architecture (for example Paper2D sprites/flipbooks or a custom 2D billboard/sprite system), with movement, collision, aiming, squad AI, camera, vehicles and touch input reviewed together. Do not continue importing new GLB/FBX vehicle or character meshes as production art after this direction is adopted.

The gameplay camera decision is confirmed: strict direct top-down orthographic view. All soldier, weapon, vehicle and environment sprites must be authored for this exact view; do not mix isometric, oblique, side-view or 2.5D art.

## 5. Release gate

Do not call the 2D conversion complete until:
- One playable soldier and one vehicle use the new 2D asset pipeline.
- Movement and all required animation states work without visible frame jitter.
- Camera, aiming, collision and touch controls are tested in Unreal.
- A representative battlefield scene runs on Android with measured performance.
- Licensed source and attribution records are present.
- A successful Unreal compile, Android package and physical-device test are recorded.

**Current truth:** This change records the approved visual direction only. It does not yet implement the 2D renderer, convert existing 3D gameplay classes, import finished sprite sheets, compile Unreal, or build an APK.
