using UnityEngine;

public class ThirdPersonAimCamera : MonoBehaviour
{
    [Header("Camera")]
    public Camera playerCamera;
    public Transform normalViewAnchor;
    public Transform aimViewAnchor;
    public float normalFieldOfView = 65f;
    public float aimFieldOfView = 45f;
    [Range(1f, 20f)] public float zoomSpeed = 10f;

    [Header("Optic magnification")]
    public float[] opticMagnifications = { 1f, 2f, 4f, 6f, 8f };
    public int selectedOpticIndex = 2;
    public float baseOpticFieldOfView = 45f;

    public bool IsAiming { get; private set; }

    private void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        ApplyOpticIndex();
    }

    private void LateUpdate()
    {
        if (playerCamera == null) return;

        Transform anchor = IsAiming && aimViewAnchor != null
            ? aimViewAnchor : normalViewAnchor;

        if (anchor != null)
        {
            transform.position = Vector3.Lerp(transform.position, anchor.position,
                Time.deltaTime * zoomSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, anchor.rotation,
                Time.deltaTime * zoomSpeed);
        }

        float targetFov = IsAiming ? baseOpticFieldOfView : normalFieldOfView;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFov,
            Time.deltaTime * zoomSpeed);
    }

    public void SetAiming(bool aiming)
    {
        IsAiming = aiming;
    }

    public void ToggleAiming()
    {
        IsAiming = !IsAiming;
    }

    public void SelectNextOptic()
    {
        if (opticMagnifications == null || opticMagnifications.Length == 0) return;
        selectedOpticIndex = (selectedOpticIndex + 1) % opticMagnifications.Length;
        ApplyOpticIndex();
    }

    public void SelectOptic(int index)
    {
        if (opticMagnifications == null || opticMagnifications.Length == 0) return;
        selectedOpticIndex = Mathf.Clamp(index, 0, opticMagnifications.Length - 1);
        ApplyOpticIndex();
    }

    private void ApplyOpticIndex()
    {
        if (opticMagnifications == null || opticMagnifications.Length == 0) return;
        float magnification = Mathf.Max(1f, opticMagnifications[
            Mathf.Clamp(selectedOpticIndex, 0, opticMagnifications.Length - 1)]);
        baseOpticFieldOfView = Mathf.Clamp(60f / magnification, 6f, 60f);
    }
}
