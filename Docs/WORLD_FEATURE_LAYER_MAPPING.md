# World Feature Layer to Data Layer Mapping

This mapping defines an explicit handoff from the eleven canonical city GIS intake layers to the three Data Layer names required by the World Streaming plan.

## Run

From the repository root:

\`\`\`bash
python3 Tools/World/ValidateWorldFeatureLayerMapping.py
python3 -m unittest Tools/World/test_world_feature_layer_mapping.py
\`\`\`

The validator cross-checks the mapping against the Damascus pilot GIS manifest and the streaming-plan Data Layer declarations. It rejects missing/duplicate source layers, unknown GIS layers, undeclared Data Layer targets, malformed GIS layer inventories and missing semantic roles.

## Current assignment policy

- **Environment:** terrain, water/coastline, district context, building shells and vegetation.
- **Gameplay:** roads, ambient population/traffic and navigation/collision.
- **POI:** public facilities, transport hubs and shops/services.

These are explicit planning assignments, not automatic inference from geometry or filenames. The project may revise them deliberately after Unreal authoring and profiling.

## Limitations

The mapping is metadata only. It does not create Unreal Data Layer assets, actors, roads, buildings, landscape, navigation meshes, collision, HLOD or World Partition cells. The GIS package remains a template and is not source-ready. Licensed source data, coordinate conversion, approved world bounds, generated cells, feature indexing, Unreal Editor import, compilation, Android packaging and device QA are still required.
