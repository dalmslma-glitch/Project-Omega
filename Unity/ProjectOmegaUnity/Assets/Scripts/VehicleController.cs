using UnityEngine;

/// <summary>
/// Simple arcade vehicle movement foundation. Requires a Rigidbody.
/// This is not a wheel/suspension simulation; use WheelColliders for that later.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class VehicleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float acceleration = 18f;
    [SerializeField, Min(0f)] private float reverseAcceleration = 9f;
    [SerializeField, Min(0f)] private float maxSpeed = 24f;
    [SerializeField, Min(0f)] private float steeringSpeed = 65f;
    [SerializeField, Range(0f, 1f)] private float steeringAtSpeed = 0.45f;
    [SerializeField, Min(0f)] private float braking = 24f;

    [Header("Stability")]
    [SerializeField] private Transform centerOfMass;
    [SerializeField] private bool keepUpright = true;
    [SerializeField, Min(0f)] private float uprightStrength = 8f;

    private Rigidbody body;
    private float throttle;
    private float steering;
    private bool brake;

    public float SpeedKph => body != null ? body.velocity.magnitude * 3.6f : 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (centerOfMass != null)
            body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
    }

    /// <summary>Feed values from a mobile joystick: throttle and steering in -1..1.</summary>
    public void SetInput(float throttleInput, float steeringInput, bool brakeInput)
    {
        throttle = Mathf.Clamp(throttleInput, -1f, 1f);
        steering = Mathf.Clamp(steeringInput, -1f, 1f);
        brake = brakeInput;
    }

    private void FixedUpdate()
    {
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        float accelerationValue = throttle >= 0f ? acceleration : reverseAcceleration;

        if (Mathf.Abs(forwardSpeed) < maxSpeed || Mathf.Sign(throttle) != Mathf.Sign(forwardSpeed))
            body.AddForce(transform.forward * throttle * accelerationValue, ForceMode.Acceleration);

        if (brake)
            body.AddForce(-body.velocity.normalized * braking, ForceMode.Acceleration);

        float speedFactor = Mathf.Lerp(1f, steeringAtSpeed,
            Mathf.Clamp01(body.velocity.magnitude / Mathf.Max(1f, maxSpeed)));
        float directionFactor = forwardSpeed >= -0.5f ? 1f : -1f;
        float turn = steering * steeringSpeed * speedFactor * directionFactor * Time.fixedDeltaTime;
        Quaternion rotation = Quaternion.Euler(0f, turn, 0f);
        body.MoveRotation(body.rotation * rotation);

        if (keepUpright && body.velocity.sqrMagnitude > 0.2f)
        {
            Vector3 torque = Vector3.Cross(transform.up, Vector3.up) * uprightStrength;
            body.AddTorque(torque, ForceMode.Acceleration);
        }
    }
}
