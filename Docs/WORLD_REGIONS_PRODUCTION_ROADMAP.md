# PROJECT OMEGA — World Regions Production Roadmap

**Status:** Planning and production contract only. This document and the companion manifest do not contain licensed geographic datasets, terrain meshes, roads, buildings, Unreal maps, World Partition cells, or playable missions.

## World structure

Build the campaign as independently authored regions connected by campaign travel and mission selection. Do not attempt to load every country as one continuous mobile world. Keep each region independently streamable and profile its memory, GPU, storage, and thermal cost on Android.

The machine-readable region register is `Config/WorldRegionExpansionManifest.json`. It registers the requested Syrian governorates and international city groups without inventing coordinates or claiming that any region is playable.

## Production order

1. **Operation Zero training region:** first complete vertical slice. Author a compact mountainous training environment with a traversable ground surface, roads/trails, a small training compound, cover, mission spaces, player start, enemy navigation, lighting, and mobile collision.
2. **Damascus pilot:** first real urban GIS intake. Replace the existing template placeholders only after a real dataset, license, attribution, date, coordinate reference, and all required layers are available.
3. **Remaining Syrian governorates:** prepare independent regional source packages and authored mission districts. Do not derive detailed building geometry from unverified or placeholder data.
4. **International campaign regions:** London, Tokyo, New York, Moscow, Saint Petersburg, Berlin, Hamburg, and Munich. Each requires its own licensed source package and local coordinate transform.

## Required source layers per region

- Elevation/terrain and hydrology
- Road network and district/land-use polygons
- Building footprints and public facilities
- Transport hubs and shops/services
- Vegetation/environment and ambient population/traffic
- Gameplay collision and navigation support

A layer may be marked optional only through a documented region-specific decision. Missing required data keeps the region in intake/planning state.

## Region build pipeline

1. Verify dataset provenance, redistribution rights, attribution, source date, CRS, vertical datum, and coverage.
2. Validate GeoJSON/vector geometry and stable feature IDs.
3. Approve a region origin and transform to Unreal centimetres (X east, Y north, Z up).
4. Generate terrain and modular road/building/environment geometry in an editor-supported pipeline.
5. Import into Unreal Engine 5.6; author a World Partition map, runtime grid `Omega_Runtime`, Gameplay/Environment/POI Data Layers, and HLOD.
6. Add collision, navigation, PlayerStart, mission actors, lighting, audio, and region-specific art direction.
7. Test stream boundaries, save/load, traversal, mission-critical actor persistence, and touch controls.
8. Profile and test on physical Android devices before changing the region status to playable.

## Status vocabulary

- `PLANNED_NO_GEO_DATA`: region registered; no verified source package or playable geometry.
- `SOURCE_INTAKE`: source candidates being reviewed; not approved for use.
- `SOURCE_READY`: provenance, license, CRS, coverage, and required layers validated.
- `UNREAL_IMPORT_IN_PROGRESS`: source geometry is being built/imported; not playable.
- `EDITOR_QA_PENDING`: Unreal map exists but acceptance tests are incomplete.
- `ANDROID_QA_PENDING`: editor tests pass; physical-device performance and gameplay tests remain.
- `PLAYABLE_VERIFIED`: all region acceptance gates pass with recorded evidence.

## Non-claims

No region in the initial register is marked playable. The project still requires a real Unreal Editor 5.6 environment to create and test maps, World Partition cells, HLOD, collision, and Android builds. A manifest, GIS template, or static validator is not a substitute for those outputs.
