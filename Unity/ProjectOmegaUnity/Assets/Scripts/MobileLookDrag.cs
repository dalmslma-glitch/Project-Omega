using UnityEngine;
using UnityEngine.EventSystems;

public class MobileLookDrag : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform playerBody;
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float minPitch = -35f;
    [SerializeField] private float maxPitch = 65f;

    private float pitch;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (cameraPivot != null)
            pitch = cameraPivot.localEulerAngles.x > 180f
                ? cameraPivot.localEulerAngles.x - 360f
                : cameraPivot.localEulerAngles.x;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.delta * sensitivity;

        if (playerBody != null)
            playerBody.Rotate(Vector3.up, delta.x, Space.World);

        if (cameraPivot != null)
        {
            pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
