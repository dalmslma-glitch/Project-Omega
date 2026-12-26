using UnityEngine;
using ProjectOmega;

/// <summary>
/// One enterable driver seat for a ground vehicle.
/// Place this on the vehicle root and assign the seat and exit anchors.
/// </summary>
[DisallowMultipleComponent]
public class VehicleSeat : MonoBehaviour
{
    [Header("Seat anchors")]
    [SerializeField] private Transform seatAnchor;
    [SerializeField] private Transform exitAnchor;

    [Header("Vehicle systems")]
    [SerializeField] private VehicleController vehicleController;
    [SerializeField] private VehicleMobileInput mobileInput;
    [SerializeField] private VehicleCameraRig vehicleCamera;

    private VehicleSeatInteractor occupant;
    private VehicleHealth subscribedHealth;

    public bool IsOccupied => occupant != null;
    public Transform SeatAnchor => seatAnchor;
    public Transform ExitAnchor => exitAnchor;
    public VehicleController Controller => vehicleController;
    public VehicleMobileInput MobileInput => mobileInput;
    public VehicleCameraRig CameraRig => vehicleCamera;

    private void Awake()
    {
        if (vehicleController == null)
            vehicleController = GetComponentInParent<VehicleController>();
        if (mobileInput == null && vehicleController != null)
            mobileInput = vehicleController.GetComponent<VehicleMobileInput>();
        if (vehicleCamera == null)
            vehicleCamera = GetComponentInChildren<VehicleCameraRig>(true);

        if (mobileInput != null)
        {
            mobileInput.ReleaseAll();
            mobileInput.enabled = false;
        }

        subscribedHealth = vehicleController != null
            ? vehicleController.GetComponentInParent<VehicleHealth>()
            : null;
        if (subscribedHealth != null)
            subscribedHealth.DisabledEvent.AddListener(HandleVehicleDisabled);
    }

    private void OnDestroy()
    {
        if (subscribedHealth != null)
            subscribedHealth.DisabledEvent.RemoveListener(HandleVehicleDisabled);
    }

    private void HandleVehicleDisabled()
    {
        // A disabled vehicle must not leave its driver trapped or keep
        // accepting mobile input. ExitVehicle also releases this seat.
        if (occupant != null)
            occupant.ExitVehicle();
        else
        {
            mobileInput?.ReleaseAll();
            vehicleController?.ClearInput();
            if (mobileInput != null) mobileInput.enabled = false;
            if (vehicleCamera != null) vehicleCamera.enabled = false;
        }
    }

    public bool TryClaim(VehicleSeatInteractor player)
    {
        VehicleHealth health = vehicleController != null
            ? vehicleController.GetComponentInParent<VehicleHealth>()
            : null;

        if (player == null || occupant != null || seatAnchor == null ||
            exitAnchor == null || vehicleController == null ||
            (health != null && health.IsDisabled))
            return false;

        occupant = player;
        if (mobileInput != null) mobileInput.enabled = true;
        if (vehicleCamera != null) vehicleCamera.enabled = true;
        return true;
    }

    public void Release(VehicleSeatInteractor player)
    {
        if (occupant != player) return;

        if (mobileInput != null)
        {
            mobileInput.ReleaseAll();
            mobileInput.enabled = false;
        }

        vehicleController?.ClearInput();
        if (vehicleCamera != null) vehicleCamera.enabled = false;
        occupant = null;
    }

    private void OnDisable()
    {
        // If the vehicle or seat is disabled while occupied, return the player
        // to the exit anchor and release the seat instead of leaving a stale owner.
        if (occupant != null)
            occupant.ExitVehicle();
        else
        {
            mobileInput?.ReleaseAll();
            vehicleController?.ClearInput();
            if (mobileInput != null) mobileInput.enabled = false;
            if (vehicleCamera != null) vehicleCamera.enabled = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (seatAnchor != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(seatAnchor.position, 0.22f);
        }

        if (exitAnchor != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(exitAnchor.position, 0.28f);
        }
    }
}
