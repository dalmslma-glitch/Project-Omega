# PROJECT OMEGA — Approved 3D Third-Person Gameplay Direction

**Decision:** The user explicitly superseded the previous 2D direct-top-down direction. Production gameplay is now realistic 3D, inspired by the control feel and presentation goals of PUBG Mobile. This is a target, not a claim of visual parity or completed implementation.

## Player control requirement

The player must directly control and walk/run the soldier during gameplay. The player is not an automatically moving unit and the game is not a top-down 2D shooter.

### Camera and movement
- Default view: third-person camera behind and slightly over the shoulder of the controlled soldier.
- Optional first-person view for aiming or player preference.
- On foot: left virtual joystick controls forward/back/strafe movement.
- Right-side touch drag controls camera yaw and pitch; movement direction is camera-relative.
- Dedicated mobile actions: aim, fire (press/hold), reload, jump, crouch, interact, and enter/exit vehicle.
- Desktop/gamepad mappings remain available for development and testing.
- Movement should support walk/run, sprint, crouch, prone where supported by the character movement setup, and smooth camera follow.
- The player character remains possessed by the player controller. AI squad members remain separate AI-controlled companions.

## Existing implementation found in source

- `AProjectOmegaCharacter` is an Unreal `ACharacter` with third-person spring-arm camera and optional first-person camera.
- `MoveForward` and `MoveRight` already apply movement relative to the controller yaw.
- Touch-facing methods exist: `TouchMove`, `TouchLook`, `TouchFire`, `TouchStopFire`, `TouchAim`, `TouchReload`, `TouchJump`, and `TouchCrouch`.
- `AProjectOmegaGameMode` sets `AProjectOmegaCharacter` as `DefaultPawnClass` and `AOmegaMobilePlayerController` as `PlayerControllerClass`.
- Android player controller enables touch and creates `UOmegaMobileHUDWidget`.
- `DefaultInput.ini` contains keyboard/gamepad movement, look, fire, reload, and camera-toggle mappings.

These source-level foundations do not prove the mobile controls are fully functional in a packaged game. The touch joystick/look routing, UI layout, character animation/mesh, camera collision, weapon sockets, and physical-device behavior still require Unreal validation.

## Superseded 2D work

The earlier 2D sprite direction, top-down camera, sprite presenter, and 2D pawn were exploratory work and are no longer the production target. Keep those files/history intact for now; do not make them the default pawn or spend further production effort creating 2D soldier/vehicle sprites. Do not delete code until references, maps, and project assets have been audited.

## 3D production sequence

1. **Playable soldier vertical slice:** verify player possession, third-person movement, camera-relative touch joystick, right-side look, sprint, crouch, jump, aim/fire/reload, collision and animation.
2. **Character presentation:** integrate a licensed realistic humanoid skeletal mesh, locomotion/aim/fire/reload/hit/death animation set, weapon sockets, and camera obstruction handling.
3. **Combat:** verify weapon traces/projectiles, damage, recoil, muzzle effects, reload timing, hit reactions, and mobile HUD feedback.
4. **Vehicles and aircraft:** retain 3D vehicle and aircraft actors; verify approach, enter/exit, driver possession/input handoff, passengers, steering/throttle/braking, turret/rotor/flight controls.
5. **World and missions:** build representative 3D terrain, buildings, cover, lighting, effects, mission flow and AI navigation.
6. **Release gate:** Unreal 5.6 compile, editor playtest, Android ARM64 package, and physical Android device test. No feature is called complete before its relevant tests pass.

## Important implementation safeguards

- Audit the existing `AProjectOmegaCharacter`, mobile HUD, controller, input configuration, GameMode and map overrides before changing default classes.
- Avoid replacing the existing 3D character with `AOmegaTopDown2DPawn`.
- Preserve the offline single-player target and Android ARM64 package identity.
- Track asset licenses and attribution.
- Use high-quality source assets where available, but optimize meshes, materials, textures, animation budgets and LODs for mobile.
- Never claim an Unreal compile, APK build, import, or device test unless a real result is available.

## Current verification status

This document records the approved direction and the source-level audit. It does not claim that the mobile joystick, animation assets, realistic character mesh, or packaged APK have been tested.