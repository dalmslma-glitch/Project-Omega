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
- Validate selected known point-to-point distances against the source GIS network and record tolerance. Straight-line distance and drivable route distance must not be confused. The current route-geometry utility reports the sum of supplied GeoJSON line segments (a geodesic geometry length), not a network shortest path or driving distance; it preserves input and geometry SHA-256 fingerprints plus source provenance.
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


## 8. Inter-city travel and military air transport gameplay

### Geographic distance and travel time
- Keep geographic distance, road-network distance, and in-game travel time as three separate values.
- Road distance is calculated from the connected road graph; air distance is calculated from the chosen airport/landing-zone pair and the authored flight corridor. Never display straight-line distance as a drivable road distance.
- Preserve the geographic scale between cities and provinces. Travel time may vary naturally with the selected vehicle, route, weather gameplay modifiers, and optional fast-travel choice; do not shrink the map to make trips shorter.
- The world map should show the origin, destination, route type, measured distance, estimated travel time, and currently available transport options.

### Squad airlift loop
- Add an air-transport mission flow: select destination city/region, choose an available transport aircraft, review squad passenger capacity, board the commander and eligible squad members, travel, land at the destination airport or authored landing zone, then disembark and resume the mission.
- Support transport helicopters for shorter regional links and transport aircraft for longer inter-city links. Each vehicle has a clearly defined passenger capacity, seat layout, boarding point, exit/landing interaction, and required animation set.
- Keep a passenger manifest so every boarded squad member is accounted for. Prevent boarding beyond configured seat capacity and prevent departure if required squad members are still outside, unless the player explicitly confirms a partial squad.
- On arrival, validate safe placement positions and available ground/navigation space before releasing passengers. If no safe exit point exists, keep passengers aboard and offer another authored exit/landing point rather than spawning them inside obstacles.
- Preserve squad health, roles, equipment, mission state, and save data throughout the trip. The player can choose a full playable flight or an optional cinematic/fast-travel journey; the latter must be clearly presented as a skip, not as a claim that the player physically traversed the route.
- Airports and landing zones are authored game locations connected to the city road network. Terminals, hangars, aprons, access roads, parking, service areas and visible aircraft make them feel like part of the same city rather than isolated menus.
- Use authored flight corridors and mission boundaries for game navigation. This is a fictional game transport feature, not real-world aviation or military operating guidance.

### Existing source hooks and integration gaps
- The repository already has an arcade air-vehicle Pawn with player enter/exit, passenger boarding/disembarking hooks, configurable passenger seat points, and mobile flight input. The existing squad-aircraft passenger flow documents boarding registered squad members within 1,800 cm when seat points are configured.
- Existing aircraft passenger seat points must be configured per aircraft Blueprint; the source does not automatically create seats or guarantee a safe landing/exit.
- Existing aircraft disembark behavior uses a simple lateral placement and lacks a complete safe-ground sweep, route graph, airport-to-airport trip manager, passenger manifest UI, long-distance world streaming integration, and complete seated/boarding animations.
- Existing air Pawn flight is documented as an arcade prototype, not validated aerodynamics. It must not be represented as a finished transport-aircraft system.
- Required next engineering gates: safe seat/exit validation, transport manifest and squad completeness checks, destination/route selection, world-region streaming during travel, airport/landing-zone interactions, animation/audio, save/resume, Unreal compile, and physical Android QA.

## 9. Acceptance checklist for inter-city transport

A transport feature is complete only when:
- The selected origin and destination resolve to real authored regions and valid transport facilities.
- The displayed distance is measured using the correct route type and coordinate source.
- The chosen aircraft has a configured passenger capacity and seat points.
- All passengers are accounted for in the manifest; no duplicate or over-capacity boarding occurs.
- A complete flight or clearly labeled fast-travel option reaches the correct destination region.
- The arrival location is streamed and safe disembark positions are confirmed before passengers exit.
- Squad state and mission progression persist after arrival and after save/resume.
- Touch controls, UI, loading, performance, and thermal behavior pass tests on a physical Android device.


## 10. Initial region and route data registry

- Added `Config/WorldRegionManifest.json` as the first data-driven registry for the Damascus metropolitan pilot, Homs, Aleppo, and Latakia regions.
- Added reference facility IDs for Damascus International Airport, Aleppo International Airport, and Bassel Al-Assad International Airport.
- Added planned air-transport links Damascus–Aleppo and Damascus–Latakia, plus a planned road-network corridor Damascus–Homs–Aleppo.
- Geographic coordinates, region bounds, route geometry, measured distances, and travel-time estimates intentionally remain null until sourced from licensed GIS data and validated. No invented kilometre values are presented as real.
- Added `Tools/Unreal/ValidateWorldRegionManifest.py` and wired it into the source-structure workflow to validate IDs, references, units, and honest unset measurement fields.


## 11. Complete region content-layer and data-provenance contract

- Expanded `Config/WorldRegionManifest.json` with explicit coordinate order, bounds order, and required production layers for terrain/elevation, hydrology/coastline, road network, districts/land use, building footprints, public facilities, transport hubs, shops/services, vegetation, ambient population/traffic, navigation/collision, and streaming/HLOD/LOD.
- Added optional authored interiors/landmarks as a separate tracked layer.
- Added `Config/WorldRegionManifest.schema.json` as the formal JSON Schema contract for region, facility, source provenance, and route records.
- Strengthened `Tools/Unreal/ValidateWorldRegionManifest.py`: sourced coordinates/bounds require source records; source records require provider, dataset, license, attribution and date; non-planned regions/facilities require complete source-backed placement; measured/playable routes require measured distances and route provenance; playable regions require all mandatory layers approved.
- GitHub source workflow now syntax-checks both JSON files and runs the validator.
- The current four regions remain PLANNED with no fabricated coordinates, geometry, or distances.


## 12. Sourced route-distance measurement utility

- Added `Tools/World/MeasureRouteGeometry.py` to measure GeoJSON LineString and MultiLineString route lengths by summing WGS84 great-circle segment distances.
- Each route feature must carry route ID, source ID, provider, dataset, license, attribution, and source date. The output includes a geometry SHA-256 fingerprint for traceability.
- Added unit tests for equatorial distance, multi-segment paths, multipart paths, invalid coordinates, and missing provenance; GitHub Actions now runs these tests.
- The tool measures only the supplied geometry. It does not generate a road route, confirm that a road is open, or substitute for authoritative GIS/source review.
