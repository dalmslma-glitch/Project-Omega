# PROJECT OMEGA — Infantry Soldier GLB Intake

## Verified repository intake

The asset branch `feature/omega-infantry-soldier-asset` contains the uploaded binary:

- `infantry-soldier.glb`
- GitHub-reported size: 1,522,552 bytes (~1.45 MiB)
- Repository location: repository root (not yet under `Content/Characters/Soldier`)

The file is present in GitHub. This check does not validate its mesh, skeleton, materials, animation clips, license metadata, or successful Unreal import.

## Intended Unreal destination

After import and review in Unreal Engine 5.6, organize the generated Unreal assets under:

`/Game/Characters/Soldier/Infantry/`

Keep the original source file in the repository's source-asset area until the import has been verified. Do not rename or move the binary as part of this documentation change.

## Import and validation checklist

1. Open the project in Unreal Engine 5.6 on a workstation with the editor installed.
2. Confirm an appropriate glTF/GLB Interchange importer is enabled for the project/editor version.
3. Import `infantry-soldier.glb` into a temporary review folder first.
4. Inspect the skeletal mesh, skeleton hierarchy, materials, textures, scale, orientation, and any animation clips.
5. Confirm the skeleton is suitable for the project's locomotion animation instance; retarget animations if the skeleton differs.
6. Only after review, move/organize the generated Unreal assets into `/Game/Characters/Soldier/Infantry/`.
7. Assign the skeletal mesh and animation blueprint to the player character in a real Unreal editor session.
8. Run PIE checks for idle, walk, sprint, jump, crouch, aim, and direction changes.
9. Package and test on an Android ARM64 device before claiming the character is integrated.

## Current status

- [x] GLB binary is present in the GitHub asset branch.
- [ ] Binary contents and license metadata independently validated.
- [ ] Imported into Unreal Engine 5.6.
- [ ] Skeletal mesh and skeleton reviewed.
- [ ] Animation blueprint/retargeting configured.
- [ ] Player character visibly uses the imported soldier.
- [ ] Android package built and device-tested.

**Important:** A GitHub upload is not an Unreal import, runtime integration, successful build, or device test. No such success is claimed by this intake record.
