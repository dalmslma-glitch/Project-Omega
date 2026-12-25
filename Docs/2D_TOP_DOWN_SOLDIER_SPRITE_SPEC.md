# PROJECT OMEGA — Direct Top-Down Soldier Sprite Specification

**Camera:** strict vertical top-down, orthographic, looking down the Z axis onto the XY gameplay plane.
**Runtime target:** Unreal Engine 5.6, Android ARM64.
**Visual target:** photorealistic military 2D art; no 3D character models, cartoon styling or isometric perspective.

## 1. Direction set
Every soldier animation must support eight facings in a stable order:
1. East
2. North-East
3. North
4. North-West
5. West
6. South-West
7. South
8. South-East

The direction must describe the soldier's body and weapon aim consistently. Do not rotate a single top-down image at runtime to fake all directions; equipment, limbs, rifle and silhouette must be authored correctly for each direction.

## 2. Required animation families
Create separate sequences for:
- Idle
- Walk
- Run
- Crouch idle and crouch walk
- Prone idle and prone crawl
- Aim idle
- Fire
- Reload
- Hit reaction
- Death/fall

Each family must have all eight directions where the action needs directional readability. Keep frame count and timing appropriate to the motion; do not duplicate a still frame and call it an animation.

## 3. Atlas and frame rules
- Transparent alpha background; no black/grey matte, checkerboard baked into pixels, scenery, text, labels, UI or drop shadows.
- One exact cell size per atlas. Uniform padding/gutters; no cell overlap.
- Full silhouette inside every cell with safe transparent margins.
- Identical camera height, scale, lighting, color grade and soldier proportions across directions and frames.
- Stable ground/contact pivot at the visual center of the feet/body footprint; record pivot metadata.
- Use lossless source images. Generate high-resolution source art where useful, then build measured Android runtime atlases rather than forcing every frame to 4K.
- Export metadata with atlas dimensions, cell dimensions, frame order, frame rate, pivot and animation names.

## 4. Integration contract
- UOmega2DAnimationStateComponent remains the authoritative gameplay state/facing source.
- A dedicated sprite presentation component maps (EOmega2DAnimationState, EOmega2DFacing) to the correct animation sequence.
- Movement and combat logic must not depend on the artwork implementation.
- Fire, reload, hit and death actions take priority over locomotion; death is terminal until a respawn/reset path is explicitly implemented.
- The 2D soldier renderer must be separate from the legacy 3D AProjectOmegaCharacter.

## 5. Quality gates
Reject an atlas if:
- It uses an oblique/isometric camera or mixes camera angles.
- Cells are not uniform or silhouettes are clipped.
- Equipment, rifle direction, lighting or body scale jumps between adjacent frames.
- Background is opaque or includes a matte that will create a visible rectangle in game.
- A still image is represented as a multi-frame animation without actual motion.

## 6. Current implementation boundary
The repository has an isolated top-down pawn, orthographic camera foundation, animation-state component and mobile combat/health hooks. It does not yet have a production sprite renderer, approved sprite atlas imported into Unreal, animation flipbooks, or a configured Paper2D dependency. Paper2D availability must be checked in the actual UE 5.6 packaging environment before enabling the plugin or adding its module dependency. No Unreal compile or Android package is claimed by this specification.
