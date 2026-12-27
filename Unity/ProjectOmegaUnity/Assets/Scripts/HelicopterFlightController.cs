using UnityEngine;

/// <summary>
/// Rigidbody-based helicopter controller with a pilot-independent emergency
/// descent state. Loss of engine/vehicle health does not instantly eject the
/// pilot; the rotorcraft levels and descends until stable ground contact.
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

    [Header("Emergency landing")]
    [SerializeField, Min(0.1f)] private float emergencyTargetDescentSpeed = 2.2f;
    [SerializeField, Min(0.1f)] private float emergencyVerticalGain = 4.5f;
    [SerializeField, Min(0.1f)] private float emergencyHorizontalDamping = 1.8f;
    [SerializeField, Min(0.1f)] private float emergencyAngularDamping = 3f;
    [SerializeField, Min(0.1f)] private float safeLandingClearance = 0.22f;
    [SerializeField, Min(0.1f)] private float safeLandingVerticalSpeed = 1.1f;
    [SerializeField, Min(0.1f)] private float safeLandingHorizontalSpeed = 2f;
    [SerializeField] private LayerMask groundLayers = ~0;

    private Rigidbody body;
    private Collider bodyCollider;
    private float collective;
    private float pitch;
    private float roll;
    private float yaw;
    private bool controlsEnabled;
    private bool emergencyDescent;

    public float HorizontalSpeedKph =>
        body == null ? 0f : Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude * 3.6f;

    public bool IsEmergencyDescent => emergencyDescent;
    public bool IsSafelyLanded => IsGrounded &&
        Mathf.Abs(Vector3.Dot(body.velocity, Vector3.up)) <= safeLandingVerticalSpeed &&
        Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude <= safeLandingHorizontalSpeed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<Collider>();
        body.useGravity = true;
    }

    /// <summary>Set collective, pitch, roll and yaw in the -1..1 range.</summary>
    public void SetFlightInput(float lift, float pitchInput, float rollInput, float yawInput)
    {
        if (!controlsEnabled || emergencyDescent) return;
        collective = Mathf.Clamp(lift, -1f, 1f);
        pitch = Mathf.Clamp(pitchInput, -1f, 1f);
        roll = Mathf.Clamp(rollInput, -1f, 1f);
        yaw = Mathf.Clamp(yawInput, -1f, 1f);
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled && !emergencyDescent;
        if (!controlsEnabled) ClearInput();
    }

    public void ClearInput()
    {
        collective = pitch = roll = yaw = 0f;
    }

    /// <summary>Initiates a pilot-independent controlled descent after critical failure.</summary>
    public void BeginEmergencyDescent()
    {
        if (body == null || IsSafelyLanded)
        {
            emergencyDescent = false;
            return;
        }

        emergencyDescent = true;
        controlsEnabled = false;
        ClearInput();
    }

    private void FixedUpdate()
    {
        if (body == null) return;

        if (emergencyDescent)
        {
            RunEmergencyDescent();
            return;
        }

        if (!controlsEnabled) return;

        float verticalSpeed = Vector3.Dot(body.velocity, Vector3.up);
        float lift = Physics.gravity.magnitude + collective * liftAcceleration
                     - verticalSpeed * verticalDamping;

        if (verticalSpeed >= maximumClimbSpeed && lift > Physics.gravity.magnitude)
            lift = Physics.gravity.magnitude;
        body.AddForce(Vector3.up * lift, ForceMode.Acceleration);

        body.AddForce(transform.forward * (pitch * forwardAcceleration), ForceMode.Acceleration);
        body.AddForce(transform.right * (roll * sideAcceleration), ForceMode.Acceleration);

        Vector3 horizontal = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        if (horizontal.magnitude > maximumHorizontalSpeed && maximumHorizontalSpeed > 0f)
        {
            Vector3 limited = horizontal.normalized * maximumHorizontalSpeed;
            body.velocity += limited - horizontal;
        }

        body.AddTorque(transform.right * (pitch * pitchRate), ForceMode.Acceleration);
        body.AddTorque(-transform.forward * (roll * rollRate), ForceMode.Acceleration);
        body.AddTorque(Vector3.up * yaw * yawRate, ForceMode.Acceleration);
        body.AddTorque(Vector3.Cross(transform.up, Vector3.up) * autoLevelStrength,
            ForceMode.Acceleration);
    }

    private void RunEmergencyDescent()
    {
        float verticalSpeed = Vector3.Dot(body.velocity, Vector3.up);

        if (IsGrounded)
        {
            Vector3 planar = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
            body.velocity = Vector3.MoveTowards(body.velocity, Vector3.zero,
                emergencyHorizontalDamping * Time.fixedDeltaTime);
            body.angularVelocity = Vector3.MoveTowards(body.angularVelocity,
                Vector3.zero, emergencyAngularDamping * Time.fixedDeltaTime);
            Vector3 groundLevelTorque = Vector3.Cross(transform.up, Vector3.up);
            body.AddTorque(groundLevelTorque * (autoLevelStrength + 5f),
                ForceMode.Acceleration);

            if (planar.magnitude <= safeLandingHorizontalSpeed &&
                Mathf.Abs(verticalSpeed) <= safeLandingVerticalSpeed &&
                Vector3.Angle(transform.up, Vector3.up) <= 16f)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                emergencyDescent = false;
            }
            return;
        }

        float targetVerticalSpeed = -Mathf.Abs(emergencyTargetDescentSpeed);
        float verticalCorrection = (targetVerticalSpeed - verticalSpeed) *
            emergencyVerticalGain;
        float lift = Physics.gravity.magnitude + verticalCorrection;
        body.AddForce(Vector3.up * lift, ForceMode.Acceleration);

        Vector3 horizontal = Vector3.ProjectOnPlane(body.velocity, Vector3.up);
        body.AddForce(-horizontal * emergencyHorizontalDamping, ForceMode.Acceleration);

        Vector3 levelTorque = Vector3.Cross(transform.up, Vector3.up);
        body.AddTorque(levelTorque * (autoLevelStrength + 3f), ForceMode.Acceleration);
        body.AddTorque(-body.angularVelocity * emergencyAngularDamping,
            ForceMode.Acceleration);
    }

    private bool IsGrounded
    {
        get
        {
            if (body == null) return false;

            Bounds bounds = bodyCollider != null
                ? bodyCollider.bounds
                : new Bounds(transform.position, Vector3.one);

            Vector3 origin = new Vector3(bounds.center.x, bounds.max.y + 0.2f,
                bounds.center.z);
            float distanceAboveBottom = origin.y - bounds.min.y;
            float rayLength = distanceAboveBottom + safeLandingClearance + 0.35f;
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, rayLength,
                groundLayers, QueryTriggerInteraction.Ignore);

            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null || hit.transform == transform ||
                    hit.transform.IsChildOf(transform))
                    continue;

                float clearance = hit.distance - distanceAboveBottom;
                return clearance <= safeLandingClearance &&
                    clearance >= -0.15f;
            }

            return false;
        }
    }

    private void OnDisable() => ClearInput();
}
