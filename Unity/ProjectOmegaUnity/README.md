# PROJECT OMEGA — Unity Port Foundation

This folder is a separate Unity implementation scaffold. The original Godot project under `Godot/ProjectOmegaGodot` is preserved unchanged.

## Status
- Unity C# foundation scripts are being ported incrementally.
- The Unity project now has pinned editor/package metadata and an Editor bootstrap that prepares source assets before generating missing starter scenes on first open; those steps still require the Unity Editor to run.
- Godot `.tscn` scenes and `.gd` scripts cannot run directly in Unity; gameplay systems must be recreated in C#.
- Source assets are present in the repository; Unity Editor import and rig validation are still pending.
- The Unity asset bootstrap stages the main HumanSquad soldier GLB under `Assets/ProjectOmega/Models/Characters` and existing Arabic/Turkish voice files under `Assets/ProjectOmega/Audio/Voice`.
- The current voice source set does not include an English take; no language is silently substituted.
- Use `PROJECT OMEGA > Diagnostics > Run Readiness Check` after opening Unity to identify missing importers, scenes, Animator Controllers and intro video clips.

## Initial setup
- Open this folder (`Unity/ProjectOmegaUnity`) directly from Unity Hub.
- Required Editor: **Unity 6.7 LTS, 6000.6.12f1** (pinned in `ProjectSettings/ProjectVersion.txt`).
- For Android builds, install the matching **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** modules through Unity Hub.
- After the first Editor import, run `PROJECT OMEGA > Android > Apply Android Build Settings` to configure landscape orientation, IL2CPP, ARM64, minimum API 26, automatic target API, and application ID `com.projectomega.game`.
- The readiness audit now checks whether Android Build Support is installed and whether IL2CPP, ARM64 and landscape defaults are configured.
- The package manifest pins Unity's official `com.unity.cloud.gltfast` package to **6.21.0**, which is listed as compatible with the 6000.6.12f1 editor release.
- On first open, the Editor bootstrap stages source GLB/FBX/voice assets, performs a synchronous asset refresh, then creates the starter scenes if they are missing.
- Run `PROJECT OMEGA > Diagnostics > Run Readiness Check` and resolve any reported blockers. The GLB importer must finish importing the models; copying a file alone does not prove that a prefab was generated.
- The current scenes are greybox foundations. Final soldier rigs, animation retargeting, weapon art, cinematic video and production map assets still need integration and validation.

Unity Editor installation is not performed by this repository update. No compilation, Android build or device test is claimed until the project is opened with the pinned Editor and those checks pass.

## Opening cinematic
- [Automatic intro video setup](README-INTRO-VIDEO.md)
- [45-second trailer storyboard](README-TRAILER-STORYBOARD.md)
- [Mobile touch controls setup](README-MOBILE-CONTROLS.md)
- [Vehicle and tank setup](README-VEHICLES.md)
- [Vehicle enter/exit and driver-seat setup](README-VEHICLE-SEATS.md)
- [Mounted vehicle and aircraft weapons](README-MOUNTED-WEAPONS.md)
- [Mission objectives and countdown](README-MISSION-SYSTEMS.md)
- [Enemy wave spawning](README-ENEMY-WAVES.md)
- [Squad tactical orders](README-SQUAD-TACTICS.md)
- [Soldier medical and revive system](README-SOLDIER-MEDICAL.md)
- [Cover, hit zones and supplies](README-COVER-AND-DAMAGE.md)
- [Weapon slots, reserve ammo HUD and enemy weapon setup](README-WEAPON-INVENTORY.md)
- [Smoke concealment and field vehicle repair](README-SMOKE-AND-REPAIR.md)

The intro playback controller is at `Assets/Scripts/OmegaIntroVideoController.cs`. It requires a real imported trailer VideoClip, configured Intro and MainMenu scenes, assigned Inspector references, and Android playback testing. The storyboard is a production plan, not a rendered video. No APK build or device test has been completed.

