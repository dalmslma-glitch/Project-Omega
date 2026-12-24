# Human Squad Asset Import

## Selected starter sources

- Poly Molly Soldier: https://polymolly.dev/characters/soldier
  - Free under the publisher's Free License; the page lists FBX/GLB, a 25-bone humanoid rig, and basic locomotion clips. Its visual style is low-poly, so use it as a functional prototype, not the final photorealistic hero cast.
- Fab Heavy Soldier: https://www.fab.com/listings/ba4b0d87-5931-4da3-92f6-878b4ea5663c
  - Free FBX skeletal mesh with 2K textures, but the listing reports no LODs. Review the Fab license and optimize it before Android use.

## Import procedure

1. Download one character asset from its publisher and check the license.
2. Copy the main character FBX to `AssetsSource/HumanSquad/Soldier.fbx` under the Unreal project directory.
3. Put optional animation FBX files in `AssetsSource/HumanSquad/Animations/`. Animations must use the same rig/skeleton as the character or be retargeted separately.
4. Enable the Unreal Editor Python Script Plugin.
5. Open the project in Unreal Editor and run `Tools/Unreal/ImportHumanSquadAssets.py` from the Python console or an Editor Utility workflow.
6. Review the imported skeleton, materials, texture compression, scale, collision/physics asset, and animation clips. Then create the Animation Blueprint and assign the mesh/AnimBP to a Blueprint child of `AOmegaSquadCharacter`.

## Important limits

The script is an editor-side importer; it does not download assets, bypass publisher sign-in, or automatically create a polished Animation Blueprint. The repository currently contains no imported humanoid skeletal mesh or character animation .uassets. The project has not been opened or built in Unreal Editor in this environment, so import success and Android performance remain unverified. The Poly Molly model is intentionally low-poly; a high-detail production character still needs a suitable licensed asset.
