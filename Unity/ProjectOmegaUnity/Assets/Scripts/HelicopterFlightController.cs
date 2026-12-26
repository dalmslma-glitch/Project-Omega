using UnityEngine;

/// <summary>
/// Rigidbody-based arcade helicopter flight foundation.
/// Inputs are normalized -1..1 and should be fed by a mobile UI bridge.
/// Requires a Rigidbody with gravity enabled.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class HelicopterFlightController : MonoBehaviour
{
    [Header("Lift")]
    [SerializeField, Min(0f)] private float liftAcceleration = 18f;
    [SerializeField, Min(0f)] private float verticalDamping = 2.5f;
    [SerializeField, Min(0f)] private float maximumClimbSpeed = 12f;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float forwardAcceleration = 9f;
    [SerializeField, Min(0f)] private float sideAcceleration = 7f;
    [SerializeField, Min(0f)] private float maximumHorizontalSpeed = 28f;

    [Header("Rotation")]
    [SerializeField, Min(0f)] private float pitchRate = 55f;
    [SerializeField, Min(0f)] private float rollRate = 65f;
    [SerializeField, Min(0f)] private float yawRate = 55f;
    [SerializeField, Min(0f)] private float autoLevelStrength = 3f;

    private Rigidbody body;
    private float collective;
    private float pitch;
    private float roll;
    private float yaw;
    private bool controlsEnabled = true;

    public float HorizontalSpeedKph =>
        body == null ? 0f : Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = true;
    }

    /// <summary>Set collective, pitch, roll and yaw in the -1..1 range.</summary>
    public void SetFlightInput(float lift, float pitchInput, float rollInput, float yawInput)
    {
        collective = Mathf.Clamp(lift, -1f, 1f);
        pitch = Mathf.Clamp(pitchInput, -1f, 1f);
        roll = Mathf.Clamp(rollInput, -1f, 1f);
        yaw = Mathf.Clamp(yawInput, -1f, 1f);
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled;
        if (!enabled) ClearInput();
    }

    public void ClearInput()
    {
        collective = pitch = roll = yaw = 0f;
    }

    private void FixedUpdate()
    {
        if (!controlsEnabled || body == null) return;

        float verticalSpeed = Vector3.Dot(body.velocity, Vector3.up);
        float lift = Physics.gravity.magnitude + collective * liftAcceleration
                     - verticalSpeed * verticalDamping;

        if (verticalSpeed >= maximumClimbSpeed && lift > Physics.gravity.magnitude)
            lift = Physics.gravity.magnitude;
        body.AddForce(Vector3.up * lift, ForceMode.Acceleration);

        Vector3 localVelocity = transform.InverseTransformDirection(body.velocity);
        body.AddForce(transform.forward * (pitch * forwardAcceleration), ForceMode.Acceleration);
        body.AddForce(transform.right * (roll * sideAcceleration), ForceMode.Acceleration);

        Vector3 horizontal = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        if (horizontal.magnitude > maximumHorizontalSpeed && maximumHorizontalSpeed > 0f)
        {
            Vector3 limited = horizontal.normalized * maximumHorizontalSpeed;
            body.velocity += limited - horizontal;
        }

        Quaternion commandedRotation = Quaternion.Euler(
            pitch * pitchRate,
            yaw * yawRate,
            -roll * rollRate);

        Vector3 desiredAngular = transform.TransformDirection(commandedRotation.eulerAngles);
        body.AddTorque(Vector3.up * yaw * yawRate, ForceMode.Acceleration);

        // Gentle righting torque keeps the aircraft controllable without removing pilot input.
        Vector3 levelTorque = Vector3.Cross(transform.up, Vector3.up) * autoLevelStrength;
        body.AddTorque(levelTorque, ForceMode.Acceleration);
    }

    private void OnDisable() => ClearInput();
}
