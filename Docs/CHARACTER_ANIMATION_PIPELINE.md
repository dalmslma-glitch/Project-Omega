# Character Mesh and Animation Integration

## Source-side animation foundation

`UOmegaCharacterAnimInstance` is now included in the C++ module. It publishes movement variables for an Animation Blueprint:

- `GroundSpeed` and `Direction` for idle/walk/run blend spaces.
- `bIsInAir` for jump/fall/land states.
- `bIsCrouched` for crouch locomotion.
- `bIsAccelerating` for start/stop transitions.

## Unreal Editor asset work still required

1. Import a licensed humanoid skeletal mesh with a compatible skeleton and proper LODs.
2. Import the matching locomotion, jump, crouch, turn-in-place, and weapon-ready animation set.
3. Create an Animation Blueprint derived from `UOmegaCharacterAnimInstance`.
4. Build a locomotion state machine and blend spaces using the exposed variables.
5. Assign the skeletal mesh and Animation Blueprint to the player and NPC Blueprint classes.
6. Test retargeting, root motion policy, foot placement, weapon sockets, facial rig, and Android animation budget.

No final 3D character mesh, face, rig, or animation asset is included by this code change. Those are binary Unreal assets that must be imported and validated in Unreal Editor; this source foundation does not pretend to replace them.
