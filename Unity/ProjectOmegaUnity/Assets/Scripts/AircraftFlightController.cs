using UnityEngine;

/// <summary>
/// Simple arcade fixed-wing aircraft controller using Rigidbody forces.
/// Assign a Rigidbody and tune thrust/lift for the imported aircraft scale.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class AircraftFlightController : MonoBehaviour
{
    [Header("Engine")]
    [SerializeField, Min(0f)] private float thrustAcceleration = 22f;
    [SerializeField, Min(0f)] private float maximumSpeed = 95f;
    [SerializeField, Min(0f)] private float minimumLiftSpeed = 12f;

    [Header("Aerodynamics")]
    [SerializeField, Min(0f)] private float liftAcceleration = 0.035f;
    [SerializeField, Min(0f)] private float pitchTorque = 22f;
    [SerializeField, Min(0f)] private float rollTorque = 28f;
    [SerializeField, Min(0f)] private float yawTorque = 10f;
    [SerializeField, Min(0f)] private float angularDamping = 2f;

    private Rigidbody body;
    private float throttle;
    private float pitch;
    private float roll;
    private float yaw;
    private bool controlsEnabled = true;

    public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = true;
    }

    public void SetFlightInput(float throttleInput, float pitchInput, float rollInput, float yawInput)
    {
        throttle = Mathf.Clamp01(throttleInput);
        pitch = Mathf.Clamp(pitchInput, -1f, 1f);
        roll = Mathf.Clamp(rollInput, -1f, 1f);
        yaw = Mathf.Clamp(yawInput, -1f, 1f);
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled) ClearInput();
    }

    public void ClearInput() => throttle = pitch = roll = yaw = 0f;

    private void FixedUpdate()
    {
        if (body == null || !controlsEnabled) return;

        float speed = body.velocity.magnitude;
        body.AddForce(transform.forward * throttle * thrustAcceleration, ForceMode.Acceleration);

        float liftFactor = Mathf.Clamp01((speed - minimumLiftSpeed) / Mathf.Max(1f, minimumLiftSpeed));
        body.AddForce(transform.up * speed * liftAcceleration * liftFactor, ForceMode.Acceleration);

        body.AddTorque(transform.right * pitch * pitchTorque, ForceMode.Acceleration);
        body.AddTorque(-transform.forward * roll * rollTorque, ForceMode.Acceleration);
        body.AddTorque(transform.up * yaw * yawTorque, ForceMode.Acceleration);
        body.AddTorque(-body.angularVelocity * angularDamping, ForceMode.Acceleration);

        if (maximumSpeed > 0f && body.velocity.sqrMagnitude > maximumSpeed * maximumSpeed)
            body.velocity = body.velocity.normalized * maximumSpeed;
    }

    private void OnDisable() => ClearInput();
}
