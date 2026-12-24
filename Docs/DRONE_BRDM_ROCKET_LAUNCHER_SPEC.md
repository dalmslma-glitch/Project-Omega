# Project Omega — Drone, BRDM Recon Vehicle & Rocket Launcher

**Status:** Design and catalog support added. This document is a production specification; it does not claim that finished 3D assets, vehicle Pawns, drone flight, projectile gameplay, audio, or Android controls already exist.

## 1. Reconnaissance drone

- Catalog ID: `omega_recon_drone`
- Category: `UnmannedAerialVehicle`
- Control mode: `RemoteDrone`
- Role: reusable single-player reconnaissance companion.
- Player flow: deploy from a safe gameplay state, enter a dedicated remote camera, steer with mobile virtual sticks, ascend/descend, return to the operator, and recover.
- Camera: stabilized third-person chase camera plus a forward observation camera; optional marked-interest-point UI.
- Gameplay limits: finite battery, signal boundary, return-to-player safety behavior, and a clear recovery indicator.
- Presentation: compact foldable military-style fictional design, status lights, rotor animation, restrained motor audio and camera UI.
- No autonomous targeting or real-world surveillance instructions. The drone is a game scouting tool.

## 2. BRDM reconnaissance vehicle

- Catalog ID: `omega_brdm_recon`
- Category: `ReconnaissanceVehicle`
- Control mode: `GroundWheeled`
- Role: fast armored scouting and squad insertion/extraction.
- Seats: driver, commander, and squad passenger positions to be authored with the final vehicle rig.
- Gameplay: enter/exit, steering, suspension, braking, traction, camera modes, durability, wheel damage feedback, passenger boarding, and squad follow-up.
- Visual direction: fictionalized compact 4x4 reconnaissance armored car with a low profile, observation optics, field markings, and the Project Omega visual identity.
- This is a game representation, not a technical reconstruction or real-world operating guide.

## 3. Rocket launcher

- Catalog ID: `omega_rocket_launcher`
- Category: `RocketLauncher`
- Role: limited-ammunition heavy weapon for selected campaign encounters.
- Required runtime behavior: projectile actor, visible travel, impact/explosion effect, radial gameplay damage with friendly-fire policy, reload state, ammo UI, and distinct audio.
- Mobile controls: dedicated launcher selection, fire button, reload feedback, and clear warning when ammunition is empty.
- Production must use fictional game-balance values and authored assets. Do not treat the existing camera line-trace rifle fire as a completed rocket projectile system.

## Unreal implementation gates

1. Add catalog enum support for reconnaissance vehicles, unmanned aerial vehicles, remote drone control, and rocket launchers.
2. Create/import drone, BRDM and launcher meshes, materials, skeletons and animation assets.
3. Implement a drone Pawn and remote-control possession/camera flow.
4. Implement a Chaos wheeled BRDM Pawn with seats and squad passenger flow.
5. Implement a dedicated rocket projectile actor and impact/damage effects; do not reuse rifle hitscan as a substitute.
6. Bind mobile controls and HUD states for drone and vehicle operation.
7. Compile in Unreal Engine 5.6, test in PIE, then package and test on Android hardware.

## Completion rule

Catalog support and a written spec are not completed gameplay features. Each feature is complete only after its assets are imported, runtime implementation is connected, Unreal compilation succeeds, and Android device QA passes.
