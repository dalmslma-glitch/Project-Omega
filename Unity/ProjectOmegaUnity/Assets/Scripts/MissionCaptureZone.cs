using UnityEngine;
using ProjectOmega;

/// <summary>
/// Capture/arrival zone that accepts a Player-tagged collider or an occupied vehicle.
/// Objective IDs are de-duplicated by MissionDirector.
/// </summary>
[RequireComponent(typeof(Collider))]
public class MissionCaptureZone : MonoBehaviour
{
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private string objectiveId = "capture_zone_01";
    [SerializeField] private bool acceptPlayer = true;
    [SerializeField] private bool acceptOccupiedVehicle = true;
    [SerializeField] private bool oneTime = true;
    [SerializeField] private string requiredVehicleTag = "";

    private bool captured;

    private void Reset()
    {
        Collider trigger = GetComponent<Collider>();
        if (trigger != null) trigger.isTrigger = true;
    }

    private void Awake()
    {
        if (missionDirector == null)
            missionDirector = FindObjectOfType<MissionDirector>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (captured && oneTime) return;

        bool accepted = acceptPlayer && other.CompareTag("Player");

        if (!accepted && acceptOccupiedVehicle)
        {
            VehicleSeat seat = other.GetComponentInParent<VehicleSeat>();
            if (seat != null && seat.IsOccupied)
            {
                Transform vehicleRoot = seat.Controller != null
                    ? seat.Controller.transform.root
                    : seat.transform.root;
                accepted = string.IsNullOrEmpty(requiredVehicleTag) ||
                    HasTagSafely(vehicleRoot.gameObject, requiredVehicleTag);
            }
        }

        if (!accepted) return;

        captured = true;
        if (missionDirector != null)
            missionDirector.CompleteObjective(objectiveId);
    }

    public void ResetCapture()
    {
        captured = false;
    }
}

    private static bool HasTagSafely(GameObject target, string tag)
    {
        try { return target.CompareTag(tag); }
        catch (UnityException) { return false; }
    }
