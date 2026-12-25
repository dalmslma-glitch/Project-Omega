# Top-Down Sprite Presenter — Setup and Asset Contract

## Runtime behavior
`UOmega2DSpritePresentationComponent` creates a non-colliding XY plane visual attached to its owning actor. It reads `UOmega2DAnimationStateComponent` and selects a sequence by exact animation state and eight-way facing. It advances texture frames using each sequence's frame rate and loop setting.

The component uses only Core/Engine APIs and does not add a Paper2D module dependency. This is an initial texture-frame presenter, not a Paper2D flipbook importer.

## Required material
Create a material suitable for a flat XY plane:
- Blend mode: Masked or Translucent.
- Shading model: Unlit.
- Texture parameter name: `SpriteTexture`.
- Connect texture RGB to Emissive Color.
- For masked materials, connect texture alpha to Opacity Mask; for translucent materials, connect alpha to Opacity.
- Disable two-sided culling only if the plane's visible side requires it after testing.

Assign this material to `SpriteMaterial`. Assign the engine plane mesh or a project-owned plane to `SpritePlaneMesh`.

## Sequence configuration
For every `FOmega2DSpriteSequence`, configure:
- State: Idle, Walk, Run, Crouch, Prone, Aim, Fire, Reload, Hit or Dead.
- Facing: East, NorthEast, North, NorthWest, West, SouthWest, South or SouthEast.
- Frames: ordered texture assets with matching dimensions and transparent alpha.
- FramesPerSecond: appropriate to the action.
- bLoop: true for cyclic movement/idle; false for one-shot actions such as reload, hit or death where appropriate.

Create separate entries for every required state/facing pair. Missing pairs are hidden rather than incorrectly displaying another direction.

## Current limitations / validation
- This component is a first runtime integration layer. It has not been compiled against the project's exact Unreal 5.6 installation.
- Texture soft references currently load synchronously when a frame is applied; production atlases/streaming and async loading should replace per-frame loads before large-scale use.
- A material and real sprite texture frames must be authored and assigned in Unreal Editor. No finished production sprites are included by this code change.
- Validate plane orientation, texture alpha, sprite scale, Z-fighting, frame pacing and Android memory on a real device before release.
