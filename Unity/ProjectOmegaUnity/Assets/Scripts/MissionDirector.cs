using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    public class MissionDirector : MonoBehaviour
    {
        [SerializeField, Min(1)] private int requiredObjectives = 3;
        [SerializeField, Min(0)] private int completedObjectives;
        public UnityEvent<int, int> OnProgressChanged = new UnityEvent<int, int>();
        public UnityEvent OnMissionCompleted = new UnityEvent();

        private bool missionCompleted;

        public int RequiredObjectives => requiredObjectives;
        public int CompletedObjectives => completedObjectives;
        public bool IsMissionCompleted => missionCompleted;

        private void Awake()
        {
            requiredObjectives = Mathf.Max(1, requiredObjectives);
            completedObjectives = Mathf.Clamp(completedObjectives, 0, requiredObjectives);
            missionCompleted = completedObjectives >= requiredObjectives;
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
        }

        public void CompleteObjective()
        {
            if (missionCompleted) return;

            completedObjectives = Mathf.Min(completedObjectives + 1, requiredObjectives);
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);

            if (completedObjectives >= requiredObjectives)
            {
                missionCompleted = true;
                OnMissionCompleted.Invoke();
            }
        }

        public void ResetMission()
        {
            completedObjectives = 0;
            missionCompleted = false;
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
        }

        public void SetRequiredObjectives(int amount)
        {
            requiredObjectives = Mathf.Max(1, amount);
            completedObjectives = Mathf.Clamp(completedObjectives, 0, requiredObjectives);
            missionCompleted = completedObjectives >= requiredObjectives;
            OnProgressChanged.Invoke(completedObjectives, requiredObjectives);
            if (missionCompleted) OnMissionCompleted.Invoke();
        }
    }
}