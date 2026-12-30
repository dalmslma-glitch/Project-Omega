# PROJECT OMEGA — Full Production Execution Plan

**Target:** Unreal Engine 5.6 / Android ARM64  
**Status:** Master execution plan and coverage register. It is not a claim that the listed assets or maps have been built.

## 1. Production rule

The project is developed as a real-time, fully 3D, offline, third-person action campaign. First-person aiming is an optional camera mode. No 2D, top-down, sprite, or flat-world substitute is acceptable.

Work is organized into complete, testable production batches. A batch is not complete because its documentation or validator exists: the Unreal assets must be imported, opened, exercised, packaged, and tested on Android.

## 2. Dependency order

### Batch A — Operation Zero vertical slice
- Create the first Unreal test map from the existing fictional 1.4 km greybox layout.
- Create Landscape, sculpted ridges, valley floor, cliffs, rock layers, dirt and gravel roads.
- Create modular command camp, firing range, vehicle pad, rescue outpost and extraction zone.
- Add PlayerStart, NavMeshBoundsVolume, mission triggers, squad/enemy spawners and vehicle spawn points.
- Add a complete tutorial mission with save/resume.
- Configure World Partition, Data Layers, HLOD and streaming only after measuring the level in Unreal.
- Pass desktop editor functional tests, then Android ARM64 performance and thermal tests.

### Batch B — Modular environment and building library
Build reusable, measurable kits rather than isolated one-off buildings:
- Military: command building, barracks, guard post, hangar, motor pool, checkpoint, perimeter wall, watchtower.
- Residential: low-rise house, apartment block, courtyard house, roof stairwell, balcony, shopfront.
- Commercial: market stall, grocery, pharmacy, restaurant, workshop, fuel station.
- Industrial: warehouse, factory hall, loading dock, container yard, power substation.
- Civic and transport: school, clinic, police station, bus terminal, railway station, airport terminal.
- Every kit requires clean pivots, modular snap dimensions, interior/exterior material IDs, collision, LODs, lightmap or mobile-lighting review, doors/windows and navigation clearance.
- Do not make a city from repeated identical building copies. Use controlled facade, roofline, material, damage and prop variants.

### Batch C — Natural world library
- Terrain families: mountain limestone, basalt, desert gravel, agricultural soil, forest floor and urban ground.
- Landscape layers: base soil, rock face, scree, sand, grass, dry grass, snow only where geographically appropriate.
- Nature: trees, shrubs, grasses, crops, rocks, boulders, fallen branches and water edges.
- Weather: clear, overcast, fog, dust and rain where supported by the target rendering path.
- Day/night: sun and sky calibration, exposure, ambient sound transitions and mission visibility.
- Use instancing, density controls, culling and LODs. Profile foliage overdraw and shadow cost on Android.

### Batch D — Character and animation production
- Audit source license and attribution before import or redistribution.
- Import skeletal mesh and skeleton; verify scale, axes, reference pose and material slots.
- Create IK Rig and IK Retargeter only after skeleton hierarchy comparison.
- Build locomotion state machine: idle, walk, jog, sprint, stop, turn, crouch, aim, fire, reload, hit, downed, revive and death.
- Verify weapon hand placement, left-hand support grip, foot contact, root motion and transitions.
- Build separate animation profiles for player, squad, enemy and vehicle crew where skeleton compatibility requires it.
- Create and verify LODs, physics assets and Android material budgets.

### Batch E — Combat, AI and mission systems
- Validate weapon data, firing cadence, ammunition, reload, hit detection, damage and recoil.
- Add cover selection, perception, patrol, investigate, pursuit, disengage and squad coordination.
- Add friendly squad follow, hold, regroup, revive and extraction behaviours.
- Use data-driven mission objectives with explicit states, prerequisites, failure conditions and save persistence.
- Test mission completion and resume with the device offline.

### Batch F — Vehicle and aircraft production
- Ground: truck, MRAP, APC and tank.
- Air: drone, utility helicopter, transport helicopter, attack helicopter and jet.
- For each: verify model scale, forward axis, pivots, wheels/rotors, collision, mass, suspension or flight model, damage, camera, seats and exit positions.
- Add touch controls and readable mobile HUD.
- Do not treat a GLB model or manifest entry as a functioning vehicle.

### Batch G — City and geographic chapter production
- Start with a licensed Damascus pilot after the Operation Zero slice.
- Every real city package must record source provider, dataset version, license, attribution, download date, CRS, vertical datum, transform, coverage and omissions.
- Required layers: terrain/elevation, hydrology, road hierarchy, districts/land use, building footprints/heights where licensed, public facilities, transport hubs, vegetation, collision and navigation.
- Convert GIS features into Unreal-ready geometry or procedural generation inputs; verify coordinate origin and scale.
- Divide regions into tested World Partition cells, HLOD layers and mission streaming zones.
- Build playable districts in authored chapters. Do not promise an entire real-world metropolitan area as one seamless mobile map before profiling.
- Expand to the remaining Syrian governorates, then London, Tokyo, New York, Moscow, Saint Petersburg, Berlin, Hamburg and Munich.

### Batch H — Campaign, voice and presentation
- Establish campaign order, mission prerequisites, briefings, cinematics and debriefs.
- Arabic commander/radio voice is the current audio priority; Turkish and English may use subtitles until separately recorded.
- Verify audio files, import settings, SoundWave/SoundCue or MetaSound routing, subtitle timing and offline playback in Unreal.
- Keep dialogue IDs stable across languages and missions.

### Batch I — Android release
- Build with the approved Unreal 5.6 Android toolchain on a supported build machine.
- Package ARM64, install on physical Android hardware and record build logs.
- Test all graphics tiers as real settings, not labels alone.
- Profile frame time, GPU, RAM, texture pool, thermal throttling, storage, loading and streaming.
- Run crash, suspend/resume, airplane-mode and long-session tests.
- Keep high-quality assets and scalable settings; do not silently downgrade the art direction.

## 3. City production definition of done

A city chapter is accepted only when:
1. All source datasets have documented licenses and attribution.
2. Coordinate reference and vertical datum are verified.
3. Terrain, roads, buildings and landmarks have been imported or generated as 3D geometry.
4. Roads connect and have tested vehicle widths, junctions and collision.
5. Buildings have believable height, footprints, entrances, interiors where mission-critical, and navigation rules.
6. World Partition cells stream without gaps, duplicate actors or mission-state loss.
7. HLOD preserves recognizable skyline and silhouettes.
8. Mission routes and spawn points are playable.
9. Android memory, GPU, thermal and loading budgets pass on target hardware.

## 4. Existing limitations that must remain visible

- Repository code has not yet been proven to compile in Unreal 5.6.
- No verified .umap or .uasset content currently exists in the audited Content folder.
- City GIS manifests are templates; real licensed geometry has not been supplied.
- Existing GLB checks are source-file audits, not Unreal import or animation playback certification.
- No Android APK or physical-device gameplay test is currently verified.

## 5. Tracking

Use `Config/OmegaProductionCoverageManifest.json` as the coverage register. Update a status only when evidence exists. Allowed status progression:

`PLANNED` → `SPECIFIED` → `SOURCE_READY` → `IMPORTED` → `EDITOR_VALIDATED` → `PLAYABLE` → `ANDROID_QA_PASSED`.

A failed gate returns the item to the appropriate earlier state. Never skip stages.
