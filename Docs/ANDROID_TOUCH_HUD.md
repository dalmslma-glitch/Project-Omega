# Android Touch HUD — Project Omega

The repository contains a native `UOmegaMobileHUDWidget` created by `AOmegaMobilePlayerController` on Android. It draws action buttons and, in Survival mode, live wave/enemy/health information. This source has not yet been compiled or tested on a phone.

## Runtime controls

- Fire, Reload, Jump, Crouch, Camera perspective, and hold-to-aim camera zoom (65° default FOV, reset to 90° on release).
- Squad Follow, Hold, and Regroup.
- Survival labels: current wave and remaining enemies.
- Player health text and health bar.
- Unreal's stock virtual joysticks provide movement and camera-look axes.

## Integration and verification

1. Open the project in Unreal Engine 5.6 and compile the `ProjectOmega` module.
2. Confirm the Android PlayerController creates the widget on an Android build.
3. Verify the stock virtual joysticks do not overlap the action buttons on the target phone. The buttons currently sit in the upper-right area to leave the lower-right joystick region clear.
4. Test landscape safe areas, notches, multi-touch, button hit targets, and screen aspect ratios.
5. In Survival mode, verify the HUD updates when a wave begins, enemies are removed, player health changes, and the player respawns.

## Remaining work

- Final WISAL-style visual polish, custom button icons, and responsive safe-area layout.
- A dedicated right-side look gesture pad if the stock virtual joystick is replaced.
- Weapon-specific ADS animations, reticle/zeroing, and interaction controls remain unimplemented; the current Aim button is camera-FOV zoom only.
- Full device testing and performance tuning.
