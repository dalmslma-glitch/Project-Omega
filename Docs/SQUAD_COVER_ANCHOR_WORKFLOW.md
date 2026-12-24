# Authored squad cover anchors

## What this adds

`AOmegaCoverAnchor` is a level-placed gameplay marker with a facing arrow, a low-cover/crouch preference, and a single-controller reservation. It represents an authored safe standing location beside a piece of cover geometry; it does not create the wall or barrier mesh itself.

`AOmegaSquadAIController::MoveToNearestCover(SearchRadius)` finds the nearest unreserved anchor, reserves it, and requests navigation to it. On arrival the soldier faces the anchor arrow and applies the configured crouch preference. `LeaveCover()` releases the reservation and requests standing. The reservation is released when the controller unpossesses its pawn or receives a new squad order.

## Unreal Editor setup

1. Build the C++ project and open the level in Unreal Editor.
2. Place one `AOmegaCoverAnchor` at each designer-approved cover position, where the soldier capsule can safely stand.
3. Rotate its Cover Facing arrow toward the direction the character should face.
4. Enable **Crouch At Cover** for low cover; disable it for high cover where the character should remain standing.
5. Ensure the level has real blocking geometry and a baked/valid NavMesh leading to the anchor. The anchor is only a marker and does not provide collision or concealment.
6. Call `Move To Nearest Cover` from the squad AI controller (optionally set a larger search radius). Call `Leave Cover` to release it.

## Important behavior and limitations

- Each anchor allows one controller reservation at a time, preventing multiple squad members from selecting the exact same anchor.
- Selection is nearest available anchor within the supplied radius; it does not perform threat scoring, line-of-sight analysis, exposure analysis, or tactical flank selection.
- Reaching an anchor stops movement and applies the designer-authored facing/stance. No automatic lean, peek, blind fire, firing loop, or enemy combat behavior is implemented.
- The anchor arrow is a facing hint, not proof that the associated physical obstacle blocks incoming visibility or projectiles.
- Add multiple anchors around each level area to support multiple squad members.

## QA required

In Unreal 5.6, test anchors with NavMesh, narrow corridors, slopes, obstacles, blocked paths, two soldiers competing for one anchor, destroyed anchors, leaving cover, and issuing Follow/Hold/Regroup while reserved. Verify crouch/stand animations and capsule clearance using the final human rig. No Unreal compile, in-editor test, animation assets, or Android APK are included in this source change.
