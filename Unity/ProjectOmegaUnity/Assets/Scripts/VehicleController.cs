using UnityEngine;
using ProjectOmega;

/// <summary>
/// Arcade-style ground vehicle foundation. Requires a Rigidbody.
/// This is intentionally not a WheelCollider suspension simulation.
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
    [SerializeField] private VehicleHealth vehicleHealth;
    private float throttle;
    private float steering;
    private bool brake;

    public float SpeedKph => body != null ? body.velocity.magnitude * 3.6f : 0f;
    public float ForwardSpeed => body != null ? Vector3.Dot(body.velocity, transform.forward) : 0f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (vehicleHealth == null) vehicleHealth = GetComponent<VehicleHealth>();
        if (centerOfMass != null)
            body.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);
    }

    /// <summary>Feed throttle and steering values in the -1..1 range.</summary>
    public void SetInput(float throttleInput, float steeringInput, bool brakeInput)
    {
        SetThrottle(throttleInput);
        SetSteering(steeringInput);
        SetBrake(brakeInput);
    }

    public void SetThrottle(float value) => throttle = Mathf.Clamp(value, -1f, 1f);
    public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
    public void SetBrake(bool value) => brake = value;

    public void ClearInput()
    {
        throttle = 0f;
        steering = 0f;
        brake = false;
    }

    private void FixedUpdate()
    {
        if (vehicleHealth != null && vehicleHealth.IsDisabled)
        {
            ClearInput();
            body.velocity = Vector3.MoveTowards(body.velocity, Vector3.zero, braking * Time.fixedDeltaTime);
            body.angularVelocity = Vector3.MoveTowards(body.angularVelocity, Vector3.zero, braking * Time.fixedDeltaTime);
            return;
        }

        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        float accelerationValue = throttle >= 0f ? acceleration : reverseAcceleration;

        if (Mathf.Abs(forwardSpeed) < maxSpeed || Mathf.Sign(throttle) != Mathf.Sign(forwardSpeed))
            body.AddForce(transform.forward * throttle * accelerationValue, ForceMode.Acceleration);

        if (brake && body.velocity.sqrMagnitude > 0.01f)
            body.AddForce(-body.velocity.normalized * braking, ForceMode.Acceleration);

        // Keep the arcade vehicle from accelerating beyond its configured ground speed.
        Vector3 planarVelocity = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        if (planarVelocity.sqrMagnitude > maxSpeed * maxSpeed && maxSpeed > 0f)
        {
            Vector3 limitedVelocity = planarVelocity.normalized * maxSpeed;
            body.velocity += limitedVelocity - planarVelocity;
        }

        float speedFactor = Mathf.Lerp(1f, steeringAtSpeed,
            Mathf.Clamp01(planarVelocity.magnitude / Mathf.Max(1f, maxSpeed)));
        float directionFactor = forwardSpeed >= -0.5f ? 1f : -1f;
        float turn = steering * steeringSpeed * speedFactor * directionFactor * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, turn, 0f));

        if (keepUpright && body.velocity.sqrMagnitude > 0.2f)
        {
            Vector3 correctionTorque = Vector3.Cross(transform.up, Vector3.up) * uprightStrength;
            body.AddTorque(correctionTorque, ForceMode.Acceleration);
        }
    }

    private void OnDisable() => ClearInput();
}
