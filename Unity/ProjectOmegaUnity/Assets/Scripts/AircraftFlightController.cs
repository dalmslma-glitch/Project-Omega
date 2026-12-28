using UnityEngine;

/// <summary>
/// Fixed-wing arcade flight controller with an engine-out glide state.
/// The pilot remains aboard until a controlled ground roll has slowed enough
/// for safe dismount after critical aircraft failure.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class AircraftFlightController : MonoBehaviour
{
    [Header("Engine")]
    [SerializeField, Min(0f)] private float thrustAcceleration = 22f;
    [SerializeField, Min(0f)] private float maximumSpeed = 95f;
    [SerializeField, Min(0f)] private float minimumLiftSpeed = 12f;

    [Header("Jet afterburner")]
    [SerializeField, Min(0f)] private float afterburnerAcceleration = 28f;
    [SerializeField, Min(0f)] private float afterburnerMaximumSpeed = 150f;
    [SerializeField, Min(0.1f)] private float afterburnerFuelCapacity = 16f;
    [SerializeField, Min(0f)] private float afterburnerRechargePerSecond = 3f;

    [Header("Aerodynamics")]
    [SerializeField, Min(0f)] private float liftAcceleration = 0.035f;
    [SerializeField, Min(0f)] private float pitchTorque = 22f;
    [SerializeField, Min(0f)] private float rollTorque = 28f;
    [SerializeField, Min(0f)] private float yawTorque = 10f;
    [SerializeField, Min(0f)] private float angularDamping = 2f;

    [Header("Emergency glide")]
    [SerializeField, Min(0.1f)] private float targetGlideDescentSpeed = 3f;
    [SerializeField, Min(0.1f)] private float glideVerticalGain = 2.8f;
    [SerializeField, Min(0f)] private float glideDrag = 0.1f;
    [SerializeField, Min(0f)] private float groundRollDamping = 3.8f;
    [SerializeField, Min(0f)] private float groundAngularDamping = 4f;
    [SerializeField, Min(0.1f)] private float safeLandingClearance = 0.25f;
    [SerializeField, Min(0.1f)] private float safeLandingSpeed = 3.5f;
    [SerializeField, Min(0.1f)] private float safeLandingVerticalSpeed = 1.2f;
    [SerializeField] private LayerMask groundLayers = ~0;

    private Rigidbody body;
    private Collider bodyCollider;
    private float throttle;
    private float pitch;
    private float roll;
    private float yaw;
    private bool controlsEnabled;
    private bool emergencyGlide;
    private bool afterburnerRequested;
    private float afterburnerFuel;

    public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
    public float AfterburnerFuel01 => afterburnerFuelCapacity <= 0f ? 0f :
        Mathf.Clamp01(afterburnerFuel / afterburnerFuelCapacity);
    public bool IsAfterburnerActive => controlsEnabled && afterburnerRequested &&
        afterburnerFuel > 0f && !emergencyGlide;
    public bool IsEmergencyGlide => emergencyGlide;
    public bool IsSafelyLanded => IsGroundContact &&
        Mathf.Abs(Vector3.Dot(body.velocity, Vector3.up)) <= safeLandingVerticalSpeed &&
        Vector3.ProjectOnPlane(body.velocity, Vector3.up).magnitude <= safeLandingSpeed &&
        Vector3.Angle(transform.up, Vector3.up) <= 18f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        bodyCollider = GetComponent<Collider>();
        body.useGravity = true;
        afterburnerFuel = afterburnerFuelCapacity;
    }

    public void SetFlightInput(float throttleInput, float pitchInput, float rollInput, float yawInput)
    {
        if (!controlsEnabled || emergencyGlide) return;
        throttle = Mathf.Clamp01(throttleInput);
        pitch = Mathf.Clamp(pitchInput, -1f, 1f);
        roll = Mathf.Clamp(rollInput, -1f, 1f);
        yaw = Mathf.Clamp(yawInput, -1f, 1f);
    }

    public void SetAfterburner(bool held)
    {
        afterburnerRequested = held && controlsEnabled && !emergencyGlide;
    }

    public void SetControlsEnabled(bool enabled)
    {
        controlsEnabled = enabled && !emergencyGlide;
        if (!controlsEnabled) ClearInput();
    }

    public void ClearInput()
    {
        throttle = pitch = roll = yaw = 0f;
        afterburnerRequested = false;
    }

    /// <summary>Starts a pilot-independent controlled engine-out glide and landing.</summary>
    public void BeginEmergencyGlide()
    {
        if (body == null || IsSafelyLanded)
        {
            emergencyGlide = false;
            return;
        }

        emergencyGlide = true;
        controlsEnabled = false;
        ClearInput();
    }

    private void FixedUpdate()
    {
        if (body == null) return;

        if (emergencyGlide)
        {
            RunEmergencyGlide();
            return;
        }

        if (!controlsEnabled) return;

        float speed = body.velocity.magnitude;
        bool boostActive = IsAfterburnerActive;
        body.AddForce(transform.forward * throttle * thrustAcceleration, ForceMode.Acceleration);
        if (boostActive)
        {
            body.AddForce(transform.forward * afterburnerAcceleration, ForceMode.Acceleration);
            afterburnerFuel = Mathf.Max(0f, afterburnerFuel - Time.fixedDeltaTime);
            if (afterburnerFuel <= 0f) afterburnerRequested = false;
        }
        else if (!afterburnerRequested && afterburnerRechargePerSecond > 0f)
        {
            afterburnerFuel = Mathf.Min(afterburnerFuelCapacity,
                afterburnerFuel + afterburnerRechargePerSecond * Time.fixedDeltaTime);
        }

        float liftFactor = Mathf.Clamp01((speed - minimumLiftSpeed) /
            Mathf.Max(1f, minimumLiftSpeed));
        body.AddForce(transform.up * speed * liftAcceleration * liftFactor,
            ForceMode.Acceleration);

        body.AddTorque(transform.right * pitch * pitchTorque, ForceMode.Acceleration);
        body.AddTorque(-transform.forward * roll * rollTorque, ForceMode.Acceleration);
        body.AddTorque(transform.up * yaw * yawTorque, ForceMode.Acceleration);
        body.AddTorque(-body.angularVelocity * angularDamping, ForceMode.Acceleration);

        float speedLimit = boostActive ? Mathf.Max(maximumSpeed, afterburnerMaximumSpeed) : maximumSpeed;
        if (speedLimit > 0f && body.velocity.sqrMagnitude > speedLimit * speedLimit)
            body.velocity = body.velocity.normalized * speedLimit;
    }

    private void RunEmergencyGlide()
    {
        Vector3 horizontal = Vector3.ProjectOnPlane(body.velocity, Vector3.up);

        if (IsGroundContact)
        {
            body.velocity = Vector3.MoveTowards(body.velocity, Vector3.zero,
                groundRollDamping * Time.fixedDeltaTime);
            body.angularVelocity = Vector3.MoveTowards(body.angularVelocity,
                Vector3.zero, groundAngularDamping * Time.fixedDeltaTime);
            Vector3 groundLevelTorque = Vector3.Cross(transform.up, Vector3.up);
            body.AddTorque(groundLevelTorque * 5f, ForceMode.Acceleration);

            if (IsSafelyLanded)
            {
                body.velocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                emergencyGlide = false;
            }
            return;
        }

        float speed = body.velocity.magnitude;
        float liftFactor = Mathf.Clamp01((speed - minimumLiftSpeed) /
            Mathf.Max(1f, minimumLiftSpeed));
        float aerodynamicLift = speed * liftAcceleration * liftFactor;
        float verticalSpeed = Vector3.Dot(body.velocity, Vector3.up);
        float verticalCorrection = (-Mathf.Abs(targetGlideDescentSpeed) - verticalSpeed) *
            glideVerticalGain;

        body.AddForce(Vector3.up *
            (Physics.gravity.magnitude + verticalCorrection - aerodynamicLift),
            ForceMode.Acceleration);
        body.AddForce(-horizontal * glideDrag, ForceMode.Acceleration);

        // Keep the airframe broadly wings-level without imposing a sudden
        // snap that could destabilize the glide.
        Vector3 levelTorque = Vector3.Cross(transform.up, Vector3.up);
        body.AddTorque(levelTorque * 5f, ForceMode.Acceleration);
        body.AddTorque(-body.angularVelocity * groundAngularDamping,
            ForceMode.Acceleration);
    }

    private bool IsGroundContact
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
            float rayLength = distanceAboveBottom + safeLandingClearance + 0.4f;
            RaycastHit[] hits = Physics.RaycastAll(origin, Vector3.down, rayLength,
                groundLayers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider == null || hit.transform == transform ||
                    hit.transform.IsChildOf(transform))
                    continue;

                float clearance = hit.distance - distanceAboveBottom;
                return clearance <= safeLandingClearance && clearance >= -0.15f;
            }
            return false;
        }
    }

    private void OnDisable() => ClearInput();
}
