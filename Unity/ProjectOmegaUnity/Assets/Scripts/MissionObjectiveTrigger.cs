using UnityEngine;
using UnityEngine.Events;
using ProjectOmega;

[RequireComponent(typeof(Collider))]
public class MissionObjectiveTrigger : MonoBehaviour
{
    public string objectiveId = "objective_01";
    public bool oneTime = true;
    [SerializeField] private MissionDirector missionDirector;
    public UnityEvent onObjectiveReached = new UnityEvent();

    private bool completed;

    public bool IsCompleted => completed;

    private void Reset()
    {
        Collider triggerCollider = GetComponent<Collider>();
        if (triggerCollider != null) triggerCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completed && oneTime) return;
        if (!other.CompareTag("Player")) return;

        completed = true;
        onObjectiveReached.Invoke();
        if (missionDirector != null)
            missionDirector.CompleteObjective(objectiveId);
    }

    public void SetMissionDirector(MissionDirector director)
    {
        missionDirector = director;
    }

    public void ResetObjective()
    {
        completed = false;
    }
}