# PROJECT OMEGA — Top-Down Playable Pawn Foundation

## Added class
`AOmegaTopDown2DPawn` is an isolated pawn for the approved direct overhead 2D mode.

### Current capabilities
- XY-plane movement using Unreal's `UFloatingPawnMovement`.
- Spherical query/physics collision root suitable as an initial placeholder collision volume.
- Configurable movement speed.
- Existing 2D animation-state component receives planar velocity and movement facing.
- Aim direction can update the eight-way facing state.
- Uses the optional orthographic top-down camera adapter when possessed.

### Deliberate boundaries
- Does not replace `AProjectOmegaCharacter` or change the current game mode/default pawn.
- Does not yet connect combat, weapons, interaction traces, squad orders, vehicles, health/death flow or mobile HUD.
- Does not contain a visible sprite because no approved production top-down sprite sheet/flipbook is in the repository.
- The sphere is a temporary collision primitive, not final artwork.
- Touch movement is exposed as a callable method; the existing mobile HUD has not been rewired to this pawn.

## Integration and validation
Before making this the default player:
1. Compile with Unreal Engine 5.6 and run UHT.
2. Create a test map and place/possess this pawn.
3. Verify orthographic camera activation after possession.
4. Verify movement is confined to XY and collision does not drift vertically.
5. Add directional overhead sprite artwork and connect flipbook/frame selection.
6. Port combat, aim traces, health, squad and vehicle interactions with explicit XY-plane tests.
7. Rebuild the mobile HUD for dual-stick movement/aim and validate on Android.

No Unreal compile, editor test, Android package or physical-device test is claimed by this change.


## Mobile dual-touch input update
The existing mobile HUD now detects the dedicated top-down pawn and routes two independent touch pointers:
- Left screen zone: virtual movement stick, normalized and clamped to unit length.
- Right screen zone: aim-direction stick, updating the pawn's eight-way facing state.
- Releasing the movement pointer sends a zero movement input.
- Existing third-person character and aircraft touch-look paths remain as fallback paths.

This is input plumbing only. The current fire/reload/action buttons still target the legacy character and have not been ported to the 2D pawn. The HUD's existing status panels still do not display the 2D pawn's health/ammo state. Multi-touch behavior, touch ownership around overlapping action buttons, and real-device ergonomics must be validated in Unreal on Android before release.
