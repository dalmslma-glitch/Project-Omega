using UnityEngine;

/// <summary>
/// Keeps the vehicle-only touch controls hidden while the player is on foot.
/// The component lives on the always-active mission Canvas, not the toggle root.
/// </summary>
[DisallowMultipleComponent]
public sealed class VehicleControlsVisibility : MonoBehaviour
{
    [SerializeField] private VehicleSeatInteractor seatInteractor;
    [SerializeField] private GameObject controlRoot;

    public void SetReferences(VehicleSeatInteractor interactor, GameObject root)
    {
        seatInteractor = interactor;
        controlRoot = root;
    }

    private void Update()
    {
        if (controlRoot == null) return;

        bool shouldBeVisible = seatInteractor != null &&
            seatInteractor.IsInsideVehicle;
        if (controlRoot.activeSelf != shouldBeVisible)
            controlRoot.SetActive(shouldBeVisible);
    }
}
