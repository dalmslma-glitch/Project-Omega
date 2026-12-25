# PROJECT OMEGA — 3D Soldier Asset Intake

## Selected prototype candidate

**Infantry Soldier** by vinish.dev  
Source: https://vinish.dev/free-3d-models/soldiers  
Download page: https://vinish-models.pages.dev/

- GLB, approximately 1.5 MB; 17,460 triangles.
- Skinned humanoid mesh with a 17-bone skeleton.
- Included clips: Idle, Walk, Run.
- CC BY 4.0; commercial use and modification are allowed with attribution.
- Required credit: "Infantry Soldier" by vinish.dev (https://vinish.dev/free-3d-models/), CC BY 4.0.
- The pack has no weapons; weapon meshes and hand sockets must be added separately.

## Important quality note

This is a lightweight, rigged **prototype character** to validate the import and locomotion pipeline. It is not a PUBG-quality final hero model. The final production soldier still needs a higher-detail body/face, tactical equipment, proper weapon grip, a production skeleton, and additional animation clips (aim, fire, reload, jump, crouch, prone, hit reactions).

## Import gate

The binary GLB must be downloaded and imported through Unreal Engine 5.6 Content Browser. It is not committed here because the GitHub file editor cannot import or validate Unreal binary assets. After import:

1. Confirm the asset is a Skeletal Mesh (not a static mesh).
2. Confirm the skeleton and Idle/Walk/Run animation sequences are present.
3. Assign `UOmegaSoldierAnimInstance` as the animation data source or use it as the parent class for an Animation Blueprint.
4. Build a locomotion state machine using Idle/Walk/Run, Direction, bIsInAir and bIsCrouched.
5. Assign the imported Skeletal Mesh to the player character mesh in a project Blueprint/default asset.
6. Test movement, turning, sprint, crouch and camera clipping in PIE and on Android.

## Current repository status

The source animation data bridge is provided in:
- `Source/ProjectOmega/OmegaSoldierAnimInstance.h`
- `Source/ProjectOmega/OmegaSoldierAnimInstance.cpp`

No soldier mesh, skeleton, Animation Blueprint, or imported animation asset is included in this change. No Unreal compile, asset import, Android package, or device test is claimed.
