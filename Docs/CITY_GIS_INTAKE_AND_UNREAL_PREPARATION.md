# PROJECT OMEGA — City GIS Intake and Unreal Preparation

**Purpose:** A repeatable, provenance-aware intake gate for licensed geographic datasets before city content is prepared for Unreal Engine 5.6.

## Pilot scope

Damascus Metropolitan Region is the first pilot registry entry. The repository currently has no sourced city GIS package or playable Damascus geometry. This workflow defines how a real package can be accepted without fabricating coordinates, buildings or roads.

## Package structure

Each provider/dataset delivery is stored in its own package directory:

```
Data/World/SY_DAMASCUS_METRO/<package-version>/
  manifest.json
  layers/
    terrain_elevation.geojson
    hydrology_coastline.geojson
    road_network.geojson
    districts_land_use.geojson
    building_footprints.geojson
    public_facilities.geojson
    transport_hubs.geojson
    shops_services.geojson
    vegetation_environment.geojson
    ambient_population_traffic.geojson
    navigation_collision.geojson
```

The committed template is `Data/World/SY_DAMASCUS_METRO/manifest.template.json`. It contains no fabricated feature geometry. Replace all provenance placeholders and add the actual licensed layer files before marking the package SOURCE_READY.

## Required provenance

Every package records a unique source ID, provider, dataset title/version, license terms, attribution text, and source date. Each feature carries a stable `feature_id` and matching `source_id`. The original source archive and provider metadata must be retained separately under the applicable license. A source label alone does not prove that the license permits redistribution or game use; a human license review remains mandatory.

## Intake validation

Run from the repository root:

```bash
python3 Tools/World/ValidateCityGISPackage.py Data/World/SY_DAMASCUS_METRO/<package-version>/manifest.json
python3 -m unittest discover -s Tools/World -p 'test_*.py'
```

The validator checks CRS declaration, coordinate order/ranges, supported GeoJSON geometry types, non-empty layers, closed polygon rings, unique feature IDs, package path containment, and per-feature source identity. For `SOURCE_READY` and `VALIDATED_FOR_IMPORT`, it also requires all eleven canonical city layers, a non-placeholder source URL, and a SHA-256 fingerprint for every layer file; fingerprints are recomputed and compared during validation. It rejects placeholder provenance and path traversal. The template state remains a planning scaffold and is not evidence of a source-ready package; it can be structurally checked without real source files, while source-ready states enforce the complete layer and checksum gates.

## Conversion and Unreal staging

1. Preserve the source package unchanged and record its checksum in the project source ledger.
2. Reproject source data to a documented local metric coordinate system suitable for the region; do not treat longitude/latitude as Unreal centimeters.
3. Establish a documented region origin and vertical datum before creating Unreal transforms.
4. Convert terrain/elevation to a Landscape or approved terrain pipeline; roads to connected spline/road graph inputs; building footprints to instanced or authored building masses; public facilities and shops to typed placement records.
5. Generate separate render, collision and navigation representations. Keep source IDs on imported assets or a sidecar mapping for traceability.
6. Assign reviewed naturalistic regional material profiles from `Config/OmegaWorldArtDirection.json`; source GIS colors are not final game materials.
7. Stage the result in a non-playable blockout level first. Test scale, alignment, road continuity, collision, navigation and World Partition boundaries before adding high-detail art.

## Import gates

- Dataset license and attribution approved for the intended distribution.
- Coordinate reference and vertical datum independently verified.
- Geometry, topology, duplicate features and coordinate precision reviewed.
- Road graph connectivity and measured routes independently checked.
- Unreal origin and transform validated against control points.
- Materials, LOD/HLOD, collision and navigation reviewed in-editor.
- Android memory/GPU/streaming profiling completed on a physical device.

## What this does not do

The validator does not download GIS data, verify a license, prove geographic accuracy, repair topology, build roads/buildings, create Unreal assets, or compile/package the game. A passing intake check is not an Unreal import or playable-city approval.
