# AI-driven squad locomotion and formation movement

The squad AI now selects a character movement speed mode from its order and distance to its leader/formation slot.

## Runtime behavior

- Follow: soldiers walk while correcting small formation gaps and switch to run when the slot distance exceeds 2.6 times the configured follow distance.
- Regroup: soldiers run when farther than twice the regroup radius, then return to walking as they approach.
- Hold Position: movement is stopped and run mode is cleared.
- When a soldier is inside the follow distance, path movement is stopped to prevent unnecessary path requests and formation oscillation.

## Animation Blueprint integration

The character exposes:
- `IsSquadRunMode` — bool for walk/run blend selection or state transitions.
- `GetSquadPlanarSpeed` — horizontal velocity magnitude for locomotion blend spaces.
- `SquadWalkSpeed` and `SquadRunSpeed` — per-character tuning values.

In the Animation Blueprint, read these values from the owning `AOmegaSquadCharacter`. Use planar speed for the locomotion blend space and the run-mode flag as an intent signal; retain velocity-based blending so animation follows actual movement rather than AI intent alone.

## Required editor validation

Test Follow, Regroup, Hold Position, player turns, narrow corridors, navmesh edges, slopes, and several soldiers moving together. Confirm that each soldier uses an animation blueprint compatible with its body skeleton and that walk/run transitions do not slide or pop.

This change wires AI movement intent to character speed and exposes animation parameters. It does not create animation sequences or an Animation Blueprint and has not been compiled or tested in Unreal Engine 5.6 or on Android.
