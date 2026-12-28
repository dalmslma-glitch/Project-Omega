using UnityEngine;
using ProjectOmega;

/// <summary>
/// Mobile-friendly enter/exit interaction for the player.
/// Wire EnterOrExit to a UI button OnClick event.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public class VehicleSeatInteractor : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField, Min(0.5f)] private float interactionRadius = 3.5f;
    [SerializeField] private LayerMask vehicleLayers = ~0;
    [SerializeField] private Transform interactionOrigin;

    [Header("Player systems")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private CharacterController characterController;
    [SerializeField] private VehicleCameraRig playerCamera;
    [SerializeField] private ThirdPersonAimCamera playerAimCamera;
    private bool originalAimCameraEnabled;

    [Header("Interaction")]
    [SerializeField] private bool requireLineOfSight = true;
    [SerializeField] private LayerMask obstructionLayers = ~0;

    private VehicleSeat currentSeat;
    private bool originalControllerEnabled;
    private bool originalMovementEnabled;
    private bool originalPlayerCameraEnabled;

    public bool IsInsideVehicle => currentSeat != null;
    public VehicleSeat CurrentSeat => currentSeat;
    public bool CanExitCurrentVehicle => currentSeat == null || currentSeat.CanExit;
    public bool IsEmergencyLandingInProgress => currentSeat != null && !currentSeat.CanExit;

    private void Awake()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
        if (playerAimCamera == null)
            playerAimCamera = GetComponentInChildren<ThirdPersonAimCamera>(true) ??
                              GetComponentInParent<ThirdPersonAimCamera>();
        if (interactionOrigin == null)
            interactionOrigin = transform;
    }

    /// <summary>Connect this method to the vehicle enter/exit touch button.</summary>
    public void EnterOrExit()
    {
        if (IsInsideVehicle) ExitVehicle();
        else TryEnterNearestVehicle();
    }

    public bool TryEnterNearestVehicle()
    {
        if (IsInsideVehicle || interactionOrigin == null) return false;

        Collider[] hits = Physics.OverlapSphere(interactionOrigin.position,
            interactionRadius, vehicleLayers, QueryTriggerInteraction.Collide);

        VehicleSeat bestSeat = null;
        float bestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            if (hit == null) continue;
            VehicleSeat seat = hit.GetComponentInParent<VehicleSeat>();
            if (seat == null || seat.IsOccupied || seat.SeatAnchor == null ||
                seat.ExitAnchor == null || !seat.CanOccupy)
                continue;

            Vector3 toSeat = seat.SeatAnchor.position - interactionOrigin.position;
            float distance = toSeat.sqrMagnitude;
            if (distance >= bestDistance) continue;

            if (requireLineOfSight && Physics.Linecast(
                interactionOrigin.position, seat.SeatAnchor.position,
                out RaycastHit obstruction, obstructionLayers,
                QueryTriggerInteraction.Ignore))
            {
                Transform hitTransform = obstruction.transform;
                Transform vehicleRoot = seat.VehicleRoot;
                bool hitPlayer = hitTransform == transform || hitTransform.IsChildOf(transform);
                bool hitVehicle = hitTransform == vehicleRoot || hitTransform.IsChildOf(vehicleRoot);
                if (!hitPlayer && !hitVehicle)
                    continue;
            }

            bestSeat = seat;
            bestDistance = distance;
        }

        return bestSeat != null && EnterVehicle(bestSeat);
    }

    public bool EnterVehicle(VehicleSeat seat)
    {
        if (seat == null || IsInsideVehicle || !seat.TryClaim(this))
            return false;

        originalControllerEnabled = characterController != null &&
            characterController.enabled;
        originalMovementEnabled = playerMovement != null &&
            playerMovement.enabled;
        originalAimCameraEnabled = playerAimCamera != null && playerAimCamera.enabled;
        originalPlayerCameraEnabled = playerCamera != null && playerCamera.enabled;

        if (playerMovement != null) playerMovement.enabled = false;
        if (playerAimCamera != null) playerAimCamera.enabled = false;
        if (characterController != null) characterController.enabled = false;

        currentSeat = seat;
        transform.SetParent(seat.SeatAnchor, false);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        if (seat.CameraRig != null)
        {
            seat.CameraRig.SetTarget(seat.VehicleRoot);
            seat.CameraRig.enabled = true;
        }

        if (playerCamera != null) playerCamera.enabled = false;
        return true;
    }

    public void ExitVehicle()
    {
        if (currentSeat == null || !currentSeat.CanExit) return;

        VehicleSeat seat = currentSeat;
        Transform exit = seat.ExitAnchor;
        Vector3 exitPosition = exit.position;
        Quaternion exitRotation = exit.rotation;

        if (!IsExitPositionClear(seat, exitPosition, exitRotation))
        {
            Debug.LogWarning("Vehicle exit blocked: waiting for a clear position.", this);
            return;
        }

        seat.Release(this);
        currentSeat = null;

        transform.SetParent(null, true);
        transform.SetPositionAndRotation(exitPosition, exitRotation);

        if (characterController != null)
            characterController.enabled = originalControllerEnabled;
        if (playerMovement != null)
            playerMovement.enabled = originalMovementEnabled;

        if (seat.CameraRig != null)
        {
            seat.CameraRig.SetTarget(transform);
            seat.CameraRig.enabled = false;
        }

        if (playerCamera != null)
        {
            playerCamera.SetTarget(transform);
            playerCamera.enabled = originalPlayerCameraEnabled;
        }
        if (playerAimCamera != null)
            playerAimCamera.enabled = originalAimCameraEnabled;
    }

    private bool IsExitPositionClear(VehicleSeat seat, Vector3 footPosition, Quaternion rotation)
    {
        float scaleY = Mathf.Abs(transform.lossyScale.y);
        float scaleXZ = Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
        float radius = (characterController != null ? characterController.radius : 0.35f) * scaleXZ;
        float height = (characterController != null ? characterController.height : 1.8f) * scaleY;
        Vector3 localCenter = characterController != null
            ? characterController.center
            : new Vector3(0f, 0.9f, 0f);
        Vector3 worldCenter = footPosition + rotation * Vector3.Scale(localCenter, transform.lossyScale);
        float halfSegment = Mathf.Max(0f, height * 0.5f - radius);
        Vector3 capsuleTop = worldCenter + rotation * Vector3.up * halfSegment;
        Vector3 capsuleBottom = worldCenter - rotation * Vector3.up * halfSegment;

        Collider[] overlaps = Physics.OverlapCapsule(
            capsuleBottom, capsuleTop, radius,
            obstructionLayers, QueryTriggerInteraction.Ignore);

        Transform vehicleRoot = seat != null ? seat.VehicleRoot : null;
        foreach (Collider overlap in overlaps)
        {
            if (overlap == null) continue;
            Transform hit = overlap.transform;
            bool belongsToPlayer = hit == transform || hit.IsChildOf(transform);
            bool belongsToVehicle = vehicleRoot != null &&
                (hit == vehicleRoot || hit.IsChildOf(vehicleRoot));
            if (!belongsToPlayer && !belongsToVehicle)
                return false;
        }

        return true;
    }

    private void OnDisable()
    {
        if (currentSeat != null)
            ExitVehicle();
    }

    private void OnDrawGizmosSelected()
    {
        Transform origin = interactionOrigin != null ? interactionOrigin : transform;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin.position, interactionRadius);
    }
}
