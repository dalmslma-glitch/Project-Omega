using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class OmegaGarageVehicleEntry
{
    public string vehicleId;
    public string displayName;
    [TextArea] public string description;
    [Min(0)] public int price;
    public bool unlockedByDefault;
    public VehicleController vehicle;
}

public class OmegaVehicleGarage : MonoBehaviour
{
    [SerializeField] private OmegaGarageVehicleEntry[] vehicles;
    [SerializeField] private VehicleController defaultVehicle;

    public UnityEvent<string> onVehicleSelected = new UnityEvent<string>();
    public UnityEvent<string> onPurchaseSucceeded = new UnityEvent<string>();
    public UnityEvent<string> onPurchaseFailed = new UnityEvent<string>();

    public string SelectedVehicleId { get; private set; }

    private void Start()
    {
        OmegaSaveSystem.Load();
        if (vehicles == null) return;

        foreach (OmegaGarageVehicleEntry entry in vehicles)
        {
            if (entry == null || string.IsNullOrEmpty(entry.vehicleId)) continue;
            if (entry.unlockedByDefault) OmegaSaveSystem.UnlockVehicle(entry.vehicleId);
            if (entry.vehicle != null) entry.vehicle.gameObject.SetActive(false);
        }

        SelectFirstOwnedVehicle();
    }

    public bool IsOwned(string vehicleId) => OmegaSaveSystem.IsVehicleOwned(vehicleId);

    public void PurchaseOrSelect(string vehicleId)
    {
        OmegaGarageVehicleEntry entry = FindEntry(vehicleId);
        if (entry == null || entry.vehicle == null)
        {
            onPurchaseFailed?.Invoke(vehicleId);
            return;
        }

        if (!OmegaSaveSystem.IsVehicleOwned(vehicleId))
        {
            if (!OmegaSaveSystem.TrySpendCurrency(Mathf.Max(0, entry.price)))
            {
                onPurchaseFailed?.Invoke(vehicleId);
                return;
            }

            OmegaSaveSystem.UnlockVehicle(vehicleId);
            onPurchaseSucceeded?.Invoke(vehicleId);
        }

        SetSelected(entry);
    }

    private void SelectFirstOwnedVehicle()
    {
        if (vehicles != null)
        {
            foreach (OmegaGarageVehicleEntry entry in vehicles)
            {
                if (entry == null || entry.vehicle == null ||
                    !OmegaSaveSystem.IsVehicleOwned(entry.vehicleId)) continue;
                SetSelected(entry);
                return;
            }
        }

        if (defaultVehicle != null)
        {
            defaultVehicle.gameObject.SetActive(true);
            SelectedVehicleId = string.Empty;
        }
    }

    private void SetSelected(OmegaGarageVehicleEntry selected)
    {
        if (vehicles != null)
        {
            foreach (OmegaGarageVehicleEntry entry in vehicles)
            {
                if (entry != null && entry.vehicle != null)
                    entry.vehicle.gameObject.SetActive(entry == selected);
            }
        }

        SelectedVehicleId = selected.vehicleId;
        onVehicleSelected?.Invoke(SelectedVehicleId);
    }

    private OmegaGarageVehicleEntry FindEntry(string vehicleId)
    {
        if (vehicles == null || string.IsNullOrEmpty(vehicleId)) return null;
        foreach (OmegaGarageVehicleEntry entry in vehicles)
            if (entry != null && entry.vehicleId == vehicleId) return entry;
        return null;
    }
}