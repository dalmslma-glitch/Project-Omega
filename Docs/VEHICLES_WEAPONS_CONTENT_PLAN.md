# Project Omega — Vehicles, Aircraft, Artillery & Weapon Content

**Status:** Content architecture and catalog data types added; no final 3D assets or drivable vehicle classes are included yet.
**Target:** Offline single-player campaign and Survival.

## Vehicle roster

| Category | Planned playable content | Gameplay role |
|---|---|---|
| Utility transport | 4x4 patrol vehicle, utility pickup, troop truck | Squad transport and exploration |
| Armored transport | Armored personnel carrier, infantry fighting vehicle | Protected squad transport |
| Heavy armor | Main battle tank, light tank | Slow heavy vehicle gameplay |
| Artillery | Self-propelled artillery vehicle, stationary cinematic emplacement | Scripted support and set pieces |
| Helicopters | Transport helicopter, scout helicopter, attack helicopter | Passenger missions and cinematic flight |
| Fixed-wing aircraft | Transport aircraft, fictional fast-jet set piece | Campaign cinematics and scripted sequences |
| Support | Recovery truck, mobile command vehicle, field ambulance | Mission objectives and world activity |

All vehicles are fictionalized or generic game representations. No real-world operating instructions are part of the design.

## Vehicle gameplay requirements

- Enter/exit interaction with clear mobile touch controls.
- Driver and passenger seats; squad members can board and disembark.
- Ground vehicles need proper Chaos vehicle physics, suspension, steering, braking, traction, collision and damage.
- Tracked vehicles need a dedicated tracked movement solution; they must not be presented as wheeled vehicles.
- Helicopters need rotor flight physics, lift, yaw, pitch, roll, landing and passenger handling.
- Fixed-wing aircraft need a separate flight model and should only become player-flyable after dedicated control and camera testing.
- Artillery is a mission/set-piece system first, with authored effects, camera, audio and safe fictional targeting rules.
- All vehicles need camera modes, collision/audio feedback, damage states, save rules and Photo Mode support.
- Mobile HUD layouts must be vehicle-specific and tested at multiple aspect ratios.

## Weapon content families

- Sidearms
- Assault weapons
- Submachine weapons
- Precision / marksman weapons
- Shotguns
- Support weapons
- Fictional launchers
- Heavy emplacements
- Non-lethal and training equipment

Each authored weapon requires first- and third-person meshes, rig/socket setup, fire/reload/inspect animations, audio, muzzle and impact effects, recoil/ADS tuning, UI icon, localization, accessibility options, balance values and QA. All numerical values in the game are fictional gameplay tuning.

## Source added in this pass

Source/ProjectOmega/OmegaContentCatalogs.h defines Blueprint data structures and Data Asset containers for vehicle and weapon metadata. This gives designers a consistent catalog format for asset assignment. It does not create drivable vehicles, aircraft physics, artillery gameplay, weapon meshes, or finished weapons by itself.

## Production order

1. Import and validate player/squad/weapon skeletons and animation rigs.
2. Build and test one ground utility vehicle as the vehicle interaction/physics reference.
3. Add armored and tracked vehicle implementations using the correct movement model.
4. Add helicopter flight and passenger flow in a dedicated test map.
5. Add fixed-wing flight only after mobile flight controls are proven usable.
6. Add artillery as authored campaign sequences with clear fictional presentation.
7. Expand the weapon catalog family by family; do not add placeholder entries and call them finished.
8. Test frame time, memory, heat, battery and control usability on target Android devices.

## Release gate

A catalog entry is not a completed feature. A vehicle or weapon is complete only when its assets are imported, its gameplay implementation is connected, it compiles, and it passes Unreal play testing plus Android device testing.
