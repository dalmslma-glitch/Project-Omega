# PROJECT OMEGA — Isometric 2D View Foundation

**Approved view:** fixed, angled top-down / isometric presentation for the realistic 2D game.
**Implementation:** `UOmega2DIsometricViewComponent`.
**Status:** isolated C++ adapter added; not attached to the production player and not yet tested in Unreal.

## Defaults

- Camera pitch: 55 degrees downward.
- Camera yaw: -45 degrees.
- Spring-arm length: 1400 Unreal units.
- Orthographic width: 2400 Unreal units.
- Optional camera lag.
- Screen-relative forward/right input is rotated by view yaw and projected onto the ground plane.

The component accepts an existing camera boom and camera, configures them as an orthographic isometric view, and exposes a helper to map touch/keyboard input into ground-plane movement. It deliberately does not take over the existing third-person/first-person camera or alter player input.

## Integration sequence

1. Verify the component compiles with Unreal Engine 5.6.
2. Create a dedicated 2D player/presentation class or controlled opt-in mode.
3. Connect screen-relative input to the ground movement helper.
4. Connect the 2D animation state component to the movement/facing values.
5. Add actual directional sprite artwork and verify sprite scale, depth ordering, collision and occlusion.
6. Validate touch controls and performance on a physical Android device.

## Not included / not claimed

- No Paper2D plugin dependency is introduced.
- No production player or vehicle camera is replaced.
- No sprite sheets, flipbooks or animated artwork are included.
- No Unreal compile, editor test, Android package or device test has been performed.
