# PROJECT OMEGA — Mobile 3D Visual Quality Standard

Target: Unreal Engine 5.6, Android ARM64. Art direction: realistic, fully 3D third-person military action game.

## Non-negotiable world rules
- Gameplay characters, weapons, vehicles, aircraft, props, terrain, buildings and effects are 3D assets.
- No flat character sprites, billboard soldiers, 2D gameplay maps, or top-down 2D production assets.
- UI icons and HUD overlays may be 2D because they are interface elements, not world geometry.
- Character assets must be skeletal meshes with usable animation sequences. A GLB container check does not prove Unreal import or playback.

## PBR material standard
Final hero and environment materials use a physically based workflow:
- Base Color: authored albedo without baked lighting or shadows.
- Normal: tangent-space normal map with correct import and compression settings.
- Roughness: controls surface response; avoid one-value plastic-looking surfaces.
- Metallic: used only where the material is physically metallic.
- Ambient occlusion may improve contact/detail, without baking strong directional lighting into albedo.

Every imported material must be visually checked in Unreal. Automated inventory can confirm assigned material assets, but cannot prove shader graph channel connections.

## Texture and 4K policy
- Default texture target: up to 2048 px on the longest side for ordinary Android assets.
- 4096 px textures are reserved for approved hero assets, close-up assets, or selected environment focal points.
- 4K is not a blanket requirement and must not be achieved by upscaling small source textures.
- Preserve source aspect ratio; use mipmaps and Android-appropriate texture compression.
- Review texture memory per map and device tier before release.

## Geometry, LOD and collision
- Large static meshes and skeletal characters must have at least two useful LOD levels before mobile release.
- LODs preserve silhouette and gameplay readability; verify transitions at real gameplay distances.
- Use simple gameplay collision where possible; do not rely on render triangles for every collision query.
- Review scale, forward axis, pivots, wheel/rotor pivots, skeletal hierarchy and collision in Unreal.
- Desktop-only rendering assumptions must not be required for Android gameplay.

## Mobile lighting, shadows and reflections
- Use a mobile-compatible rendering path and profile on the actual Android GPU.
- Prefer baked/static or stationary environment lighting where practical.
- Reserve real-time dynamic shadows for the player, nearby enemies and important moving objects.
- Use reflection captures and authored material response for environment reflections; do not assume expensive desktop screen-space effects are available.
- Validate exposure, tone mapping, shadow quality and reflection appearance on target devices.

## Required quality tiers
- Smooth: lowest scalable effects and resolution scale for thermal/performance recovery.
- Balanced: default mobile baseline.
- HD: higher resolution and selective shadow/material quality for capable devices.
- HDR and Ultra HD are aspirational labels until actual device support and output are verified; they do not promise native 4K or HDR output.

## Automated audit and manual gates
Run Tools/Unreal/AuditOmegaMobileVisualQuality.py inside Unreal Editor after the GLB batch import. It writes Saved/OmegaMobileVisualQualityAudit.json with available mesh LOD, material assignment and texture-dimension observations.

The report is an inventory aid, not visual certification. Unreal Editor review is still required for PBR channel wiring, texture compression, LOD quality, collision, pivots, lighting, shadows, reflections, Android GPU performance and thermal behavior.

Release gate: no 3D asset is production-ready until it passes Unreal visual review and Android device QA. This standard does not claim current source assets have already passed those gates.
