# Project Omega — Expanded Military Vehicle & Support Weapon Production Plan

**Scope:** fictional single-player gameplay for Unreal Engine 5.6 and Android. All handling, damage, range, cadence, ammunition and targeting values must be authored as game-balance values, not copied from real equipment specifications.

## Newly requested systems

### Mortar emplacement
- Catalog ID: `omega_field_mortar`; category: `Mortar`.
- A player-operable, deployable game emplacement with enter/exit interaction, third-person operating camera, mobile aim controls, reload state, limited game ammunition, firing animation, shell travel presentation, impact VFX/SFX and a clearly readable cooldown/ammo HUD.
- Gameplay uses an abstracted arc/impact model and fictional balancing. No real-world firing tables, setup procedures or ballistic calculations.
- Required runtime pieces: emplacement Pawn or interactable actor, game-only projectile actor, operator state, damage interface, effects/audio hooks, save/load state and mobile UI.

### Anti-air defense
- Catalog IDs: `omega_skyguard_launcher` and `omega_skyguard_cannon`; categories: `AntiAircraftLauncher` and `AntiAircraftCannon`.
- Fictional, player-operated air-defense stations for campaign encounters. They acquire only designated in-game aircraft actors, show a clear lock/ready state, consume game ammo/energy, and provide readable target feedback.
- Guided game projectile behavior is constrained to the game's own actor tags and encounter rules. No real-world radar, guidance, interception or weapon engineering details.
- Required runtime pieces: turret Pawn, traverse/elevation animation controls, target eligibility interface, lock state machine, projectile actor, cooldown/ammo UI, audio/VFX and mobile touch controls.

## Expanded vehicle roster

All entries below are intended as separate playable or mission-interactive game classes, not merely decorative meshes:

| Vehicle family | Catalog category | Intended gameplay role |
|---|---|---|
| Main battle tank | MainBattleTank | Heavy tracked player vehicle; driver and commander stations |
| Infantry fighting vehicle | InfantryFightingVehicle | Squad transport with protected passenger seats |
| Armored personnel carrier | ArmoredTransport | Squad deployment and extraction |
| Armored reconnaissance car / BRDM-style | ArmoredReconnaissanceVehicle | Fast scouting and patrol |
| MRAP | MineResistantVehicle | Protected troop transport |
| Utility jeep / tactical 4x4 | UtilityTransport | Fast light transport |
| Cargo / fuel / recovery truck | LogisticsVehicle | Resupply and mission objectives |
| Armored recovery vehicle | RecoveryVehicle | Vehicle recovery and support objectives |
| Engineering vehicle | EngineeringVehicle | Repair, obstacle and mission interaction |
| Self-propelled artillery | ArtilleryPlatform | Mission-controlled heavy support emplacement |
| Mortar carrier | MortarCarrier | Mobile fictional mortar support |
| Air-defense vehicle | AirDefenseVehicle | Mobile anti-air encounter station |
| Amphibious carrier | AmphibiousVehicle | Land/water traversal in selected maps |
| Mobile command vehicle | MobileCommandVehicle | Mission planning and squad support |
| Transport helicopter | Helicopter | Squad insertion/extraction |
| Attack helicopter | Helicopter | AI or scripted air-support encounter |
| Fixed-wing aircraft | FixedWingAircraft | AI air patrol and mission encounter |
| Recon drone | UnmannedAerialVehicle | Remote scouting, battery and return/recovery loop |

## Shared vehicle gameplay contract

Every drivable vehicle must have: a real Pawn class; movement component appropriate to its fictional class; collision and physics; enter/exit; driver camera and optional external camera; touch steering/throttle/brake; durability and disabled state; seat ownership; squad passenger attach/detach; audio; VFX; HUD; save/load; and a test map. Aircraft and drones need their own flight/remote-control loop rather than reusing wheeled movement.

## Shared emplacement and weapon gameplay contract

Every weapon/emplacement must have: an owning gameplay component; explicit fire/reload/cooldown states; finite ammunition; game-only projectile or trace behavior appropriate to its class; collision and damage interface; friendly-fire rules; audio/VFX hooks; mobile controls; HUD feedback; and automated functional checks.

## Required asset production

Create original fictional meshes/materials and animation sets for each family. Use consistent Omega markings, LODs, collision, mobile texture budgets, audio cues and readable silhouettes. Do not use placeholder cubes as final assets. Catalog references remain soft references until actual Unreal assets are imported and assigned.

## Delivery gates — do not mark complete early

1. C++/UHT compile in Unreal Engine 5.6.
2. Create and assign actual meshes, materials, animations, sounds and effects.
3. Implement each Pawn/component and connect its controls.
4. PIE tests for enter/exit, movement, weapon state, ammo, damage and save/load.
5. Android ARM64 package build.
6. Install and test on a physical Android device, including touch layout, thermals and performance.
7. Record pass/fail evidence per vehicle and weapon in the QA matrix.

**Honest status:** this change expands the type system and records the complete production contract. It does not itself create finished meshes, playable Pawns, functional mortar/anti-air systems, or a tested APK.
