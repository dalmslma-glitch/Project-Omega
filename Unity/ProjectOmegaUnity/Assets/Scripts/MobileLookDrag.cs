using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Shared right-side touch surface. On foot it rotates the soldier camera;
/// in a vehicle it controls the vehicle camera and, where available,
/// aircraft attitude or tank turret aim.
/// </summary>
public class MobileLookDrag : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Transform playerBody;
    [SerializeField] private VehicleSeatInteractor vehicleSeatInteractor;
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float minPitch = -35f;
    [SerializeField] private float maxPitch = 65f;

    private float pitch;

    public void SetVehicleSeatInteractor(VehicleSeatInteractor interactor) =>
        vehicleSeatInteractor = interactor;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsDrivingVehicle()) return;

        if (cameraPivot != null)
            pitch = cameraPivot.localEulerAngles.x > 180f
                ? cameraPivot.localEulerAngles.x - 360f
                : cameraPivot.localEulerAngles.x;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta = eventData.delta * sensitivity;
        VehicleSeat seat = vehicleSeatInteractor != null
            ? vehicleSeatInteractor.CurrentSeat : null;

        if (seat != null)
        {
            if (seat.CameraRig != null)
                seat.CameraRig.SetLookInput(new Vector2(delta.x * 0.03f, -delta.y * 0.03f));

            if (seat.FlightInput != null)
                seat.FlightInput.SetAxes(-delta.y * 0.15f, delta.x * 0.15f, 0f);

            if (seat.CombatInput != null)
                seat.CombatInput.SetTurretAim(new Vector2(delta.x * 0.02f, -delta.y * 0.02f));
            return;
        }

        if (playerBody != null)
            playerBody.Rotate(Vector3.up, delta.x, Space.World);

        if (cameraPivot != null)
        {
            pitch = Mathf.Clamp(pitch - delta.y, minPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        VehicleSeat seat = vehicleSeatInteractor != null
            ? vehicleSeatInteractor.CurrentSeat : null;
        if (seat == null) return;

        if (seat.CameraRig != null) seat.CameraRig.ClearLookInput();
        if (seat.FlightInput != null) seat.FlightInput.SetAxes(0f, 0f, 0f);
        if (seat.CombatInput != null) seat.CombatInput.SetTurretAim(Vector2.zero);
    }

    private bool IsDrivingVehicle() =>
        vehicleSeatInteractor != null && vehicleSeatInteractor.IsInsideVehicle;
}
