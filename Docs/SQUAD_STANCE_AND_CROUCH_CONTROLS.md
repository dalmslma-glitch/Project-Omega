# Squad stance controls: standing and crouching

## Runtime API

- `AOmegaSquadCharacter::SetSquadCrouchMode(true)` requests crouch through Unreal Character crouch handling.
- `SetSquadCrouchMode(false)` requests standing and reports failure if the capsule cannot uncrouch (for example, blocked overhead).
- `IsSquadCrouchMode()` exposes the confirmed crouch state to the Animation Blueprint.
- `GetSquadPlanarSpeed()` remains the movement-speed input.
- `AOmegaSquadAIController::SetSquadCrouched(bool)` exposes the stance request to squad gameplay/Blueprint logic.

Crouch uses its own configurable speed and cancels run intent. Returning to standing restores walk or run speed based on the current movement mode. The engine's crouch collision behavior is retained; no manual capsule resizing is performed.

## Animation Blueprint

Read crouch state from the owning squad character and transition between standing locomotion and crouch locomotion with a short blend. Build crouch idle / crouch walk clips for the character's exact skeleton. Do not simply scale the mesh.

## Important limitations and QA

This provides standing/crouching control only. Prone is not implemented because it needs a dedicated capsule, navigation, clearance, and animation design. Cover detection/selection is also not implemented; do not treat a crouch request as automatic cover finding.

Validate low ceilings, slopes, stairs, doorways, blocked uncrouch, navmesh paths, and transitions with real animation assets in Unreal 5.6. No animation binaries or APK are added by this source change; editor compile and Android device QA remain outstanding.
