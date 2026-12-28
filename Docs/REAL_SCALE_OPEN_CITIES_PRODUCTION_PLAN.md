# PROJECT OMEGA — Real-Scale Open Cities and Provinces

**Decision:** Approved production direction, not a claim of completed maps.
**Engine target:** Unreal Engine 5.6.
**Player experience:** A large, explorable third-person world in which city districts, roads, villages, inter-city routes, airports, shops, public spaces and landmarks feel geographically coherent.
**Quality rule:** Preserve high source-art quality, but stream and scale runtime detail for the target Android device. Never claim a whole real city is complete until it is built, compiled, playable and profiled.

## 1. World-scale rules

- Use a geographic reference coordinate system and a documented conversion to Unreal centimeters. Keep source coordinates, elevation datum, coordinate reference system, and transform metadata with every region.
- Preserve real relative distances and road connectivity between districts, towns and provinces. Do not compress a 40 km journey into a few hundred meters for convenience.
- Represent the world as a hierarchy: country/province overview, inter-city landscape, city districts, neighborhood blocks, streets, parcels/buildings, and enterable interiors.
- Use real-world geography as a visual/geographic reference where data is lawfully available. Fictionalize combat events, factions, mission targets and sensitive facilities.
- Maintain a source ledger for every GIS dataset, aerial image, building model, texture, sound and landmark, including license, attribution, date and permitted use. Do not scrape or redistribute copyrighted map tiles or proprietary 3D city data.
- Do not imply that every building interior is enterable. Mark buildings as exterior-only, limited-interior, or fully enterable and prioritize gameplay-relevant locations.

## 2. City completeness specification

Every city region should include, where supported by lawful source data:

- Street network: motorways, arterial roads, local streets, alleys, junctions, roundabouts, bridges, tunnels, sidewalks, crossings, road signs, lane markings and street lighting.
- Urban fabric: residential blocks, apartment towers, villas, commercial streets, markets, shops, restaurants, workshops, garages, warehouses, offices, schools, hospitals, parks, sports grounds and civic buildings.
- Transport: bus stops, stations, depots, parking areas, fuel stations, service roads, rail corridors and realistic route connections.
- Airports and airfields: terminal and apron layout, runways, taxiways, hangars, access roads and perimeter context, using public/copyright-cleared references. These are game environments, not operational aviation training.
- Industrial and logistics areas: factories, yards, ports where geographically appropriate, storage facilities and freight routes.
- Terrain and nature: elevation, hills, wadis/streams, coastline, vegetation, farmland and rural settlements.
- Living-world presentation: ambient pedestrians, civilian traffic, parked vehicles, shop signage, street furniture, waste bins, utility poles, cables, drainage, construction details, day/night lighting and weather response.
- Landmark fidelity: recognizable skyline and public landmarks, while avoiding unsupported claims of exact replicas.

## 3. Real-distance and traversal acceptance

- Establish a geospatial master for each province and city. Store authoritative coordinates and measured route lengths separately from Unreal world coordinates.
- Validate selected known point-to-point distances against the source GIS network and record tolerance. Straight-line distance and drivable route distance must not be confused.
- Use connected roads for travel between city districts and provinces; do not teleport or silently shorten routes unless a clearly labeled fast-travel option is selected.
- Provide a world map, district map, compass, road labels, destination markers and travel estimates based on the actual in-game route graph.
- Use terrain elevation and road grade to avoid flat, disconnected city layouts.

## 4. Unreal Engine implementation architecture

- Organize each province as a world package and each city/district as independently streamable regions.
- Use World Partition or an equivalent tested streaming layout, Data Layers for mission variants/time/weather, HLOD for distant city blocks, and hierarchical instancing for repeated street props.
- Build a distance-based detail ladder: far skyline silhouettes; mid-distance district/building masses; near detailed facades and street props; selected enterable interiors.
- Use Nanite, virtual shadow maps, high-resolution textures and expensive lighting only after platform compatibility and memory/GPU profiling. Keep scalable fallback materials and lighting for Android.
- Separate collision/navigation meshes from decorative meshes. Generate and validate NavMesh by streamed region, with road/vehicle traversal data separate from pedestrian navigation.
- Use deterministic region IDs, origin/coordinate transforms, asset naming conventions, and automated checks for missing collision, LOD/HLOD, invalid scale, missing license metadata and broken region references.
- Stream audio zones and ambient systems by region; avoid spawning every pedestrian, vehicle or sound source across the entire province at once.

## 5. Production order

1. **Geospatial foundation:** choose a single pilot city and province boundary; record coordinate reference, scale, lawful datasets and validation checkpoints.
2. **Pilot vertical slice:** build one continuous representative district with roads, blocks, shops, a public landmark, traffic dressing, navigation, lighting and at least one enterable building.
3. **District expansion:** connect adjacent districts with measured road distances and test streaming across boundaries.
4. **City completion:** add all major districts, transport facilities, public services, commercial/industrial zones and representative interiors.
5. **Province connection:** add towns, villages, countryside, highways, terrain and measured inter-city travel routes.
6. **Additional cities/provinces:** reuse the validated pipeline, not duplicated hand-built guesses.
7. **Android optimization:** profile memory, GPU, CPU, storage, streaming hitches, heat and battery on named devices; tune density and LOD without falsifying geography.

## 6. Acceptance checklist per city

A city cannot be called complete until:
- Geographic bounds, scale and major coordinates are documented.
- Major districts and road connections are present and route distances are validated.
- Major public facilities and transport areas are represented.
- Shop fronts and representative interiors are populated according to the authored coverage plan.
- Collision, pedestrian navigation, vehicle routes, streaming boundaries and mission traversal pass tests.
- Day/night and weather states are checked.
- Asset licenses and attribution are recorded.
- Unreal compile, packaged Android build, and physical-device gameplay/performance evidence exist.

## 7. Current project truth

The current repository status describes an early Unreal source scaffold and explicitly says there is no authored playable map, configured PlayerStarts/NavMesh/spawn points, successful Unreal compile, Android package, or device QA recorded. This document establishes the target architecture and production gates only. It does not create city geometry, GIS data, buildings, roads, airports or playable maps by itself.
