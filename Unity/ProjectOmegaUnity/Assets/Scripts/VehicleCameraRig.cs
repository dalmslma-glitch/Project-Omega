using UnityEngine;

/// <summary>
/// Smooth third-person follow camera for a ground vehicle.
/// Feed normalized drag/look input with SetLookInput from the mobile UI.
/// </summary>
public class VehicleCameraRig : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 4.5f, -8f);
    [SerializeField, Min(0f)] private float positionSharpness = 8f;
    [SerializeField, Min(0f)] private float rotationSharpness = 10f;
    [SerializeField] private float lookSensitivity = 120f;
    [SerializeField] private float minimumPitch = -10f;
    [SerializeField] private float maximumPitch = 55f;
    [SerializeField] private bool alignBehindTargetOnStart = true;

    private float yaw;
    private float pitch = 15f;
    private Vector2 lookInput;

    private void Start()
    {
        if (target == null) return;

        if (alignBehindTargetOnStart)
            yaw = target.eulerAngles.y;

        Vector3 angles = transform.eulerAngles;
        if (!alignBehindTargetOnStart)
            yaw = angles.y;

        pitch = Mathf.Clamp(angles.x > 180f ? angles.x - 360f : angles.x,
            minimumPitch, maximumPitch);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null) yaw = target.eulerAngles.y;
    }

    public void SetLookInput(Vector2 value)
    {
        lookInput = Vector2.ClampMagnitude(value, 1f);
    }

    public void ClearLookInput() => lookInput = Vector2.zero;

    private void LateUpdate()
    {
        if (target == null) return;

        yaw += lookInput.x * lookSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity * Time.deltaTime,
            minimumPitch, maximumPitch);

        Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = target.position + orbit * followOffset;
        float positionBlend = 1f - Mathf.Exp(-positionSharpness * Time.deltaTime);
        float rotationBlend = 1f - Mathf.Exp(-rotationSharpness * Time.deltaTime);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionBlend);
        Vector3 lookPoint = target.position + Vector3.up * 1.5f;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position,
            Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationBlend);
    }

    private void OnDisable() => ClearLookInput();
}
