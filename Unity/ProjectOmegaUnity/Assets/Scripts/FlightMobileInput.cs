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
    private bool controlsEnabled = false;
    private bool afterburnerHeld;

    private bool CanAcceptInput => isActiveAndEnabled && controlsEnabled;

    private void OnEnable()
    {
        ApplyControlState();
        Apply();
    }

    public void SetAxes(float pitchAxis, float rollAxis, float yawAxis)
    {
        if (!CanAcceptInput) return;
        pitch = Mathf.Clamp(pitchAxis, -1f, 1f);
        roll = Mathf.Clamp(rollAxis, -1f, 1f);
        yaw = Mathf.Clamp(yawAxis, -1f, 1f);
        Apply();
    }

    public void SetYaw(float value)
    {
        if (!CanAcceptInput) return;
        yaw = Mathf.Clamp(value, -1f, 1f);
        Apply();
    }

    public void HoldAscend()
    {
        if (!CanAcceptInput || aircraftType != AircraftType.Helicopter) return;
        liftOrThrottle = 1f;
        Apply();
    }

    public void HoldDescend()
    {
        if (!CanAcceptInput || aircraftType != AircraftType.Helicopter) return;
        liftOrThrottle = -1f;
        Apply();
    }

    public void HoldThrottle()
    {
        if (!CanAcceptInput || aircraftType != AircraftType.FixedWing) return;
        liftOrThrottle = 1f;
        Apply();
    }

    public void HoldAfterburner()
    {
        if (!CanAcceptInput || aircraftType != AircraftType.FixedWing) return;
        afterburnerHeld = true;
        Apply();
    }

    public void ReleaseAfterburner()
    {
        afterburnerHeld = false;
        if (fixedWing != null) fixedWing.SetAfterburner(false);
    }

    public void ReleaseVerticalOrThrottle()
    {
        liftOrThrottle = 0f;
        Apply();
    }

    public void SetCollectiveOrThrottle(float value)
    {
        if (!CanAcceptInput) return;
        liftOrThrottle = aircraftType == AircraftType.FixedWing
            ? Mathf.Clamp01(value) : Mathf.Clamp(value, -1f, 1f);
        Apply();
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled) ClearAll();
        ApplyControlState();
    }

    public void ClearAll()
    {
        liftOrThrottle = pitch = roll = yaw = 0f;
        afterburnerHeld = false;
        Apply();
        if (fixedWing != null) fixedWing.SetAfterburner(false);
    }

    private void ApplyControlState()
    {
        bool active = isActiveAndEnabled && controlsEnabled;
        if (helicopter != null)
            helicopter.SetControlsEnabled(active && aircraftType == AircraftType.Helicopter);
        if (fixedWing != null)
            fixedWing.SetControlsEnabled(active && aircraftType == AircraftType.FixedWing);
    }

    private void Apply()
    {
        if (!CanAcceptInput) return;

        if (aircraftType == AircraftType.Helicopter)
        {
            if (helicopter != null)
                helicopter.SetFlightInput(liftOrThrottle, pitch, roll, yaw);
        }
        else if (fixedWing != null)
        {
            fixedWing.SetFlightInput(liftOrThrottle, pitch, roll, yaw);
            fixedWing.SetAfterburner(afterburnerHeld);
        }
    }

    private void OnDisable()
    {
        // Keep the user's enabled/disabled preference, but stop both flight
        // models so a stale joystick value cannot keep steering the aircraft.
        liftOrThrottle = pitch = roll = yaw = 0f;
        afterburnerHeld = false;
        if (helicopter != null)
            helicopter.SetControlsEnabled(false);
        if (fixedWing != null)
            fixedWing.SetControlsEnabled(false);
    }
}
