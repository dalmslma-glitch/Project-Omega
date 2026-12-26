using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
public class MissionObjectiveTrigger : MonoBehaviour
{
    public string objectiveId = "objective_01";
    public bool oneTime = true;
    public UnityEvent onObjectiveReached;
    private bool completed;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completed && oneTime) return;
        if (!other.CompareTag("Player")) return;

        completed = true;
        onObjectiveReached?.Invoke();
    }

    public void ResetObjective()
    {
        completed = false;
    }
}
