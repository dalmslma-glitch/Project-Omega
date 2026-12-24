# Human Character Asset Acquisition — Free-First Shortlist

This document separates genuinely free starter assets from quality targets. A listing is not treated as integrated until its files are downloaded, its license is retained, it imports into Unreal, and it passes visual/animation review.

## Candidate shortlist

| Candidate | Observed listing facts | License / cost notes | Intended use |
|---|---|---|---|
| Male Soldier 01 — models.codelove.in | GLB, 15,387 triangles, 80-bone biped, 10 PBR textures at 1024 px, 10 animation clips, 1.9 MB | Listing states MIT; retain the embedded license | Best first technical import candidate; mid-poly, not a PUBG-level hero face |
| American Soldier Rigged — Sketchfab | FBX, 9.7k triangles, rigged, described as textured and Mixamo-compatible | CC BY; verify creator attribution text and downloadable files before shipping | Secondary prototype candidate; inspect actual texture resolution and rig before approval |
| Female Soldier Warrior — Sketchfab | FBX, 12.5k triangles, rigged, basic materials | CC BY; preserve creator attribution | Optional squad prototype only; listing calls it a game-ready low-poly model |
| Poly Molly Soldier | FBX/GLB, 3,816 triangles, 25-bone Mixamo-named rig, multiple animations | Poly Molly Free License; commercial use, no credit according to listing | Placeholder/prototype only; explicitly stylized low-poly |
| Fab Soldier (Epic Skeleton) | Listing describes 75,408 triangles, Epic Skeleton retargeting, 2K/4K PBR textures | Price and exact license must be checked on Fab before use; do not assume free | Higher-fidelity candidate if a free entitlement is confirmed |

## Links
- Male Soldier 01: https://models.codelove.in/models/military-male-01/
- American Soldier Rigged: https://sketchfab.com/3d-models/american-soldier-rigged-5b1967e7f83547be8a1c3ae656ab1ad4
- Female Soldier Warrior: https://sketchfab.com/3d-models/free-military-soldier-female-warrior-rigged-ba5ad50a7a2f457a8b5ed7a84328027f
- Poly Molly Soldier: https://polymolly.dev/characters/soldier
- Fab Soldier: https://www.fab.com/listings/e83302e1-c963-4c2b-a60d-72c776ee89dc

## Import and acceptance gates
1. Download only from the creator's original listing and retain its license/attribution file.
2. Convert GLB to FBX through Blender only if the Unreal import path requires it; preserve skeleton, materials, texture maps, and scale.
3. Place the main rigged FBX at `AssetsSource/HumanSquad/Soldier.fbx`, animation FBXs in `AssetsSource/HumanSquad/Animations/`, and the creator's `LICENSE`, `ATTRIBUTION`, or `CREDITS` record beside the source FBX. Run `Tools/Unreal/ImportHumanSquadAssets.py` inside Unreal Editor with the Python Editor Script Plugin enabled. The importer places the mesh under `/Game/Characters/HumanSquad` and clips under its `Animations` subfolder; it does not retarget clips or create an AnimBP.
4. Retarget the required locomotion and interaction animation set; verify face/head compatibility and neck seam.
4. Run `Tools/Unreal/AuditHumanCharacterAssets.py` and `Tools/Unreal/AuditSquadAnimationProfiles.py`. Resolve structural warnings, then manually verify skeleton compatibility, scale, materials, physics asset, facial rig, animation retargeting, and in-game transitions.\n5. Create separate appearance Data Assets for commander and each squad identity. Do not reuse one face across the whole squad.
6. Build Android texture/LOD variants and profile on a real device before calling the asset production-ready.

## Quality bar
- The commander needs a close-up face with facial rig or blendshapes, realistic skin shading, hair, and unique identity.
- Squad members need distinct heads, body proportions, uniforms, modular equipment, and readable silhouettes.
- A low triangle count or a listing labelled “realistic” is not proof of visual quality. Review the actual downloaded model in Unreal at gameplay and close-up camera distances.
- No candidate above has been downloaded or imported by this change. No character is yet certified at PUBG-level visual fidelity.
