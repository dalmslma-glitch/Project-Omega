using UnityEngine;
using ProjectOmega;

/// <summary>
/// Shared driver seat for ground vehicles, helicopters and fixed-wing aircraft.
/// Owns occupant state and enables only the matching mobile control systems.
/// </summary>
[DisallowMultipleComponent]
public class VehicleSeat : MonoBehaviour
{
    [Header("Seat anchors")]
    [SerializeField] private Transform seatAnchor;
    [SerializeField] private Transform exitAnchor;

    [Header("Ground vehicle systems")]
    [SerializeField] private VehicleController vehicleController;
    [SerializeField] private VehicleMobileInput mobileInput;

    [Header("Aircraft systems")]
    [SerializeField] private HelicopterFlightController helicopterController;
    [SerializeField] private AircraftFlightController aircraftController;
    [SerializeField] private FlightMobileInput flightInput;

    [Header("Shared vehicle systems")]
    [SerializeField] private VehicleCombatInput combatInput;
    [SerializeField] private VehicleCameraRig vehicleCamera;

    private VehicleSeatInteractor occupant;
    private VehicleHealth subscribedHealth;

    public bool IsOccupied => occupant != null;
    public bool CanExit =>
        (helicopterController == null || !helicopterController.IsEmergencyDescent) &&
        (aircraftController == null || !aircraftController.IsEmergencyGlide);
    public Transform SeatAnchor => seatAnchor;
    public Transform ExitAnchor => exitAnchor;
    public VehicleController Controller => vehicleController;
    public VehicleMobileInput MobileInput => mobileInput;
    public FlightMobileInput FlightInput => flightInput;
    public VehicleCombatInput CombatInput => combatInput;
    public VehicleCameraRig CameraRig => vehicleCamera;

    public float AltitudeMeters => VehicleRoot != null ? VehicleRoot.position.y : 0f;
    public float AfterburnerFuel01 => aircraftController != null
        ? aircraftController.AfterburnerFuel01 : 0f;
    public bool IsAfterburnerActive => aircraftController != null &&
        aircraftController.IsAfterburnerActive;

    public float SpeedKph
    {
        get
        {
            if (vehicleController != null) return vehicleController.SpeedKph;
            if (helicopterController != null) return helicopterController.HorizontalSpeedKph;
            if (aircraftController != null) return aircraftController.SpeedKph;
            return 0f;
        }
    }

    public Transform VehicleRoot
    {
        get
        {
            if (vehicleController != null) return vehicleController.transform;
            if (helicopterController != null) return helicopterController.transform;
            if (aircraftController != null) return aircraftController.transform;
            return null;
        }
    }

    public bool CanOccupy =>
        (vehicleController != null && mobileInput != null) ||
        (flightInput != null && (helicopterController != null || aircraftController != null));

    private void Awake()
    {
        if (vehicleController == null) vehicleController = GetComponentInParent<VehicleController>();
        if (mobileInput == null && vehicleController != null)
            mobileInput = vehicleController.GetComponent<VehicleMobileInput>();

        if (helicopterController == null)
            helicopterController = GetComponentInParent<HelicopterFlightController>();
        if (aircraftController == null)
            aircraftController = GetComponentInParent<AircraftFlightController>();
        if (flightInput == null)
        {
            if (helicopterController != null)
                flightInput = helicopterController.GetComponent<FlightMobileInput>();
            if (flightInput == null && aircraftController != null)
                flightInput = aircraftController.GetComponent<FlightMobileInput>();
        }

        if (combatInput == null && VehicleRoot != null)
            combatInput = VehicleRoot.GetComponent<VehicleCombatInput>();
        if (vehicleCamera == null)
            vehicleCamera = GetComponentInChildren<VehicleCameraRig>(true);

        ClearAllInputs();
        if (mobileInput != null) mobileInput.enabled = false;
        if (flightInput != null) flightInput.enabled = false;
        if (combatInput != null) combatInput.enabled = false;
        if (vehicleCamera != null) vehicleCamera.enabled = false;

        subscribedHealth = GetComponent<VehicleHealth>();
        if (subscribedHealth == null && VehicleRoot != null)
            subscribedHealth = VehicleRoot.GetComponentInParent<VehicleHealth>();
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
        if (occupant != null)
        {
            bool needsEmergencyLanding =
                (helicopterController != null && !helicopterController.IsSafelyLanded) ||
                (aircraftController != null && !aircraftController.IsSafelyLanded);

            if (needsEmergencyLanding)
            {
                // Do not eject the pilot in the air. The helicopter autorotates
                // down, while the fixed-wing aircraft performs a controlled glide.
                if (helicopterController != null) helicopterController.BeginEmergencyDescent();
                if (aircraftController != null) aircraftController.BeginEmergencyGlide();

                if (flightInput != null)
                {
                    flightInput.SetControlsEnabled(false);
                    flightInput.enabled = false;
                }
                if (combatInput != null)
                {
                    combatInput.SetControlsEnabled(false);
                    combatInput.enabled = false;
                }
                if (mobileInput != null)
                {
                    mobileInput.ReleaseAll();
                    mobileInput.enabled = false;
                }
                return;
            }

            occupant.ExitVehicle();
        }
        else
        {
            ClearAllInputs();
            if (mobileInput != null) mobileInput.enabled = false;
            if (flightInput != null) flightInput.enabled = false;
            if (combatInput != null) combatInput.enabled = false;
            if (vehicleCamera != null) vehicleCamera.enabled = false;
        }
    }

    public bool TryClaim(VehicleSeatInteractor player)
    {
        VehicleHealth health = subscribedHealth;
        if (player == null || occupant != null || seatAnchor == null ||
            exitAnchor == null || !CanOccupy ||
            (health != null && health.IsDisabled))
            return false;

        occupant = player;
        if (mobileInput != null) mobileInput.enabled = true;
        if (flightInput != null)
        {
            flightInput.SetControlsEnabled(true);
            flightInput.enabled = true;
        }
        if (combatInput != null)
        {
            combatInput.SetControlsEnabled(true);
            combatInput.enabled = true;
        }
        if (vehicleCamera != null) vehicleCamera.enabled = true;
        return true;
    }

    public void Release(VehicleSeatInteractor player)
    {
        if (occupant != player) return;

        ClearAllInputs();
        if (mobileInput != null) mobileInput.enabled = false;
        if (flightInput != null)
        {
            flightInput.SetControlsEnabled(false);
            flightInput.enabled = false;
        }
        if (combatInput != null)
        {
            combatInput.SetControlsEnabled(false);
            combatInput.enabled = false;
        }
        if (vehicleCamera != null)
        {
            vehicleCamera.ClearLookInput();
            vehicleCamera.enabled = false;
        }
        occupant = null;
    }

    private void ClearAllInputs()
    {
        mobileInput?.ReleaseAll();
        vehicleController?.ClearInput();
        flightInput?.SetControlsEnabled(false);
        combatInput?.ClearTurretAim();
        combatInput?.SetControlsEnabled(false);
    }

    private void OnDisable()
    {
        if (occupant != null)
            occupant.ExitVehicle();
        else
        {
            ClearAllInputs();
            if (mobileInput != null) mobileInput.enabled = false;
            if (flightInput != null) flightInput.enabled = false;
            if (combatInput != null) combatInput.enabled = false;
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
