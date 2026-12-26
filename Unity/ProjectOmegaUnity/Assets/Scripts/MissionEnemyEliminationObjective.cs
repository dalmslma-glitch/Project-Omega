using UnityEngine;
using ProjectOmega;

/// <summary>Completes a campaign objective when its assigned enemy soldier is eliminated.</summary>
[DisallowMultipleComponent]
public sealed class MissionEnemyEliminationObjective : MonoBehaviour
{
    [SerializeField] private SoldierHealth targetHealth;
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private string objectiveId = "eliminate_hostile_alpha";
    [SerializeField] private bool oneTime = true;

    private bool completed;

    private void Awake()
    {
        if (targetHealth == null) targetHealth = GetComponent<SoldierHealth>();
        if (missionDirector == null) missionDirector = FindObjectOfType<MissionDirector>();
    }

    private void OnEnable()
    {
        if (targetHealth != null) targetHealth.onDeath.AddListener(Complete);
    }

    private void OnDisable()
    {
        if (targetHealth != null) targetHealth.onDeath.RemoveListener(Complete);
    }

    private void Complete()
    {
        if (completed && oneTime) return;
        completed = true;
        if (missionDirector != null)
            missionDirector.CompleteObjective(objectiveId);
    }
}