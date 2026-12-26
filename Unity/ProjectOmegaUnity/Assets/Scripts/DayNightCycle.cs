using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Range(0f, 24f)] public float timeOfDay = 14f;
    [Min(0f)] public float fullDayLengthMinutes = 20f;
    public bool runCycle = true;
    public Light sun;
    public Gradient sunlightColor;
    public AnimationCurve sunlightIntensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    [Range(0f, 1f)] public float ambientMultiplier = 1f;

    private void Update()
    {
        if (runCycle && fullDayLengthMinutes > 0f)
        {
            timeOfDay += 24f / (fullDayLengthMinutes * 60f) * Time.deltaTime;
            if (timeOfDay >= 24f) timeOfDay -= 24f;
        }

        float normalizedTime = timeOfDay / 24f;
        float sunAngle = normalizedTime * 360f - 90f;
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);
            if (sunlightColor != null && sunlightColor.colorKeys.Length > 0)
                sun.color = sunlightColor.Evaluate(normalizedTime);
            sun.intensity = sunlightIntensity != null
                ? sunlightIntensity.Evaluate(normalizedTime) * ambientMultiplier
                : ambientMultiplier;
        }
    }

    public void SetTime(float hour)
    {
        timeOfDay = Mathf.Repeat(hour, 24f);
    }
}
