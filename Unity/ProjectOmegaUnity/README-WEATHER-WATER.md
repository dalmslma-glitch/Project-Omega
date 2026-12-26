# PROJECT OMEGA — Weather, Lighting and Water

New starter components:
- `WorldWeatherController`: clear, cloudy, rain, storm, snow and fog states; connect particle systems and optional ambient audio.
- `DayNightCycle`: configurable 24-hour sun rotation and light color/intensity curves.
- `WaterSurfaceSetup`: creates a basic water plane and trigger volume for a lake, river section or ocean patch.

## Unity scene setup
1. Add a directional Light and assign it as the sun.
2. Create particle prefabs for rain, snow and fog, then assign them to the weather controller.
3. Configure sunlight gradients and intensity curves for dawn, noon, sunset and night.
4. Assign a water material using the project's render pipeline shader.
5. Build rivers from connected water sections and shape their banks with terrain meshes.

These scripts provide starting systems only. Realistic clouds, water shaders, waves, reflections, weather audio, river flow, shorelines, seasonal foliage and regional art assets still need scene assets and visual setup in Unity. No Unity compile, scene build or Android device test has been performed.
