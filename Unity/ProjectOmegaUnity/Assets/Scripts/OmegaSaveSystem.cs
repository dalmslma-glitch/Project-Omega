using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Local save data for PROJECT OMEGA. Uses PlayerPrefs JSON storage and versioned
/// data so future releases can safely extend the save format.
/// </summary>
public static class OmegaSaveSystem
{
    private const string SaveKey = "PROJECT_OMEGA_SAVE_V1";

    [Serializable]
    private class SaveData
    {
        public int version = 1;
        public int selectedCharacterIndex;
        public int completedMissionCount;
        public int currency;
        public int experience;
        public List<string> ownedWeaponIds = new List<string>();
        public List<string> ownedEquipmentIds = new List<string>();
        public List<EquippedItemSave> equippedItems = new List<EquippedItemSave>();
        public List<string> ownedVehicleIds = new List<string>();
        public float musicVolume = 1f;
        public float effectsVolume = 1f;
        public bool subtitlesEnabled = true;
        public List<MissionSave> missions = new List<MissionSave>();
        public List<string> completedMissionKeys = new List<string>();
    }

    [Serializable]
    public class EquippedItemSave
    {
        public string slot;
        public string itemId;
    }

    [Serializable]
    public class MissionSave
    {
        public string missionKey;
        public int completedObjectives;
        public List<string> completedObjectiveIds = new List<string>();
        public bool missionCompleted;
    }

    private static SaveData data;
    public static event Action OnSaveChanged;

    private static SaveData Data
    {
        get
        {
            if (data == null) Load();
            return data;
        }
    }

