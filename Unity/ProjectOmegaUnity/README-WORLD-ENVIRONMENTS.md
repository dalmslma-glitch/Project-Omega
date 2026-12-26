# PROJECT OMEGA — Global World Environments

This branch now includes starter systems for building varied regions rather than repeating one city.

## Region types
Create a `WorldEnvironmentProfile` asset for each region. Supported biome presets include:
- Mediterranean coast
- Desert
- Alpine mountains
- Temperate forest
- Tropical environment
- Arctic / snow
- Dense urban areas

Architecture styles include Mediterranean, Middle Eastern, European, modern, industrial and rural.

## Runtime/editor systems
- `ProceduralTerrainGenerator`: creates a seeded height mesh with broad and fine noise.
- `RoadNetworkBuilder`: builds road surfaces and optional shoulders along assigned waypoint transforms.
- `EnvironmentPropScatterer`: scatters assigned tree, rock and bush prefabs onto colliders.
- `WorldEnvironmentProfile`: stores biome, architecture, color, terrain and road parameters.

## Important setup
These are modular foundations, not finished real-world cities. A Unity scene still needs:
1. Region-specific building, road, terrain, tree, rock, bridge, streetlight and furnishing prefabs.
2. Materials and high-quality PBR textures, including regional variations.
3. Road waypoint layouts, junctions, sidewalks, bridges, tunnels and traffic props.
4. Terrain colliders and suitable ground layers before scattering vegetation.
5. Lighting, sky, weather, audio, LOD groups, occlusion and chunk boundaries.
6. Mission routes, interiors, navigation meshes and collision testing.

Use separate world chunks for large maps. Avoid generating every object in one scene at once. Profile memory, draw calls and frame time on target Android devices before choosing final chunk sizes and quality settings.

No Unity compilation, scene assembly, Android build or device test is claimed by this source-only foundation.
