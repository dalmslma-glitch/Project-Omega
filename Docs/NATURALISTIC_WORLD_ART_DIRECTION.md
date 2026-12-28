# PROJECT OMEGA — Naturalistic Color and World Art Direction

**Decision:** Approved visual direction for all game content.  
**Engine target:** Unreal Engine 5.6 / Android ARM64.  
**Status:** Art-direction policy and palette reference; not a claim that materials have already been authored, imported, rendered or device-tested.

## Visual objective

Create a grounded, photorealistic military world with restrained cinematic grading. Nature, architecture, equipment, people, water, sky, weather and lighting must retain the visual character of their real materials. Avoid cartoon palettes, neon greens, excessive saturation, universal orange/teal grading, crushed blacks and clipped highlights.

## Global color and material rules

- Treat the values in `Config/OmegaWorldArtDirection.json` as palette anchors, not hard-coded colors for every pixel or every asset.
- Sample and validate against licensed photographic or physically based references. Regional geology, season, altitude, moisture, age and time of day should create local variation.
- Keep Base Color free of baked lighting/shadows. Let the lighting and material response create illumination and shading.
- Use the PBR workflow: Base Color, Normal, Roughness and Metallic where physically applicable. Fabric, ordinary glass, soil, foliage and most masonry are dielectric/non-metallic.
- Separate paint from exposed metal, rubber from steel, cloth from leather, dry asphalt from wet asphalt, and shallow from deep water.
- Preserve source textures. Make reviewed Unreal Material Instances; do not destructively recolor source GLB files.
- Emissive describes a glowing surface; it does not automatically illuminate nearby objects. Add a limited light component only when justified and profiled.
- Armored glazing may remain opaque. Do not make every window translucent.
- Keep white balance, exposure and tone mapping consistent across gameplay cameras. Avoid exposure pumping when looking from sky to interiors.
- Use natural local color variation without random high-frequency noise or obvious repeated texture patterns.

## Environment palette intent

| Environment | Main visual families | Required variation |
|---|---|---|
| Forest | deep/mid foliage green, bark, dark soil, grey rock | species, sun exposure, moisture, leaf age |
| Mediterranean countryside | olive, sage, dry grass, limestone, earth | olive groves, scrub, cultivated fields, seasonal dryness |
| Desert | muted sand, ochre stone, clay, sparse shrubs | geology, shade, dust, sun angle |
| Mountain | grey/tan rock, highland grass, soil, atmospheric haze | strata, elevation, exposed rock, vegetation bands |
| Coast | muted turquoise/shallow water, deep blue-green water, foam, wet/dry sand | depth, wind, weather, shoreline |
| Urban | limestone, aged plaster, concrete, asphalt, brick, weathered metal | building age, repairs, pollution, shade |
| Military | olive drab, field olive, khaki, coyote, rubber, gunmetal, worn steel | biome-appropriate camouflage, paint wear, mud/dust |

## Time and weather

- **Clear day:** neutral daylight; preserve readable shadows and material colors.
- **Overcast:** softer contrast and diffuse skylight; do not apply a flat grey filter.
- **Golden hour:** warm directional sunlight, but neutral material color remains visible in shade.
- **Night:** low ambient visibility, localized practical lights, restrained emissive and carefully budgeted dynamic lights.
- **Rain:** wetness changes roughness and reflections only on exposed surfaces; puddles require suitable geometry.
- **Dust:** atmospheric depth and particles reduce visibility naturally; do not coat the whole scene in orange.
- **Fog:** depth-based atmospheric reduction while near objects retain recognizable color.

## Unreal material review checklist

1. Inspect each imported mesh's material slots and primitive assignments.
2. Verify Base Color, Normal, Roughness and Metallic wiring in the actual Unreal material graph.
3. Compare material response under neutral daylight, overcast, sunset and night.
4. Inspect grazing-angle highlights on glass, painted metal and wet surfaces.
5. Check that foliage does not appear neon, stone does not look plastic, fabric does not look metallic, and concrete/asphalt retain texture.
6. Inspect material consistency across LODs and HLODs.
7. Create mobile-safe material instances and avoid unnecessary translucency, expensive volumetrics and too many dynamic lights.

## Android quality strategy

- Keep the approved high-quality source art; use LOD/HLOD, instancing, mipmaps, texture compression and distance-based detail to control runtime cost.
- Follow `Config/OmegaMobileVisualQuality.json`: default texture target 2K, hero assets may use 4K only with approval and correct aspect ratio.
- Use baked/stationary environment lighting where appropriate; profile dynamic shadows, reflections, translucency and post-processing on actual Android devices.
- Do not promise HDR output or native 4K rendering merely because a quality profile is named HDR/Ultra HD.
- A palette is not accepted until it has been reviewed in Unreal and on a named Android device.

## Release gate

A visual environment passes only after palette review, PBR/material-slot inspection, day/night/weather review, LOD and texture-memory checks, Android GPU/thermal profiling, and physical-device visual approval.

**Truth note:** This document and its JSON palette establish consistent art direction. They do not create or recolor assets, import materials, create playable maps, compile Unreal C++, package an APK, or prove that the game currently renders photorealistically.
