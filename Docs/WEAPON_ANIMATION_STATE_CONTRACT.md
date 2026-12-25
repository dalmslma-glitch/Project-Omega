# PROJECT OMEGA - Weapon Animation State Contract

## Runtime controls

`AOmegaSquadCharacter` now exposes Blueprint-callable general weapon animation controls:

- `SetSquadWeaponAiming(bool)`: aiming is disabled while reloading.
- `SetSquadWeaponFiring(bool)`: firing is disabled while reloading.
- `SetSquadWeaponReloading(bool)`: entering reload clears aim and fire flags.
- `IsSquadWeaponBusy()`: reports the reload lock.

The older sniper-specific Blueprint functions remain as compatibility wrappers and update both the legacy sniper flags and the new generic weapon state. `UOmegaCharacterAnimInstance` now reads the generic state, so rifle, support and sniper animation graphs can consume the same three animation booleans.

## Suggested Animation Blueprint use

- `bIsWeaponAiming`: blend an upper-body weapon-ready/aim pose.
- `bIsWeaponFiring`: play the weapon-specific fire action or montage.
- `bIsWeaponReloading`: play the weapon-specific reload montage and prevent fire/aim transitions until complete.
- `AimPitch` and `AimYaw`: drive a compatible Aim Offset, not a substitute for missing animation clips.

Call the reload state true when the reload action starts and false from the montage completion/interrupt event. Call firing true only for the active fire action and reset it when the action completes. The game weapon/ammo component remains responsible for ammo, cooldown, hit detection, damage and reload duration; these animation flags do not implement ballistics or ammunition.

## Asset requirements

No rifle aim/fire/reload FBX clips have been confirmed in the uploaded animation set. The finalizer has optional slots for these clips, but it will only link matching AnimSequences that have been retargeted to the exact soldier Skeleton and saved in the approved animation folder. Do not bind a punch or unrelated clip as a rifle animation.

## Validation boundary

The source API and state transitions are prepared for Blueprint use. Unreal compilation, Blueprint graph wiring, weapon montage creation, socket alignment, runtime preview and Android packaging still require an Unreal Editor/build environment and have not been performed by this repository change.