## Gameplay foundation maintenance
- Squad orders configure companion followers through a public method and safely handle missing squad-member references.
- Weapon and health UnityEvents are initialized to avoid null event invocations on newly created components.
- Player crouch clearance ignores the player's own collider when checking whether standing up is possible.
- Mobile movement does not require the legacy Input Manager for touch input.
- `VehicleController` exposes throttle, steering and brake setters, clamps ground speed, clears held input when disabled, and stops a disabled vehicle until its health is restored.
- `VehicleMobileInput` bridges UI pointer-down/up events to continuous vehicle movement controls.
- `VehicleSeat` and `VehicleSeatInteractor` provide an enter/exit foundation: nearest-seat discovery, occupancy protection, player attachment, movement/CharacterController handoff, vehicle camera targeting, and clearing held driving input on exit.
- `AircraftWeaponBay` provides a multi-muzzle missile launcher with ammunition tracking, launch interval, owner assignment and rearming; `VehicleCombatInput` bridges primary/secondary fire, reload and tank turret aim to mobile UI controls.
- `MissionDirector` de-duplicates objective IDs per mission run; `MissionCaptureZone`, `VehicleDestroyedMissionObjective` and `MissionCountdown` add capture, vehicle-destruction and timed-objective foundations.
- `MissionWaveSpawner` creates configurable enemy waves from `WorldSpawnPoint` entries and tracks `SoldierHealth` death events before completing each wave.
- `SquadTacticalMember` adds follow, hold, defend and attack behaviours with optional NavMeshAgent navigation, line-of-sight checks and companion weapon firing. `SquadOrderController` exposes squad-wide mobile commands.
- `SoldierHealth` supports a downed state, revive recovery, health events and final elimination. `SoldierBleedout` adds a configurable bleed-out timer, and `SoldierReviveInteractor` lets nearby teammates revive a downed ally from a mobile button.
- `CoverPoint` and `SoldierCoverController` add reservable cover positions and enemy cover-seeking when line of sight is blocked. Cover searches are throttled, and multi-occupant reservations track each soldier independently.
- `SoldierDamageZone` supports per-hitbox damage multipliers. `SoldierFieldMedic` and `CombatSupplyPickup` add limited medical kits and ammunition supplies; `WeaponController` tracks magazine and reserve ammo and exposes separate HUD events.
- `WeaponController` now skips its own colliders and friendly team members during hitscan target selection, exposes FireAt for AI aiming, and reports reserve-ammo changes. `WeaponInventory` provides selectable weapon slots; `MobileCombatInput` bridges next/previous/slot buttons and held automatic fire.
- `VehicleHealth` implements `IDamageable`, allowing projectile direct and splash damage to affect vehicles when collider hierarchy and damage layers are configured. `VehicleFieldRepair` restores damaged or disabled vehicles through a timed field-repair interaction, and repair-kit pickups replenish limited charges.
- `SmokeGrenadeThrower`, `SmokeGrenadeProjectile` and `SmokeScreenVolume` provide a limited throwable concealment utility. Active smoke clouds block EnemyAI line-of-sight checks without applying damage; charge pickups restore inventory.
- `TankTurretController` provides turret yaw, barrel elevation, touch-look input and a reload-gated projectile fire method.

These are source-level foundations only. Unity compilation, scene wiring, gameplay balancing and Android device validation remain required.

## Enemy AI and mission objectives
- `EnemyAI` supports target acquisition by tag, configurable detection and attack ranges, line-of-sight checks, pursuit, target events and a timed `onAttackRequested` event. If rangedWeapon is assigned, it calls FireAt toward the current target; the event remains available for additional effects.
- Add the `Player` tag to the player root if using automatic target acquisition, or assign a target with `SetTarget`.
- Configure `lineOfSightBlockers` to include walls and terrain that should block sight. Verify the player layer is included if the ray must detect the player's collider.
- `MissionObjectiveTrigger` can reference a `MissionDirector`; reaching a Player-tagged trigger invokes its local event and advances mission progress.
- `MissionDirector` exposes progress properties, clamps objective counts, prevents completion from firing repeatedly, and supports reset.

Place components in actual scenes, assign references and test line-of-sight, collision layers, trigger volumes and objective progression in Unity before treating them as production-ready.
