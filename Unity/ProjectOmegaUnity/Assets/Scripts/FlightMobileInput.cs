using UnityEngine;

/// <summary>
/// UI-facing input bridge for helicopter or fixed-wing aircraft controls.
/// Connect UI pointer-down/up events to the Hold methods and joystick values to SetAxes.
/// </summary>
public class FlightMobileInput : MonoBehaviour
{
    public enum AircraftType { Helicopter, FixedWing }

    [SerializeField] private AircraftType aircraftType = AircraftType.Helicopter;
    [SerializeField] private HelicopterFlightController helicopter;
    [SerializeField] private AircraftFlightController fixedWing;

    private float liftOrThrottle;
    private float pitch;
    private float roll;
    private float yaw;

    public void SetAxes(float pitchAxis, float rollAxis, float yawAxis)
    {
        pitch = Mathf.Clamp(pitchAxis, -1f, 1f);
        roll = Mathf.Clamp(rollAxis, -1f, 1f);
        yaw = Mathf.Clamp(yawAxis, -1f, 1f);
        Apply();
    }

    public void HoldAscend() { liftOrThrottle = 1f; Apply(); }
    public void HoldDescend() { liftOrThrottle = -1f; Apply(); }
    public void HoldThrottle() { liftOrThrottle = 1f; Apply(); }
    public void ReleaseVerticalOrThrottle() { liftOrThrottle = 0f; Apply(); }

    public void SetCollectiveOrThrottle(float value)
    {
        liftOrThrottle = aircraftType == AircraftType.FixedWing
            ? Mathf.Clamp01(value) : Mathf.Clamp(value, -1f, 1f);
        Apply();
    }

    public void SetControlsEnabled(bool enabled)
    {
        if (!enabled) ClearAll();

        if (helicopter != null)
            helicopter.SetControlsEnabled(enabled);
        if (fixedWing != null)
            fixedWing.SetControlsEnabled(enabled);
    }

    public void ClearAll()
    {
        liftOrThrottle = pitch = roll = yaw = 0f;
        Apply();
    }

    private void Apply()
    {
        if (aircraftType == AircraftType.Helicopter)
        {
            if (helicopter != null)
                helicopter.SetFlightInput(liftOrThrottle, pitch, roll, yaw);
        }
        else if (fixedWing != null)
        {
            fixedWing.SetFlightInput(liftOrThrottle, pitch, roll, yaw);
        }
    }

    private void OnDisable() => ClearAll();
}
