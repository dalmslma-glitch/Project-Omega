# WGS84 GeoJSON to Unreal local staging

The converter transforms supplied GeoJSON FeatureCollections into a local Unreal-coordinate staging JSON file.

- Input coordinates: WGS84 longitude, latitude, optional elevation in metres.
- Operator-supplied origin: longitude/latitude; never inferred.
- Projection: spherical azimuthal-equidistant local projection, appropriate only for a bounded city-scale area.
- Output: centimetres, X=east, Y=north, Z=up. Feature IDs and properties are retained.
- Missing elevation becomes zero; replace it with validated elevation data before final terrain/building placement.

Example (illustrative origin only; not an approved Damascus world origin):

\`\`\`bash
python3 Tools/World/ConvertGeoJSONToUnrealLocal.py input.geojson --origin-lon 36.30 --origin-lat 33.50 --output Intermediate/World/city.unreal-local.json
\`\`\`

The tool reports SHA-256 fingerprints for input and output. It is not an Unreal Editor importer, does not create meshes/Landscape/roads/buildings, and does not establish survey accuracy, legal rights, vertical datum, topology or tile seam quality. Regional-scale datasets require documented local tiles and seam validation.
