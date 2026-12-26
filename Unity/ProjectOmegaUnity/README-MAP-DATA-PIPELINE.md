# PROJECT OMEGA — Real-World Map Data Pipeline

## Current foundation
- `RealWorldMapManifest`: ScriptableObject data model for settlements and landmarks.
- `RealWorldMapTile`: geographic bounds and metadata for one streamed tile.
- `RealWorldMapTileStreamer`: toggles prepared tile roots by player distance.
- `SettlementReferenceDefaults`: selected Syrian settlement anchors to start map planning.
- `GeoCoordinateProjector`: local geographic-to-Unity conversion using an equirectangular approximation.
- `BuildingFootprintExtruder`: creates a basic extruded building from an ordered geographic footprint.
- `RoadNetworkBuilder`: creates road strips from scene waypoints and now skips missing/duplicate waypoint references.

## Accuracy and projection boundaries
The settlement list is a starter reference list, not every Syrian city, town or village. Coordinates are approximate city anchors. The current projector is a local tangent/equirectangular approximation, suitable only for a limited area around its configured origin. Use separate projector origins and map scenes for Syria and London; do not project both regions around one origin. For production-scale data, preprocess coordinates into an appropriate projected metric CRS and preserve the CRS and origin metadata with every tile.

The building footprint extruder currently expects an ordered polygon supplied as latitude/longitude pairs. Its roof triangulation uses a triangle fan and therefore assumes a convex footprint. Concave or complex building polygons, multipolygons, holes and building relations must be triangulated/processed by a GIS or editor import pipeline before use. It generates a simple blockout extrusion, not a photorealistic architectural model or interior.

## Recommended real-world data workflow
1. Obtain OpenStreetMap extracts for Syria and Greater London from a suitable provider, respecting ODbL attribution, provider terms and usage limits.
2. Keep source metadata and attribution with the imported dataset. Do not treat hand-entered city anchors as a substitute for street/building geometry.
3. Filter roads, paths, buildings, water, landuse, bridges, tunnels and points of interest by region.
4. Reproject geographic coordinates to a suitable local metric CRS before mesh generation. Keep a distinct origin/CRS per region and tile.
5. Validate and repair polygon topology; triangulate concave footprints and handle holes/multipolygons before sending footprints to Unity.
6. Generate roads, building footprints and terrain as editor-time assets, not every frame at runtime.
7. Split data into small map tiles; store each tile's geographic bounds, source, CRS, attribution and content version.
8. Add custom 3D landmark models, interiors, road furniture and locally accurate materials where visual fidelity matters.
9. Verify scale, road topology, elevations, collisions, navigation and visual match against current references tile by tile.

## What is not complete yet
No complete OSM extract has been imported into this branch. No complete playable Syrian governorate or London district has been generated. The scripts are foundations that need actual source data, prefabs/materials, scene assembly and validation. No Unity compilation, Android build or device test is claimed.
