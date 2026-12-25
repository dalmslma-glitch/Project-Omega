# PROJECT OMEGA — 2D Runtime Migration Roadmap

**Baseline:** Unreal Engine 5.6, Android ARM64, offline single-player.
**Approved art direction:** photorealistic 2D sprites, layered artwork and flipbooks; no production 3D character/vehicle meshes.
**Status:** Architecture audit and staged migration plan. No runtime conversion is claimed by this document.

## 1. Existing architecture audit

The current source is still a 3D Unreal gameplay implementation:
- `AProjectOmegaCharacter : ACharacter` owns third/first-person cameras, 3D movement, combat touch input and interaction traces.
- `AOmegaSquadCharacter : ACharacter` and squad AI controllers rely on Character movement/navigation and 3D collision.
- `AOmegaArcadeVehiclePawn : APawn` owns a 3D collision root, static-mesh visual, spring-arm/camera, scene-component seats, pivots and vehicle movement.
- Air vehicle pawns and world presentation actors also use Pawn/Actor and 3D scene components.
- `OmegaMobileHUDWidget` already handles touch UI and can be retained/adapted rather than discarded.
- The project currently declares only Core, CoreUObject, Engine, InputCore, AIModule, NavigationSystem and UMG dependencies. Paper2D is not currently listed in Build.cs, and the project descriptor does not enable a Paper2D plugin.

This means changing a few mesh references is not a real 2D conversion. Character movement, navigation, collision, camera, weapon aiming, squad orders and vehicle interactions need a coordinated presentation-layer migration.

## 2. Recommended target architecture

Use a strict direct top-down view (camera looking vertically down the Z axis) over the world XY gameplay plane, with an orthographic camera. This is the user's confirmed camera decision and supersedes earlier oblique/isometric suggestions. Keep simulation coordinates separate from sprite presentation.

- Rendering: Paper2D sprites and flipbooks (or a custom sprite renderer if Paper2D is unavailable in the target UE 5.6 installation). The repository currently has no Paper2D module dependency and does not enable the plugin; verify the actual UE 5.6 installation before selecting/enabling the runtime.
- Character visuals: directional sprite sets with consistent camera angle, frame size, pivot and lighting. Separate animation states for idle, walk, run, crouch, prone, aim, fire, reload, hit and fall.
- Vehicle visuals: layered sprites for hull, turret, barrel, wheels/tracks, doors and ramps. Animate pivots or swap flipbook sequences; do not use a single static image to simulate all motion.
- Simulation: retain health, ammo, damage, mission, save, dialogue and squad-order logic where they are presentation-independent.
- Movement and collision: introduce 2D movement/collision adapters and explicit plane constraints. Replace navigation-dependent behaviors only after verifying 2D navigation/pathing behavior in the target engine.
- Camera: one gameplay camera appropriate to the chosen 2D plane; remove first-person/third-person switching from the 2D mode rather than leaving inaccessible camera code active.
- Touch: retain the existing HUD concept, then adapt movement joystick, aim direction, fire, reload, stance and squad-order inputs to the 2D plane.

## 3. Migration phases

### Phase A — Engine capability gate
1. Confirm Paper2D plugin availability in the actual Unreal 5.6 installation used for packaging.
2. Enable the plugin and add the Paper2D module only after that engine check.
3. Create a tiny test map with one sprite, one flipbook, one orthographic camera and touch input.
4. Verify Android ARM64 packaging and rendering before migrating production classes.

### Phase B — Character vertical slice
1. Add a new 2D soldier presentation component/actor without deleting the existing 3D class.
2. Produce and validate a strict top-down eight-direction sprite set. Each animation state must have consistent cell dimensions, pivot, camera angle, scale and lighting.
3. Add a sprite animation profile asset with directional idle/walk/run/crouch/prone/aim/fire/reload/hit/death flipbook references.
4. Connect UOmega2DAnimationStateComponent to the sprite renderer and select the correct state/facing sequence.
5. Validate pivot alignment, frame timing, facing direction, hitbox dimensions and Android texture memory.
6. Only after this works, adapt player and squad character controllers.

### Phase C — Combat and squad
1. Replace 3D camera traces with 2D screen-to-world aiming and 2D hit tests.
2. Preserve health/ammo/damage systems where possible.
3. Adapt squad follow/hold/regroup/formation/cover/overwatch to 2D navigation or a tested grid/path solution.
4. Test friendly separation, cover selection, line of sight and collision in a representative map.

### Phase D — Vehicle vertical slice
1. Add a 2D vehicle actor/presentation component; do not retrofit 3D static-mesh pivots blindly.
2. Build a tank from layered hull, track, turret and barrel sprites.
3. Add vehicle movement, turret rotation, barrel elevation, crew and passenger interaction in the 2D plane.
4. Follow with truck doors/cargo bed and APC ramp as layered sprite animations.
5. Confirm boarding/disembarking and squad seating remain reliable.

### Phase E — World, missions and release
1. Convert one representative battlefield map to layered 2D environment art with parallax.
2. Add optimized effect flipbooks for dust, smoke, fire and explosions.
3. Verify mission triggers, pickups, dialogue and offline saves.
4. Profile on a physical Android device for frame pacing, texture memory, thermal behavior and input latency.
5. Package and test an APK only after Unreal compile and device QA succeed.

## 4. Asset conventions

- Source artwork: `AssetsSource/2D/Characters`, `AssetsSource/2D/Vehicles`, `AssetsSource/2D/Environments`, `AssetsSource/2D/Effects`.
- Record author, source URL, exact license, attribution and modification for every external asset.
- Use 4K source art for hero/background compositions when appropriate; preserve aspect ratio and never upscale low-resolution art to claim 4K.
- Export mobile atlases at measured practical sizes, with transparent backgrounds, consistent frame dimensions, pivot metadata and frame rates.
- Keep source files separate from runtime atlases. Avoid enormous uncompressed 4K flipbooks for every animation state.

## 5. Acceptance gates

A phase is complete only when its implementation is committed and:
- Unreal 5.6 compile succeeds.
- The relevant test map runs in editor.
- Android ARM64 package succeeds.
- The feature is tested on a physical Android device.
- Animation alignment, input, collision, memory and performance are checked.

## 6. Current limitations and truth

This roadmap is documentation only. No Paper2D plugin has been enabled, no C++ class has been converted, no sprite assets have been imported, no Unreal compile has run, and no APK has been produced. The 2D migration is not complete until the acceptance gates above are met.
