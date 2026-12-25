# World Presentation Actor

**Status:** C++ actor source added; Unreal compile, map placement, visual review, and Android profiling pending.

`AOmegaWorldPresentationActor` provides a first runtime foundation for time-of-day and atmospheric visibility presets.

## Current behavior
- Creates movable directional sun, sky light, and exponential height fog components.
- Applies a day/night lighting curve from the saved campaign time.
- Supports optional automatic time progression with a configurable full-day duration.
- Supports `Clear`, `Fog`, `Mist`, and `Dust` visibility presets using exponential height fog.
- Loads the saved weather preset and time on BeginPlay.
- Exposes Blueprint-callable setters and a save method using the persistent progression API.

## Deliberate limits
- Fog presets are atmospheric visibility effects, not rain, snow, wind simulation, or storm particle systems.
- No sky atmosphere, cloud material, wet-surface material, lightning, or weather audio assets are included.
- A level designer must place the actor in a map and tune the lighting against the level's exposure and post-process setup.
- SkyLight real-time capture is disabled to avoid expensive repeated captures on mobile. A designer may trigger a controlled recapture after environment changes if the target device budget allows it.

## Android acceptance
- Compile in Unreal Engine 5.6.
- Place in the first Operation Zero region and test dawn, noon, sunset, night, fog, mist, and dust presets.
- Verify save/load after force-closing and relaunching the Android app.
- Profile GPU time, memory, thermal behavior, and visual readability on low and medium quality presets.