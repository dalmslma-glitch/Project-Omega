# Squad spacing and crowd avoidance

## Shared formation spacing

`AOmegaSquadManager` exposes three shared spacing values:

- `SquadLateralSpacing`: left/right separation used by Wedge and Echelon formations.
- `SquadDepthSpacing`: front-to-back separation used by Wedge, Column, and Echelon formations.
- `SquadLineSpacing`: lateral separation used by Line formation.

The manager applies these values to each controller during registration. At runtime, call `SetFormationSpacingForSquad(Lateral, Depth, Line)` to update the complete squad together. Values are clamped to conservative minimums to reduce overlapping target points.

## Character crowd avoidance

Squad characters enable Unreal Character Movement's RVO avoidance by default. Each character exposes:

- `bEnableSquadRVOAvoidance`
- `SquadAvoidanceRadius` (default 420 cm)
- `SquadAvoidanceWeight` (default 0.8)

These settings are applied after component initialization so Blueprint defaults are respected. `SetSquadAvoidanceEnabled(bool)` toggles RVO at runtime.

RVO is local steering assistance, not a replacement for navigation. The level still needs a valid NavMesh and the project's navigation avoidance manager configuration. It does not guarantee perfect formation geometry in narrow passages, prevent every collision with world props, or provide tactical path planning.

## Validation checklist

1. Compile in Unreal Engine 5.6.
2. Place at least four squad characters and one manager in a NavMesh-covered test area.
3. Test Wedge, Column, Line, and both Echelon formations.
4. Move the leader through open space, around corners, and through a narrow doorway.
5. Compare RVO enabled and disabled; inspect oscillation, crowd bunching, and path-following stability.
6. Tune avoidance radius and formation spacing for the actual capsule sizes and animation root motion.
7. Profile on target Android hardware; RVO and frequent path requests must be checked under mobile CPU budgets.

This change adds configurable movement behavior and APIs. It has not been compiled or tested in Unreal or on Android in this environment.
