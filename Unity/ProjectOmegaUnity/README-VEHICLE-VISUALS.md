# Vehicle camera and visual animation

This extension adds presentation components only; it does not replace the Rigidbody-based vehicle physics.

## Vehicle visual animation
1. Add `VehicleVisualAnimator` to the vehicle root or a child.
2. Assign the Rigidbody-bearing vehicle root through its parent hierarchy.
3. For cars and trucks, add wheel mesh transforms to **Rolling Wheels**.
4. For tanks, assign the road-wheel meshes to **Rolling Wheels** and the left/right belt renderers to **Track Renderers**.
5. Set **Local Spin Axis** to match the imported model's wheel axle. Check the direction in Play Mode.
6. Track belt UV animation requires a material with a tiling texture using `_BaseMap` (URP) or `_MainTex` (Built-in). Materials are instantiated by Unity for this component and released when it is destroyed.

## Vehicle follow camera
1. Add `VehicleCameraRig` to the active camera.
2. Assign the vehicle root to **Target**.
3. Tune **Follow Offset** for the vehicle scale.
4. Connect a mobile look area to `SetLookInput(Vector2)`; send zero to `ClearLookInput()` when the touch ends.
5. Call `SetTarget` when the player enters a different vehicle.

## Important integration notes
- Wheel and track animation is visual only; the Rigidbody remains responsible for movement.
- Use a separate camera target transform if the vehicle pivot is not at a useful focus height.
- Test wheel spin axis and UV direction per imported model; asset coordinate systems differ.
- This code has been committed to the Unity foundation branch but has not yet been compiled or play-tested in Unity. No APK is claimed.
