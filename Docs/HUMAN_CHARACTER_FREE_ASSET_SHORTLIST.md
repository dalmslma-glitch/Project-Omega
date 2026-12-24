# Human Character Asset Acquisition — Free-First Shortlist

A listing is not integrated until its files are downloaded, its license is retained, it imports into Unreal, and it passes visual and animation review.

## Candidate shortlist

| Candidate | Observed listing facts | License / cost notes | Intended use |
|---|---|---|---|
| Male Soldier 01 — models.codelove.in | GLB, 15,387 triangles, 80-bone biped, 10 PBR textures at 1024 px, 10 animation clips, 1.9 MB | Listing states MIT; retain the embedded license | First technical import candidate; mid-poly, not a PUBG-level hero face |
| American Soldier Rigged — Sketchfab | FBX, 9.7k triangles, rigged, textured, Mixamo-compatible | CC BY; preserve creator attribution | Secondary prototype candidate |
| Female Soldier Warrior — Sketchfab | FBX, 12.5k triangles, rigged, basic materials | CC BY; preserve attribution | Optional squad prototype |
| Poly Molly Soldier | FBX/GLB, 3,816 triangles, 25-bone rig, multiple animations | Poly Molly Free License; verify current terms | Stylized placeholder only |
| Fab Soldier (Epic Skeleton) | Listing describes 75,408 triangles, Epic Skeleton retargeting, 2K/4K PBR textures | Check current price and license; do not assume free | Higher-fidelity candidate if entitlement is confirmed |

## Links
- Male Soldier 01: https://models.codelove.in/models/military-male-01/
- American Soldier Rigged: https://sketchfab.com/3d-models/american-soldier-rigged-5b1967e7f83547be8a1c3ae656ab1ad4
- Female Soldier Warrior: https://sketchfab.com/3d-models/free-military-soldier-female-warrior-rigged-ba5ad50a7a2f457a8b5ed7a84328027f
- Poly Molly Soldier: https://polymolly.dev/characters/soldier
- Fab Soldier: https://www.fab.com/listings/e83302e1-c963-4c2b-a60d-72c776ee89dc

## Unreal Engine 5.6 import path

1. Put the downloaded model at `AssetsSource/HumanSquad/Soldier.glb`. Keep the creator's LICENSE/ATTRIBUTION file in `AssetsSource/HumanSquad/`.
2. Run `Tools/Unreal/ImportHumanSquadAssets.py` inside Unreal Editor with the Python Editor Script Plugin enabled. The script prefers Soldier.glb and falls back to Soldier.fbx.
3. GLB/GLTF tasks are passed to Unreal's format-detected Interchange pipeline without FBX-specific options. FBX uses the existing FBX options. Unreal 5.6's Interchange GLTF pipeline supports skeletal-mesh translation; actual results still depend on the source rig and import pipeline settings.
4. Optional separate animation files may be placed in `AssetsSource/HumanSquad/Animations/` as GLB, GLTF, or FBX. GLB/GLTF clips use the default Interchange pipeline; FBX clips use the FBX importer. Confirm skeleton compatibility in the Editor.
5. Inspect the returned Skeletal Mesh, Skeleton, materials, textures, scale, and any animation sequences in Content Browser. Do not treat a successful import-task return as proof that every clip or material imported correctly.
6. Run `Tools/Unreal/AuditHumanCharacterAssets.py` and `Tools/Unreal/AuditSquadAnimationProfiles.py`; then manually test animation transitions, physics, and Android performance.

## Phone-only upload steps

After the code change is merged, open the repository on GitHub in your phone browser, switch to the target branch, and use **Add file → Upload files**. Upload `Military_Male_01 (1).glb` into `AssetsSource/HumanSquad/` and rename it to `Soldier.glb` if GitHub's upload screen allows it. Upload the original license file beside it. If the folder does not exist yet, GitHub's upload path can create it when a file is committed there.

## Acceptance gates and quality limits

- The commander needs a close-up face with facial rig/blendshapes, realistic skin shading, hair, and a unique identity. The user's personal face image is not currently present in the repository; retain a replaceable commander identity slot until the image is supplied through an available route.
- Squad members need distinct heads, body proportions, uniforms, modular equipment, and readable silhouettes.
- 15k triangles and 1K textures are a prototype baseline, not PUBG-level visual fidelity. Do not label this asset production-ready from its listing alone.
- Create separate appearance data for the commander and squad identities; do not reuse one face for everyone.
- Build Android texture/LOD variants and profile on a real device before approval.

## Current status

The importer and instructions are prepared for GLB support. The model file itself has not been committed to the repository, imported in Unreal, or tested in-game. No APK or Unreal build is claimed by this change.
