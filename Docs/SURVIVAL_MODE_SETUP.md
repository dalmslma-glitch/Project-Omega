# Survival Mode Setup

## Create a survival test map

1. Create a Blueprint subclass of `AOmegaSurvivalGameMode`.
2. Set it as the map's GameMode override.
3. Add several target spawn marker Actors to the level and assign them to `EnemySpawnPoints`.
4. Ensure a PlayerStart exists and add a `NavMeshBoundsVolume` covering the arena.
5. Configure the enemy class, starting wave size, wave growth, and intermission duration in the GameMode Blueprint.
6. Ensure enemy character Blueprints have a mesh, animation Blueprint, and configured AI controller. Add patrol points only if desired; without them enemies will still detect and pursue the player.

## Current behavior

- Starts a first wave after a short initial delay.
- Spawns a configurable number of enemies at the configured spawn points.
- Increases enemy count by a configurable amount each wave.
- Starts the next wave after all spawned enemies are destroyed.
- Exposes current wave and alive enemy count for a future HUD.

## Limitations

- No survival HUD, score, pickups, perks, boss waves, save/resume, or player respawn flow yet.
- If no valid spawn points or enemy class are configured, the wave cannot spawn.
- This is source implementation only; it has not been compiled, run in Unreal Editor, or packaged for Android.
