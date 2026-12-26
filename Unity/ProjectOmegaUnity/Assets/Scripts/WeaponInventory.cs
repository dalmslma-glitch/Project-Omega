using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Lightweight weapon slot manager. Place it on the soldier and assign the
/// WeaponController components in slot order. It enables only the selected controller.
/// </summary>
[DisallowMultipleComponent]
public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private List<WeaponController> weapons = new List<WeaponController>();
    [SerializeField, Min(0)] private int startingSlot;
    public UnityEvent<int, int> onWeaponChanged = new UnityEvent<int, int>();

    public int CurrentSlot { get; private set; } = -1;
    public int WeaponCount => weapons.Count;
    public WeaponController CurrentWeapon =>
        CurrentSlot >= 0 && CurrentSlot < weapons.Count ? weapons[CurrentSlot] : null;

    private void Awake()
    {
        weapons.RemoveAll(item => item == null);
        if (weapons.Count == 0)
            weapons.AddRange(GetComponentsInChildren<WeaponController>(true));

        if (weapons.Count > 0)
            SelectSlot(Mathf.Clamp(startingSlot, 0, weapons.Count - 1), false);
    }

    public void SelectNext()
    {
        if (weapons.Count == 0) return;
        SelectSlot((Mathf.Max(CurrentSlot, 0) + 1) % weapons.Count);
    }

    public void SelectPrevious()
    {
        if (weapons.Count == 0) return;
        int next = CurrentSlot <= 0 ? weapons.Count - 1 : CurrentSlot - 1;
        SelectSlot(next);
    }

    public void SelectSlot(int slot) => SelectSlot(slot, true);

    private void SelectSlot(int slot, bool notify)
    {
        if (slot < 0 || slot >= weapons.Count || weapons[slot] == null) return;
        int previous = CurrentSlot;
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i] != null)
                weapons[i].enabled = i == slot;
        }

        CurrentSlot = slot;
        if (notify && previous != CurrentSlot)
            onWeaponChanged?.Invoke(previous, CurrentSlot);
    }

    public int GetSlotOf(WeaponController weapon)
    {
        return weapon == null ? -1 : weapons.IndexOf(weapon);
    }

    public WeaponController GetWeaponAt(int slot)
    {
        return slot >= 0 && slot < weapons.Count ? weapons[slot] : null;
    }

    public bool SelectWeapon(WeaponController weapon)
    {
        int slot = GetSlotOf(weapon);
        if (slot < 0) return false;
        SelectSlot(slot);
        return true;
    }

    public void AddWeapon(WeaponController weapon, bool selectIfEmpty = true)
    {
        if (weapon == null || weapons.Contains(weapon)) return;
        weapons.Add(weapon);
        if (selectIfEmpty && CurrentSlot < 0)
            SelectSlot(weapons.Count - 1);
        else
            weapon.enabled = false;
    }
}
