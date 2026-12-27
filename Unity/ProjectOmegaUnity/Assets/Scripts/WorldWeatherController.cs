using UnityEngine;

public class WorldWeatherController : MonoBehaviour
{
    public enum WeatherType { Clear, Cloudy, Rain, Storm, Snow, Fog }

    [Header("Weather")]
    public WeatherType currentWeather = WeatherType.Clear;
    [Range(0f, 1f)] public float intensity = 0.5f;
    [Min(0f)] public float transitionSpeed = 0.25f;

    [Header("Scene references")]
    public Light sun;
    [Tooltip("Disable when DayNightCycle owns the sun intensity.")]
    public bool controlSunLighting = true;
    public ParticleSystem rainParticles;
    public ParticleSystem snowParticles;
    public ParticleSystem fogParticles;
    public AudioSource weatherAudio;

    [Header("Lighting targets")]
    public float clearLight = 1.1f;
    public float stormLight = 0.35f;
    [Min(0f)] public float clearFogDensity = 0.002f;
    [Min(0f)] public float severeFogDensity = 0.028f;
    public Color clearAmbient = new Color(0.55f, 0.62f, 0.72f);
    public Color stormAmbient = new Color(0.18f, 0.2f, 0.24f);

    private float targetLight;
    private Color targetAmbient;
    private float targetFogDensity;

    private void Start() { ApplyWeatherTargets(); }

    private void Update()
    {
        if (controlSunLighting && sun != null)
            sun.intensity = Mathf.MoveTowards(sun.intensity, targetLight, transitionSpeed * Time.deltaTime);
        RenderSettings.ambientLight = Color.Lerp(RenderSettings.ambientLight, targetAmbient,
            Mathf.Clamp01(transitionSpeed * Time.deltaTime));
        RenderSettings.fog = true;
        RenderSettings.fogDensity = Mathf.MoveTowards(RenderSettings.fogDensity,
            targetFogDensity, transitionSpeed * 0.01f * Time.deltaTime);
    }

    public void SetWeather(WeatherType weather, float weatherIntensity = 0.5f)
    {
        currentWeather = weather;
        intensity = Mathf.Clamp01(weatherIntensity);
        ApplyWeatherTargets();
    }

    private void ApplyWeatherTargets()
    {
        bool severe = currentWeather == WeatherType.Storm || currentWeather == WeatherType.Rain ||
                      currentWeather == WeatherType.Snow || currentWeather == WeatherType.Fog;
        targetLight = Mathf.Lerp(clearLight, stormLight, severe ? intensity : 0f);
        targetAmbient = Color.Lerp(clearAmbient, stormAmbient, severe ? intensity : 0f);
        bool foggy = currentWeather == WeatherType.Fog || currentWeather == WeatherType.Storm;
        targetFogDensity = foggy
            ? Mathf.Lerp(clearFogDensity, severeFogDensity, intensity)
            : clearFogDensity;

        SetParticle(rainParticles, currentWeather == WeatherType.Rain || currentWeather == WeatherType.Storm);
        SetParticle(snowParticles, currentWeather == WeatherType.Snow);
        SetParticle(fogParticles, currentWeather == WeatherType.Fog || currentWeather == WeatherType.Storm);

        if (weatherAudio != null)
        {
            if (severe && !weatherAudio.isPlaying) weatherAudio.Play();
            else if (!severe && weatherAudio.isPlaying) weatherAudio.Stop();
            weatherAudio.volume = intensity;
        }
    }

    private static void SetParticle(ParticleSystem particles, bool enabled)
    {
        if (particles == null) return;
        if (enabled && !particles.isPlaying) particles.Play();
        else if (!enabled && particles.isPlaying) particles.Stop();
    }
}
