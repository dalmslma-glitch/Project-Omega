using UnityEngine;
using ProjectOmega;

/// <summary>
/// Completes a uniquely identified mission objective when a configured vehicle is disabled.
/// Place this on the same object as VehicleHealth or assign the target explicitly.
/// </summary>
[DisallowMultipleComponent]
public class VehicleDestroyedMissionObjective : MonoBehaviour
{
    [SerializeField] private VehicleHealth targetVehicle;
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private string objectiveId = "destroy_vehicle_01";

    private bool subscribed;

    private void Awake()
    {
        if (targetVehicle == null)
            targetVehicle = GetComponent<VehicleHealth>();
        if (missionDirector == null)
            missionDirector = FindObjectOfType<MissionDirector>();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void Start()
    {
        // Handles cases where another component initializes after this component.
        Subscribe();
    }

    private void Subscribe()
    {
        if (subscribed || targetVehicle == null) return;
        targetVehicle.DisabledEvent.AddListener(OnVehicleDisabled);
        subscribed = true;
    }

    private void OnVehicleDisabled()
    {
        if (missionDirector != null)
            missionDirector.CompleteObjective(objectiveId);
    }

    private void OnDisable()
    {
        if (subscribed && targetVehicle != null)
            targetVehicle.DisabledEvent.RemoveListener(OnVehicleDisabled);
        subscribed = false;
    }
}
