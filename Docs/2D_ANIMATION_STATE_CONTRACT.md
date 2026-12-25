# PROJECT OMEGA — 2D Animation State Contract

**Scope:** Runtime-neutral state resolver for the future realistic 2D sprite pipeline.
**Implementation:** `UOmega2DAnimationStateComponent`.
**Status:** C++ foundation added; not yet attached to player/squad actors and not connected to sprite assets.

## Responsibilities

The component converts planar movement, facing input, stance and combat action into a stable pair:
- `EOmega2DAnimationState`: Idle, Walk, Run, Crouch, Prone, Aim, Fire, Reload, Hit or Dead.
- `EOmega2DFacing`: eight directions, with X as screen-right and Y as screen-up.

It deliberately has no Paper2D dependency. This keeps the state logic buildable against the project's existing Core/Engine modules and avoids enabling an unverified engine plugin.

## State priority

1. Dead
2. Hit
3. Reload
4. Fire
5. Aim
6. Prone
7. Crouch
8. Idle / Walk / Run, selected by planar speed

Action states override locomotion. Stance overrides ordinary locomotion. The caller is responsible for clearing temporary combat actions (for example, changing Hit back to None after its reaction duration).

## Intended integration

A future 2D character or presentation adapter should:
1. Feed planar velocity through `SetPlanarVelocity`.
2. Feed aim/facing direction through `SetFacingVector`.
3. Set stance through `SetStance`.
4. Set combat action through `SetCombatAction`.
5. Read `GetAnimationState` and `GetFacingDirection` to select a directional sprite/flipbook.

Do not attach this component to the production player or squad classes until the chosen 2D camera plane, collision model and movement adapter are implemented together.

## Direction mapping

| Facing | Vector region |
|---|---|
| East | right |
| NorthEast | up-right |
| North | up |
| NorthWest | up-left |
| West | left |
| SouthWest | down-left |
| South | down |
| SouthEast | down-right |

## Validation still required

- Unreal Engine 5.6 compile and reflection/UHT validation.
- Unit or automation coverage for state priority, speed thresholds and all eight facing octants.
- Hookup to actual directional sprite sheets/flipbooks.
- Frame alignment, animation timing and Android performance checks.

**Important:** This component does not create artwork, animate a character by itself, convert the existing 3D player/squad actors, or prove an Android build. It is a small isolated foundation for the next integration phase.
