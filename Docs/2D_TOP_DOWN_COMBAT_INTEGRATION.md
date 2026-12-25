# Top-down pawn combat and health integration

The dedicated overhead pawn now owns the existing reusable combat and health components.

- Reuses the project's fictional rifle, sidearm and precision-weapon definitions, magazine/reserve ammo, fire cadence, reload timer, damage application and optional fire-sound hook.
- Supplies a planar XY firing-direction override. The overhead camera looks along Z, so shots must not trace down into the floor.
- The mobile HUD binds health and ammunition panels to either the legacy character or the top-down pawn.
- FIRE starts automatic fire while pressed and stops on release or HUD teardown.
- AIM updates the combat animation state; the right-side touch aim stick supplies the actual direction.
- RELOAD uses the shared timed reload. The reload animation state clears when the ammo delegate reports completion.

## Remaining integration
No weapon sprite, muzzle flash, projectile/tracer visuals, hit-reaction sprite, sound asset or animation flipbook is supplied by this code. The existing visibility-channel trace and enemy collision profiles must be validated in Unreal. The top-down pawn is not the default player yet. No Unreal compile or Android test is claimed.
