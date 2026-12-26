# PROJECT OMEGA — London and Syria Real-World Locations

## Starter geographic index
`RealWorldRegionDefaults` provides entries for all 14 Syrian governorates:
Damascus, Rif Dimashq, Aleppo, Homs, Hama, Latakia, Tartus, Idlib, Raqqa, Deir ez-Zor, Al-Hasakah, Daraa, As-Suwayda and Quneitra.

It also provides a London starter index: Greater London, Westminster, City of London, Camden, Greenwich, Southwark, Tower Hamlets, Kensington and Chelsea, Hackney, and Hammersmith and Fulham.

`GeoCoordinateProjector` converts latitude/longitude coordinates into Unity world positions around a configurable origin. The coordinates in the starter index are approximate reference points for organizing map data, not surveyed boundaries.

## What "match the real place" requires
For each playable location, gather and validate:
- Administrative boundaries and settlement names.
- Road centerlines, junctions, bridges, tunnels and footpaths.
- Building footprints, heights and roof forms.
- Terrain elevation, rivers, lakes, coastlines and vegetation.
- Distinctive landmarks and public-space layouts.
- Street-level reference photography and region-specific architecture.

Use licensed/open geospatial sources such as OpenStreetMap for roads/building footprints and suitable elevation datasets, checking each dataset's attribution and license. For photorealistic appearance, replace procedural placeholders with authored or properly licensed 3D assets, PBR materials, lighting and interiors.

## Scope and honest status
This is a region index and coordinate projection foundation, not a complete 1:1 reconstruction. No full city map, every village, every road, building interior, or landmark has been imported yet. Build the world in streaming tiles and prioritize playable areas by mission. Confirm data coverage, licensing, coordinate projection, scale and visual accuracy before calling any location complete.
