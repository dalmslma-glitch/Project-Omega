using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace ProjectOmega
{
    /// <summary>Tracks unique objectives and persists the campaign completion count.</summary>
    public class MissionDirector : MonoBehaviour
    {
        [SerializeField] private string missionKey = "mission_01";
        [SerializeField, Min(1)] private int requiredObjectives = 3;
        [SerializeField, Min(0)] private int completedObjectives;
        [SerializeField] private bool restoreProgressOnStart = true;
        [SerializeField] private bool countAsCompletedMission = true;
        [SerializeField] private int missionExperienceReward = 100;
        [SerializeField] private int missionCurrencyReward = 250;
        [SerializeField] private OmegaProgressionSystem progressionSystem;

        public UnityEvent<int, int> OnProgressChanged = new UnityEvent<int, int>();
        public UnityEvent OnMissionCompleted = new UnityEvent();

        private bool missionCompleted;
        private readonly HashSet<string> completedObjectiveIds = new HashSet<string>();

        public int RequiredObjectives => requiredObjectives;
        public int CompletedObjectives => completedObjectives;
        public bool IsMissionCompleted => missionCompleted;

        private void Awake()
        {
            requiredObjectives = Mathf.Max(1, requiredObjectives);
            OmegaSaveSystem.Load();
            if (restoreProgressOnStart)
            {
                OmegaSaveSystem.MissionSave saved = OmegaSaveSystem.GetMissionProgress(missionKey);
                if (saved != null)
                {
                    completedObjectives = Mathf.Clamp(saved.completedObjectives, 0, requiredObjectives);
                    completedObjectiveIds.Clear();
                    if (saved.completedObjectiveIds != null)
                        foreach (string id in saved.completedObjectiveIds)
                            if (!string.IsNullOrEmpty(id)) completedObjectiveIds.Add(id);
                    missionCompleted = saved.missionCompleted || completedObjectives >= requiredObjectives;
                }
                else
                {
                    completedObjectives = 0;
                    missionCompleted = false;
                }
            }
            else
            {
                completedObjectives = 0;
                completedObjectiveIds.Clear();
                missionCompleted = false;
            }
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
        }

        public void CompleteObjective() => CompleteObjective(null);

        /// <summary>Completes a uniquely identified objective once per mission run.</summary>
        public void CompleteObjective(string objectiveId)
        {
            if (missionCompleted) return;
            if (!string.IsNullOrEmpty(objectiveId) &&
                !completedObjectiveIds.Add(objectiveId)) return;

            completedObjectives = Mathf.Min(completedObjectives + 1, requiredObjectives);
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
            OmegaSaveSystem.SaveMissionProgress(missionKey, completedObjectives,
                completedObjectiveIds, completedObjectives >= requiredObjectives);

            if (completedObjectives >= requiredObjectives)
            {
                missionCompleted = true;
                AwardMissionRewardsOnce();
                OnMissionCompleted.Invoke();
            }
        }

        private void AwardMissionRewardsOnce()
        {
            if (!countAsCompletedMission || !OmegaSaveSystem.CompleteMissionOnce(missionKey))
                return;

            if (progressionSystem != null)
                progressionSystem.AwardExperience(missionExperienceReward);
            else
                OmegaSaveSystem.AddExperience(missionExperienceReward);

            OmegaSaveSystem.AddCurrency(missionCurrencyReward);
        }

        public void ResetMission()
        {
            completedObjectives = 0;
            completedObjectiveIds.Clear();
            missionCompleted = false;
            OmegaSaveSystem.SaveMissionProgress(missionKey, completedObjectives,
                completedObjectiveIds, false);
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
        }

        public void SetRequiredObjectives(int amount)
        {
            requiredObjectives = Mathf.Max(1, amount);
            completedObjectives = Mathf.Clamp(completedObjectives, 0, requiredObjectives);
            bool wasCompleted = missionCompleted;
            missionCompleted = completedObjectives >= requiredObjectives;
            OmegaSaveSystem.SaveMissionProgress(missionKey, completedObjectives,
                completedObjectiveIds, missionCompleted);
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
            if (!wasCompleted && missionCompleted)
            {
                AwardMissionRewardsOnce();
                OnMissionCompleted.Invoke();
            }
        }
    }
}