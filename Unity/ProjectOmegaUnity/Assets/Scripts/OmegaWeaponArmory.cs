using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class OmegaArmoryWeaponEntry
{
    public string weaponId;
    public string displayName;
    [TextArea] public string description;
    [Min(0)] public int price;
    public bool unlockedByDefault;
    public WeaponController weaponController;
}

[Serializable]
public class OmegaArmoryResultEvent : UnityEvent<string> { }

/// <summary>
/// Local armory purchase/equip flow. Assign each catalogue entry to the matching
/// WeaponController already present on the soldier or a prepared weapon prefab instance.
/// </summary>
public class OmegaWeaponArmory : MonoBehaviour
{
    [SerializeField] private WeaponInventory inventory;
    [SerializeField] private OmegaArmoryWeaponEntry[] catalogue;

    public OmegaArmoryResultEvent onWeaponEquipped = new OmegaArmoryResultEvent();
    public OmegaArmoryResultEvent onPurchaseSucceeded = new OmegaArmoryResultEvent();
    public OmegaArmoryResultEvent onPurchaseFailed = new OmegaArmoryResultEvent();

    private void Start()
    {
        OmegaSaveSystem.Load();
        if (catalogue == null) return;

        foreach (OmegaArmoryWeaponEntry entry in catalogue)
        {
            if (entry == null || string.IsNullOrEmpty(entry.weaponId)) continue;
            if (entry.unlockedByDefault) OmegaSaveSystem.UnlockWeapon(entry.weaponId);
            if (inventory != null && entry.weaponController != null &&
                inventory.GetSlotOf(entry.weaponController) < 0)
                inventory.AddWeapon(entry.weaponController, false);
        }

        EnsureOwnedWeaponEquipped();
    }

    public bool IsOwned(string weaponId) => OmegaSaveSystem.IsWeaponOwned(weaponId);

    public int GetPrice(string weaponId)
    {
        OmegaArmoryWeaponEntry entry = FindEntry(weaponId);
        return entry == null ? -1 : Mathf.Max(0, entry.price);
    }

    public void PurchaseOrEquip(string weaponId)
    {
        OmegaArmoryWeaponEntry entry = FindEntry(weaponId);
        if (entry == null || entry.weaponController == null || inventory == null)
        {
            onPurchaseFailed?.Invoke(weaponId);
            return;
        }

        if (!OmegaSaveSystem.IsWeaponOwned(weaponId))
        {
            if (!OmegaSaveSystem.TrySpendCurrency(Mathf.Max(0, entry.price)))
            {
                onPurchaseFailed?.Invoke(weaponId);
                return;
            }

            OmegaSaveSystem.UnlockWeapon(weaponId);
            onPurchaseSucceeded?.Invoke(weaponId);
        }

        if (!inventory.SelectWeapon(entry.weaponController))
        {
            // The weapon may be an assigned external instance not yet registered.
            inventory.AddWeapon(entry.weaponController, false);
            if (!inventory.SelectWeapon(entry.weaponController))
            {
                onPurchaseFailed?.Invoke(weaponId);
                return;
            }
        }

        onWeaponEquipped?.Invoke(weaponId);
    }

    public void EnsureOwnedWeaponEquipped()
    {
        if (inventory == null || catalogue == null) return;
        WeaponController current = inventory.CurrentWeapon;
        string currentId = FindId(current);
        if (!string.IsNullOrEmpty(currentId) && OmegaSaveSystem.IsWeaponOwned(currentId))
            return;

        foreach (OmegaArmoryWeaponEntry entry in catalogue)
        {
            if (entry == null || entry.weaponController == null ||
                !OmegaSaveSystem.IsWeaponOwned(entry.weaponId)) continue;
            if (inventory.SelectWeapon(entry.weaponController)) return;
            inventory.AddWeapon(entry.weaponController, false);
            if (inventory.SelectWeapon(entry.weaponController)) return;
        }
    }

    public string GetDisplayName(string weaponId)
    {
        OmegaArmoryWeaponEntry entry = FindEntry(weaponId);
        return entry == null ? string.Empty : entry.displayName;
    }

    private string FindId(WeaponController weapon)
    {
        if (catalogue == null || weapon == null) return null;
        foreach (OmegaArmoryWeaponEntry entry in catalogue)
            if (entry != null && entry.weaponController == weapon) return entry.weaponId;
        return null;
    }

    private OmegaArmoryWeaponEntry FindEntry(string weaponId)
    {
        if (catalogue == null || string.IsNullOrEmpty(weaponId)) return null;
        foreach (OmegaArmoryWeaponEntry entry in catalogue)
            if (entry != null && entry.weaponId == weaponId) return entry;
        return null;
    }
}