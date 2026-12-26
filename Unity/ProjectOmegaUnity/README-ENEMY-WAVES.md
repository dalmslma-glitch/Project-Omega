# PROJECT OMEGA — Enemy Wave Spawner

1. Add `MissionWaveSpawner` to a mission controller object.
2. Create one or more `WorldSpawnPoint` objects and set Kind = Enemy and Available = true.
3. Create enemy prefabs with `SoldierHealth` on the root or a child.
4. Add WaveDefinition entries in the Inspector. Assign enemy prefabs, enemy count, spawn interval and pre-wave delay.
5. Connect onWaveStarted, onWaveProgress, onWaveCompleted and onAllWavesCompleted to mission HUD, audio and objective systems.
6. Call StartNextWave from the mission flow or enable startFirstWaveOnEnable.

The spawner tracks SoldierHealth death events and completes a wave after all spawned enemies are defeated. Missing health components are warned about and not treated as valid tracked enemies.

This is a runtime code foundation. Enemy navigation, weapon firing, animations, spawn balancing, scene references and Android performance must be configured and tested in Unity.
