# PROJECT OMEGA — Real-World Map Data Pipeline

This update adds:
- `RealWorldMapManifest`: ScriptableObject data model for settlements and landmarks.
- `RealWorldMapTile`: geographic bounds and metadata for one streamed tile.
- `RealWorldMapTileStreamer`: toggles prepared tile roots by player distance.
- `SettlementReferenceDefaults`: selected Syrian settlement anchors to start map planning.

## Important accuracy boundary
The settlement list is a starter reference list, not every Syrian city, town or village. Coordinates are approximate city anchors. A real-world-accurate map requires importing authoritative/open geospatial datasets, checking coverage and licensing, then validating geometry and landmarks against current references.

## Recommended data workflow
1. Download OpenStreetMap extracts for Syria and Greater London from a suitable provider, respecting ODbL attribution and provider usage limits.
2. Filter roads, paths, buildings, water, landuse, bridges, tunnels and points of interest by region.
3. Convert the geographic data to a projected metric coordinate system before creating Unity meshes.
4. Split data into small map tiles; store each tile's bounds in a `RealWorldMapTile` asset.
5. Generate roads/building footprints/terrain as editor-time assets, not every frame at runtime.
6. Add custom 3D landmark models and interiors where high visual fidelity matters.
7. Verify each tile's scale, road topology, elevations, collisions, navigation and visual match.

Do not use approximate coordinate anchors as proof of exact street-level accuracy. This branch has not yet imported complete OSM extracts or generated complete playable cities. No Unity compilation or Android build is claimed.
