# PROJECT OMEGA — Mobile Controls Integration

This guide connects the existing touch-control scripts in a Unity scene. It is an editor setup guide; it does not claim that a playable scene or Android build already exists.

## Required scene hierarchy

Create a Canvas with **Screen Space - Overlay**, a Canvas Scaler set to **Scale With Screen Size** (reference resolution 1920×1080), and a Graphic Raycaster. Ensure the scene contains one active EventSystem with an Input System UI Input Module or Standalone Input Module matching the project's chosen input backend.

Suggested hierarchy:

```
Canvas
├── LeftControls
│   └── JoystickArea (Image, Raycast Target enabled)
│       └── Handle (Image)
├── RightLookArea (transparent Image, Raycast Target enabled)
├── ActionButtons
│   ├── FireButton
│   ├── AimButton
│   ├── ReloadButton
│   ├── JumpButton
│   ├── CrouchButton
│   ├── SprintButton
│   └── NextOpticButton
└── HUD
```

Use anchors rather than fixed screen coordinates so controls remain usable across phone aspect ratios. Keep the right look area behind the action buttons and avoid allowing it to block button raycasts.

## Player wiring

1. Add a CharacterController to the player root.
2. Add PlayerMovement to the same root and assign its Camera Pivot.
3. Add MobileCombatInput to a scene object. Assign PlayerMovement, WeaponController, ThirdPersonAimCamera and OmegaAnimationEventBridge.
4. Add MobileVirtualJoystick to JoystickArea. Assign JoystickArea, Handle and MobileCombatInput.
5. Add MobileLookDrag to RightLookArea. Assign the camera pivot and player body.
6. Add EventTrigger/Button callbacks:
   - Fire Button → MobileCombatInput.FirePressed
   - Reload Button → ReloadPressed
   - Jump Button → JumpPressed
   - Next Optic Button → NextOpticPressed
   - Aim press/release → AimDown / AimUp
   - Crouch press/release → CrouchDown / CrouchUp
   - Sprint press/release → SetSprint(true) / SetSprint(false)

For press-and-hold actions, use pointer down/up events (or a small dedicated pointer handler); a standard Button OnClick is not sufficient for hold-to-sprint or hold-to-aim behavior.

## Input backend

PlayerMovement now uses mobile joystick values without requiring the legacy Input Manager. Keyboard fallback is compiled only when Unity defines `ENABLE_LEGACY_INPUT_MANAGER`. Select the intended Active Input Handling setting in Project Settings and configure the EventSystem UI module to match.

## Validation checklist

- [ ] Canvas scales correctly on 16:9 and tall phone screens.
- [ ] Joystick returns to center after pointer release.
- [ ] Look drag rotates camera without intercepting action buttons.
- [ ] Sprint and aim stop on pointer release and when the app loses focus.
- [ ] Jump is ignored while airborne or crouched.
- [ ] Crouch cannot stand up under a low ceiling.
- [ ] Player can stand up normally when the ceiling is clear.
- [ ] Fire/reload/optic controls call the intended weapon and camera methods.
- [ ] No missing references or Console exceptions.
- [ ] Test on a physical Android device in landscape orientation.

## Current limitations

The scripts still require a configured Unity project, prefabs, Animator Controller, weapon assets, camera rig, UI objects, and scene references. The repository has not yet been compiled in Unity or tested on an Android phone.