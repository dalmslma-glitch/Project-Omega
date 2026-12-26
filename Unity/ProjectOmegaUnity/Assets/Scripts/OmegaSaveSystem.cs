using System;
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
        public float musicVolume = 1f;
        public float effectsVolume = 1f;
        public bool subtitlesEnabled = true;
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

    public static void DeleteLocalSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
        data = new SaveData();
        OnSaveChanged?.Invoke();
    }
}