    public static void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            data = new SaveData();
            return;
        }

        try
        {
            data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey));
            if (data == null || data.version != 1) data = new SaveData();
        }
        catch (Exception)
        {
            data = new SaveData();
        }

        data.selectedCharacterIndex = Mathf.Max(0, data.selectedCharacterIndex);
        data.completedMissionCount = Mathf.Max(0, data.completedMissionCount);
        data.currency = Mathf.Max(0, data.currency);
        data.musicVolume = Mathf.Clamp01(data.musicVolume);
        data.effectsVolume = Mathf.Clamp01(data.effectsVolume);
        if (data.missions == null) data.missions = new List<MissionSave>();
        if (data.completedMissionKeys == null) data.completedMissionKeys = new List<string>();
        if (data.ownedWeaponIds == null) data.ownedWeaponIds = new List<string>();
        if (data.ownedEquipmentIds == null) data.ownedEquipmentIds = new List<string>();
        if (data.equippedItems == null) data.equippedItems = new List<EquippedItemSave>();
        if (data.ownedVehicleIds == null) data.ownedVehicleIds = new List<string>();
        data.experience = Mathf.Max(0, data.experience);
    }

    public static void Save()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
        OnSaveChanged?.Invoke();
    }

    public static int SelectedCharacterIndex => Data.selectedCharacterIndex;
    public static int CompletedMissionCount => Data.completedMissionCount;
    public static int Currency => Data.currency;
    public static int Experience => Data.experience;
    public static float MusicVolume => Data.musicVolume;
    public static float EffectsVolume => Data.effectsVolume;
    public static bool SubtitlesEnabled => Data.subtitlesEnabled;

    public static void SetSelectedCharacter(int index)
    {
        Data.selectedCharacterIndex = Mathf.Max(0, index);
        Save();
    }

    public static void SetCompletedMissionCount(int count)
    {
        Data.completedMissionCount = Mathf.Max(0, count);
        Save();
    }

    public static void AddCurrency(int amount)
    {
        if (amount == 0) return;
        Data.currency = Mathf.Max(0, Data.currency + amount);
        Save();
    }

    public static void AddExperience(int amount)
    {
        if (amount <= 0) return;
        Data.experience = Mathf.Max(0, Data.experience + amount);
        Save();
    }

    public static bool TrySpendCurrency(int amount)
    {
        if (amount < 0 || Data.currency < amount) return false;
        if (amount == 0) return true;
        Data.currency -= amount;
        Save();
        return true;
    }

    public static bool IsWeaponOwned(string weaponId)
    {
        return !string.IsNullOrEmpty(weaponId) && Data.ownedWeaponIds.Contains(weaponId);
    }

    public static bool UnlockWeapon(string weaponId)
    {
        if (string.IsNullOrEmpty(weaponId) || Data.ownedWeaponIds.Contains(weaponId)) return false;
        Data.ownedWeaponIds.Add(weaponId);
        Save();
        return true;
    }

    public static bool IsEquipmentOwned(string itemId) =>
        !string.IsNullOrEmpty(itemId) && Data.ownedEquipmentIds.Contains(itemId);

    public static bool UnlockEquipment(string itemId)
    {
        if (string.IsNullOrEmpty(itemId) || Data.ownedEquipmentIds.Contains(itemId)) return false;
        Data.ownedEquipmentIds.Add(itemId);
        Save();
        return true;
    }

    public static string GetEquippedItem(string slot)
    {
        if (string.IsNullOrEmpty(slot)) return null;
        EquippedItemSave record = Data.equippedItems.Find(x => x != null && x.slot == slot);
        return record == null ? null : record.itemId;
    }

    public static bool EquipItem(string slot, string itemId)
    {
        if (string.IsNullOrEmpty(slot) || string.IsNullOrEmpty(itemId) ||
            !IsEquipmentOwned(itemId)) return false;
        EquippedItemSave record = Data.equippedItems.Find(x => x != null && x.slot == slot);
        if (record == null)
        {
            record = new EquippedItemSave { slot = slot };
            Data.equippedItems.Add(record);
        }
        record.itemId = itemId;
        Save();
        return true;
    }

    public static bool IsVehicleOwned(string vehicleId) =>
        !string.IsNullOrEmpty(vehicleId) && Data.ownedVehicleIds.Contains(vehicleId);

    public static bool UnlockVehicle(string vehicleId)
    {
        if (string.IsNullOrEmpty(vehicleId) || Data.ownedVehicleIds.Contains(vehicleId)) return false;
        Data.ownedVehicleIds.Add(vehicleId);
        Save();
        return true;
    }

    public static void SetAudioVolumes(float music, float effects)
    {
        Data.musicVolume = Mathf.Clamp01(music);
        Data.effectsVolume = Mathf.Clamp01(effects);
        Save();
    }

    public static void SetSubtitlesEnabled(bool enabled)
    {
        Data.subtitlesEnabled = enabled;
        Save();
    }

    public static MissionSave GetMissionProgress(string missionKey)
    {
        if (string.IsNullOrEmpty(missionKey)) return null;
        return Data.missions.Find(item => item != null && item.missionKey == missionKey);
    }

    public static void SaveMissionProgress(string missionKey, int completedObjectives,
        IEnumerable<string> completedIds, bool missionCompleted)
    {
        if (string.IsNullOrEmpty(missionKey)) return;
        MissionSave record = GetMissionProgress(missionKey);
        if (record == null)
        {
            record = new MissionSave { missionKey = missionKey };
            Data.missions.Add(record);
        }
        record.completedObjectives = Mathf.Max(0, completedObjectives);
        record.completedObjectiveIds = completedIds != null
            ? new List<string>(completedIds) : new List<string>();
        record.missionCompleted = missionCompleted;
        Save();
    }

    public static bool CompleteMissionOnce(string missionKey)
    {
        if (string.IsNullOrEmpty(missionKey)) return false;
        if (Data.completedMissionKeys.Contains(missionKey)) return false;
        Data.completedMissionKeys.Add(missionKey);
        // Preserve legacy saves that stored a count before unique mission keys existed.
        Data.completedMissionCount = Data.completedMissionCount == int.MaxValue
            ? int.MaxValue : Data.completedMissionCount + 1;
        Save();
        return true;
    }

    public static void DeleteLocalSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
        data = new SaveData();
        OnSaveChanged?.Invoke();
    }
}