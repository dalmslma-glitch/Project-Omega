using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Compact on-screen status for an occupied vehicle. During helicopter
/// emergency descent or fixed-wing engine-out glide it explicitly warns the
/// player to remain seated until a safe exit becomes available.
/// </summary>
[DisallowMultipleComponent]
public sealed class VehicleSeatStatusUI : MonoBehaviour
{
    [SerializeField] private VehicleSeatInteractor seatInteractor;
    [SerializeField] private Text statusText;
    [SerializeField] private CanvasGroup panel;

    private string lastMessage = string.Empty;
    private Color normalColor = Color.white;
    private Color warningColor = new Color(1f, 0.72f, 0.22f);

    private void Awake()
    {
        if (panel == null) panel = GetComponent<CanvasGroup>();
        if (statusText != null) normalColor = statusText.color;
        SetVisible(false);
    }

    public void SetReferences(VehicleSeatInteractor interactor, Text label, CanvasGroup group)
    {
        seatInteractor = interactor;
        statusText = label;
        panel = group;
    }

    private void Update()
    {
        if (seatInteractor == null || !seatInteractor.IsInsideVehicle ||
            seatInteractor.CurrentSeat == null)
        {
            lastMessage = string.Empty;
            SetVisible(false);
            return;
        }

        VehicleSeat seat = seatInteractor.CurrentSeat;
        string vehicleName = seat.VehicleRoot != null
            ? seat.VehicleRoot.name
            : "المركبة";
        string message;
        bool warning = seatInteractor.IsEmergencyLandingInProgress;

        if (warning)
        {
            message = "⚠ هبوط اضطراري جارٍ — ابق داخل المركبة";
        }
        else if (seat.VehicleRoot != null &&
            seat.VehicleRoot.name.IndexOf("Jet Fighter", System.StringComparison.OrdinalIgnoreCase) >= 0)
        {
            string boost = seat.IsAfterburnerActive ? " • حارق يعمل" : " • حارق جاهز";
            message = string.Format("المقاتلة النفاثة  •  {0:0} كم/س  •  ارتفاع {1:0} م  •  وقود الحارق {2:0}%{3}",
                seat.SpeedKph, seat.AltitudeMeters, seat.AfterburnerFuel01 * 100f, boost);
        }
        else
        {
            message = string.Format("{0}  •  {1:0} كم/س  •  جاهز للترجل",
                vehicleName, seat.SpeedKph);
        }

        if (statusText != null && message != lastMessage)
        {
            statusText.text = message;
            statusText.color = warning ? warningColor : normalColor;
            lastMessage = message;
        }

        SetVisible(true);
    }

    private void SetVisible(bool visible)
    {
        if (panel != null)
        {
            panel.alpha = visible ? 1f : 0f;
            panel.interactable = false;
            panel.blocksRaycasts = false;
        }
        else if (statusText != null)
        {
            statusText.enabled = visible;
        }
    }
}
