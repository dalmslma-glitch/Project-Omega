# PROJECT OMEGA — Uploaded Crew Character GLB Intake

Two character GLB files were uploaded at repository root:
- `tank-crewman.glb` — intended tank crew character source.
- `military-pilot.glb` — intended pilot character source.

The Unreal Editor 5.6 intake script is `Tools/Unreal/ImportOmegaCrewAssets.py`. Run it inside Unreal Editor with the Python Editor Script and Interchange plugins enabled. Intended destinations:
- `/Game/Characters/Crew/TankCrewman/`
- `/Game/Characters/Crew/MilitaryPilot/`

This script only requests Interchange source import. It does not prove that either file contains a skeletal mesh, compatible skeleton, animation clips, cockpit/tank seating pose, or production-ready materials. Inspect the imported object types and skeleton hierarchy in Unreal before assigning them to character Blueprints.

## Current status
- [x] Both source filenames mapped in the import script.
- [ ] Script executed in Unreal Editor 5.6.
- [ ] Skeletal mesh and skeleton types confirmed.
- [ ] Materials, scale, reference pose and rig inspected.
- [ ] Crew/pilot animation and seating poses configured.
- [ ] Integrated into vehicle gameplay and Android-tested.

GitHub source checks are not an Unreal import, compile, APK build, or device test.
