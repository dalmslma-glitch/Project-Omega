using UnityEngine;

/// <summary>
/// Hold-button bridge for Unity UI EventTrigger PointerDown/PointerUp events.
/// Attach one instance to a scene object and wire the public methods from the UI.
/// </summary>
public class VehicleMobileInput : MonoBehaviour
{
    [SerializeField] private VehicleController vehicle;

    private bool accelerateHeld;
    private bool reverseHeld;
    private bool leftHeld;
    private bool rightHeld;
    private bool brakeHeld;

    private void Awake()
    {
        if (vehicle == null)
            vehicle = GetComponentInParent<VehicleController>();
    }

    private void Update()
    {
        if (vehicle == null) return;

        float throttle = accelerateHeld == reverseHeld ? 0f : (accelerateHeld ? 1f : -1f);
        float steering = leftHeld == rightHeld ? 0f : (rightHeld ? 1f : -1f);
        vehicle.SetInput(throttle, steering, brakeHeld);
    }

    public void AccelerateDown() => accelerateHeld = true;
    public void AccelerateUp() => accelerateHeld = false;
    public void ReverseDown() => reverseHeld = true;
    public void ReverseUp() => reverseHeld = false;
    public void LeftDown() => leftHeld = true;
    public void LeftUp() => leftHeld = false;
    public void RightDown() => rightHeld = true;
    public void RightUp() => rightHeld = false;
    public void BrakeDown() => brakeHeld = true;
    public void BrakeUp() => brakeHeld = false;

    public void ReleaseAll()
    {
        accelerateHeld = false;
        reverseHeld = false;
        leftHeld = false;
        rightHeld = false;
        brakeHeld = false;
        if (vehicle != null) vehicle.ClearInput();
    }

    private void OnDisable() => ReleaseAll();
}
