using ProjectOmega;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Completes one mission objective only after every soldier in the assigned
/// hostile fireteam has been eliminated. This prevents a three-person squad
/// objective from resolving when only its lead soldier is defeated.
/// </summary>
[DisallowMultipleComponent]
public sealed class MissionEnemySquadEliminationObjective : MonoBehaviour
{
    [SerializeField] private SoldierHealth[] targets = new SoldierHealth[0];
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private string objectiveId = "eliminate_hostile_fireteam";

    private readonly HashSet<SoldierHealth> subscribedTargets = new HashSet<SoldierHealth>();
    private bool completed;

    private void OnEnable()
    {
        SubscribeTargets();
        EvaluateCompletion();
    }

    private void OnDisable() => UnsubscribeTargets();

    public void Configure(SoldierHealth[] newTargets, MissionDirector director, string id)
    {
        UnsubscribeTargets();
        targets = newTargets ?? new SoldierHealth[0];
        missionDirector = director;
        if (!string.IsNullOrEmpty(id)) objectiveId = id;
        completed = false;

        if (isActiveAndEnabled)
        {
            SubscribeTargets();
            EvaluateCompletion();
        }
    }

    private void SubscribeTargets()
    {
        if (targets == null) return;

        foreach (SoldierHealth target in targets)
        {
            if (target == null || !subscribedTargets.Add(target)) continue;
            target.onDeath.AddListener(HandleTargetDeath);
        }
    }

    private void UnsubscribeTargets()
    {
        foreach (SoldierHealth target in subscribedTargets)
            if (target != null) target.onDeath.RemoveListener(HandleTargetDeath);
        subscribedTargets.Clear();
    }

    private void HandleTargetDeath() => EvaluateCompletion();

    private void EvaluateCompletion()
    {
        if (completed || missionDirector == null || targets == null || targets.Length == 0)
            return;

        int validTargets = 0;
        foreach (SoldierHealth target in targets)
        {
            if (target == null) continue;
            validTargets++;
            if (!target.IsDead) return;
        }

        if (validTargets == 0) return;
        completed = true;
        missionDirector.CompleteObjective(objectiveId);
    }
}
