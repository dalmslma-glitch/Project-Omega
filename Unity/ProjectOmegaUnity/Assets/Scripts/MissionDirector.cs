using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace ProjectOmega
{
    /// <summary>Tracks unique objectives and persists the campaign completion count.</summary>
    public class MissionDirector : MonoBehaviour
    {
        [SerializeField, Min(1)] private int requiredObjectives = 3;
        [SerializeField, Min(0)] private int completedObjectives;
        [SerializeField] private bool restoreProgressOnStart;
        [SerializeField] private bool countAsCompletedMission = true;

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
            if (restoreProgressOnStart)
                completedObjectives = Mathf.Clamp(completedObjectives, 0, requiredObjectives);
            else
                completedObjectives = 0;

            missionCompleted = completedObjectives >= requiredObjectives;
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

            if (completedObjectives >= requiredObjectives)
            {
                missionCompleted = true;
                if (countAsCompletedMission)
                    OmegaSaveSystem.SetCompletedMissionCount(OmegaSaveSystem.CompletedMissionCount + 1);
                OnMissionCompleted.Invoke();
            }
        }

        public void ResetMission()
        {
            completedObjectives = 0;
            completedObjectiveIds.Clear();
            missionCompleted = false;
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
        }

        public void SetRequiredObjectives(int amount)
        {
            requiredObjectives = Mathf.Max(1, amount);
            completedObjectives = Mathf.Clamp(completedObjectives, 0, requiredObjectives);
            bool wasCompleted = missionCompleted;
            missionCompleted = completedObjectives >= requiredObjectives;
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
            if (!wasCompleted && missionCompleted)
            {
                if (countAsCompletedMission)
                    OmegaSaveSystem.SetCompletedMissionCount(OmegaSaveSystem.CompletedMissionCount + 1);
                OnMissionCompleted.Invoke();
            }
        }
    }
}