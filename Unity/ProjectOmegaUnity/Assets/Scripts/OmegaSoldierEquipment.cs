using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class OmegaEquipmentEntry
{
    public string itemId;
    public string slot;
    public string displayName;
    [TextArea] public string description;
    [Min(0)] public int price;
    public bool unlockedByDefault;
    public GameObject visualRoot;
}

public class OmegaSoldierEquipment : MonoBehaviour
{
    [SerializeField] private OmegaEquipmentEntry[] catalogue;
    public UnityEvent<string> onEquipmentChanged = new UnityEvent<string>();
    public UnityEvent<string> onPurchaseSucceeded = new UnityEvent<string>();
    public UnityEvent<string> onPurchaseFailed = new UnityEvent<string>();

    private void Start()
    {
        OmegaSaveSystem.Load();
        if (catalogue == null) return;

        foreach (OmegaEquipmentEntry entry in catalogue)
        {
            if (entry == null || string.IsNullOrEmpty(entry.itemId)) continue;
            if (entry.unlockedByDefault) OmegaSaveSystem.UnlockEquipment(entry.itemId);
        }

        ApplySavedEquipment();
    }

    public bool IsOwned(string itemId) => OmegaSaveSystem.IsEquipmentOwned(itemId);

    public void PurchaseOrEquip(string itemId)
    {
        OmegaEquipmentEntry entry = FindEntry(itemId);
        if (entry == null || string.IsNullOrEmpty(entry.slot))
        {
            onPurchaseFailed?.Invoke(itemId);
            return;
        }

        if (!OmegaSaveSystem.IsEquipmentOwned(itemId))
        {
            if (!OmegaSaveSystem.TrySpendCurrency(Mathf.Max(0, entry.price)))
            {
                onPurchaseFailed?.Invoke(itemId);
                return;
            }

            OmegaSaveSystem.UnlockEquipment(itemId);
            onPurchaseSucceeded?.Invoke(itemId);
        }

        if (!OmegaSaveSystem.EquipItem(entry.slot, itemId))
        {
            onPurchaseFailed?.Invoke(itemId);
            return;
        }

        ApplySlot(entry.slot, itemId);
        onEquipmentChanged?.Invoke(entry.slot);
    }

    public void ApplySavedEquipment()
    {
        if (catalogue == null) return;
        foreach (OmegaEquipmentEntry entry in catalogue)
        {
            if (entry == null || string.IsNullOrEmpty(entry.slot)) continue;
            string selected = OmegaSaveSystem.GetEquippedItem(entry.slot);
            if (string.IsNullOrEmpty(selected) && entry.unlockedByDefault)
            {
                selected = entry.itemId;
                OmegaSaveSystem.EquipItem(entry.slot, selected);
            }
            if (!string.IsNullOrEmpty(selected))
                ApplySlot(entry.slot, selected);
        }
    }

    public string GetEquipped(string slot) => OmegaSaveSystem.GetEquippedItem(slot);

    private void ApplySlot(string slot, string itemId)
    {
        if (catalogue == null) return;
        bool found = false;
        foreach (OmegaEquipmentEntry entry in catalogue)
        {
            if (entry == null || entry.slot != slot || entry.visualRoot == null) continue;
            bool active = entry.itemId == itemId;
            entry.visualRoot.SetActive(active);
            if (active) found = true;
        }

        if (!found)
            Debug.LogWarning("PROJECT OMEGA: No visual assigned for equipment " + itemId);
    }

    private OmegaEquipmentEntry FindEntry(string itemId)
    {
        if (catalogue == null || string.IsNullOrEmpty(itemId)) return null;
        foreach (OmegaEquipmentEntry entry in catalogue)
            if (entry != null && entry.itemId == itemId) return entry;
        return null;
    }
}