using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    public class MissionDirector : MonoBehaviour
    {
        [SerializeField] private int requiredObjectives = 3;
        [SerializeField] private int completedObjectives;
        public UnityEvent<int, int> OnProgressChanged;
        public UnityEvent OnMissionCompleted;

        public void CompleteObjective()
        {
            if (completedObjectives >= requiredObjectives) return;
            completedObjectives++;
            OnProgressChanged?.Invoke(completedObjectives, requiredObjectives);
            if (completedObjectives >= requiredObjectives)
                OnMissionCompleted?.Invoke();
        }

        public void ResetMission()
        {
            completedObjectives = 0;
            OnProgressChanged?.Invoke(completedObjectives, requiredObjectives);
        }
    }
}
