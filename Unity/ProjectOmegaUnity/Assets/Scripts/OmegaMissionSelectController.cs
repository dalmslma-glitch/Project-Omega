using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// Data-driven campaign selector. Mission scenes must be added to Build Settings.
/// Unlock progression is local and uses the completed mission count.
/// </summary>
[Serializable]
public class OmegaMissionEntry
{
    public string missionId;
    public string displayName;
    [TextArea] public string description;
    public string sceneName;
    [Min(0)] public int requiredCompletedMissions;
}

[Serializable]
public class OmegaMissionSelectedEvent : UnityEvent<string> { }

public class OmegaMissionSelectController : MonoBehaviour
{
    [SerializeField] private OmegaMissionEntry[] missions;
    [SerializeField] private int selectedMissionIndex;

    public OmegaMissionSelectedEvent onMissionSelected = new OmegaMissionSelectedEvent();
    public UnityEvent onMissionLocked = new UnityEvent();

    public int MissionCount => missions == null ? 0 : missions.Length;
    public int SelectedMissionIndex => selectedMissionIndex;

    private void Awake()
    {
        OmegaSaveSystem.Load();
        selectedMissionIndex = Mathf.Clamp(selectedMissionIndex, 0,
            Mathf.Max(0, MissionCount - 1));
    }

    public bool IsUnlocked(int index)
    {
        if (missions == null || index < 0 || index >= missions.Length) return false;
        OmegaMissionEntry entry = missions[index];
        return entry != null &&
            OmegaSaveSystem.CompletedMissionCount >= entry.requiredCompletedMissions;
    }

    public void SelectMission(int index)
    {
        if (missions == null || index < 0 || index >= missions.Length) return;
        if (!IsUnlocked(index))
        {
            onMissionLocked?.Invoke();
            return;
        }

        selectedMissionIndex = index;
        onMissionSelected?.Invoke(missions[index].missionId);
    }

    public void LaunchSelectedMission()
    {
        if (missions == null || selectedMissionIndex < 0 ||
            selectedMissionIndex >= missions.Length) return;

        OmegaMissionEntry entry = missions[selectedMissionIndex];
        if (entry == null || !IsUnlocked(selectedMissionIndex))
        {
            onMissionLocked?.Invoke();
            return;
        }

        if (string.IsNullOrEmpty(entry.sceneName))
        {
            Debug.LogError("PROJECT OMEGA: Mission scene name is empty for " + entry.missionId);
            return;
        }

        SceneManager.LoadScene(entry.sceneName);
    }

    public string GetMissionDisplayName(int index)
    {
        if (missions == null || index < 0 || index >= missions.Length ||
            missions[index] == null) return string.Empty;
        return missions[index].displayName;
    }

    public string GetMissionDescription(int index)
    {
        if (missions == null || index < 0 || index >= missions.Length ||
            missions[index] == null) return string.Empty;
        return missions[index].description;
    }
}