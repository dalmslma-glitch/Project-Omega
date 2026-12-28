using UnityEngine;

/// <summary>
/// Routes shared on-screen vehicle buttons to whichever vehicle the player
/// currently occupies. Ground, tank and aircraft controls never drive an
/// unoccupied vehicle.
/// </summary>
[DisallowMultipleComponent]
public sealed class VehicleSeatControlRouter : MonoBehaviour
{
    [SerializeField] private VehicleSeatInteractor seatInteractor;

    private VehicleSeat ActiveSeat =>
        seatInteractor != null && seatInteractor.IsInsideVehicle
            ? seatInteractor.CurrentSeat : null;

    public void SetSeatInteractor(VehicleSeatInteractor interactor) =>
        seatInteractor = interactor;

    public void AccelerateDown() => ActiveSeat?.MobileInput?.AccelerateDown();
    public void AccelerateUp() => ActiveSeat?.MobileInput?.AccelerateUp();
    public void ReverseDown() => ActiveSeat?.MobileInput?.ReverseDown();
    public void ReverseUp() => ActiveSeat?.MobileInput?.ReverseUp();
    public void SteerLeftDown() => ActiveSeat?.MobileInput?.LeftDown();
    public void SteerLeftUp() => ActiveSeat?.MobileInput?.LeftUp();
    public void SteerRightDown() => ActiveSeat?.MobileInput?.RightDown();
    public void SteerRightUp() => ActiveSeat?.MobileInput?.RightUp();
    public void BrakeDown() => ActiveSeat?.MobileInput?.BrakeDown();
    public void BrakeUp() => ActiveSeat?.MobileInput?.BrakeUp();

    public void FirePrimary() => ActiveSeat?.CombatInput?.FirePrimary();
    public void FireSecondary() => ActiveSeat?.CombatInput?.FireSecondary();
    public void ReloadPrimary() => ActiveSeat?.CombatInput?.ReloadPrimary();

    public void HoldAscend() => ActiveSeat?.FlightInput?.HoldAscend();
    public void HoldDescend() => ActiveSeat?.FlightInput?.HoldDescend();
    public void HoldThrottle() => ActiveSeat?.FlightInput?.HoldThrottle();
    public void HoldAfterburner() => ActiveSeat?.FlightInput?.HoldAfterburner();
    public void ReleaseAfterburner() => ActiveSeat?.FlightInput?.ReleaseAfterburner();
    public void ReleaseFlightVerticalOrThrottle() =>
        ActiveSeat?.FlightInput?.ReleaseVerticalOrThrottle();

    public void YawLeftDown() => ActiveSeat?.FlightInput?.SetYaw(-1f);
    public void YawRightDown() => ActiveSeat?.FlightInput?.SetYaw(1f);
    public void YawRelease() => ActiveSeat?.FlightInput?.SetYaw(0f);
}
