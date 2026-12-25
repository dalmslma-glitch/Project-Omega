# PROJECT OMEGA — Direct Top-Down 2D Camera Contract

## Approved view
The approved gameplay camera is **directly overhead**, looking vertically down onto the XY gameplay plane. This supersedes the earlier proposed angled/isometric view. The game art remains realistic 2D sprites, not 3D character or vehicle meshes.

## Runtime foundation
`UOmega2DTopDownCameraComponent` is an optional camera adapter:
- Creates an orthographic camera at a configurable height above its owning actor.
- Points the camera vertically down (pitch -90 degrees).
- Uses configurable orthographic world width for framing.
- Activates only when explicitly requested and when the owning pawn has a PlayerController.
- Does not modify the existing third-person/first-person cameras or attach itself to the production player automatically.

## Required 2D world convention
- Gameplay movement plane: world XY.
- Height/depth: world Z.
- Camera direction: world -Z.
- Sprite artwork should be authored for an overhead view, with directional variants/frames suitable for top-down visibility.
- Movement input, aim vector, facing, projectile traces, hit tests and squad formations must all use the same XY plane.
- Sprite sorting must use a consistent depth policy; do not rely on arbitrary mesh depth.

## Integration gates
1. Add the component to a dedicated 2D pawn, not the legacy 3D player.
2. Verify camera activation and view-target behavior in Unreal 5.6.
3. Implement XY movement and collision with appropriate overhead collision shapes.
4. Validate touch joystick and aiming vectors against the screen axes.
5. Connect directional sprite sheets and test frame pivots/sorting.
6. Test squad following, vehicle occupancy/presentation, interaction traces and Android performance.

## Explicit non-claims
This is a camera foundation, not a completed game conversion. No existing 3D camera or gameplay actor was replaced. No sprite artwork was created or connected. Unreal compilation, in-editor camera validation, Android packaging and device testing remain outstanding.
