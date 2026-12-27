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
    [SerializeField] private MissionWaveSpawner reinforcementSpawner;
    [SerializeField] private string objectiveId = "eliminate_hostile_fireteam";

    private readonly HashSet<SoldierHealth> subscribedTargets = new HashSet<SoldierHealth>();
    private bool completed;
    private bool waveListenerAttached;

    private void OnEnable()
    {
        SubscribeTargets();
        SubscribeWaveSpawner();
        EvaluateCompletion();
    }

    private void OnDisable()
    {
        UnsubscribeTargets();
        UnsubscribeWaveSpawner();
    }

    public void SetReinforcementSpawner(MissionWaveSpawner spawner)
    {
        if (reinforcementSpawner == spawner) return;
        UnsubscribeWaveSpawner();
        reinforcementSpawner = spawner;
        if (isActiveAndEnabled) SubscribeWaveSpawner();
        EvaluateCompletion();
    }

    private void SubscribeWaveSpawner()
    {
        if (reinforcementSpawner == null || waveListenerAttached) return;
        reinforcementSpawner.onEnemySpawned.AddListener(RegisterSpawnedEnemy);
        reinforcementSpawner.onAllWavesCompleted.AddListener(EvaluateCompletion);
        waveListenerAttached = true;
    }

    private void UnsubscribeWaveSpawner()
    {
        if (reinforcementSpawner == null || !waveListenerAttached) return;
        reinforcementSpawner.onEnemySpawned.RemoveListener(RegisterSpawnedEnemy);
        reinforcementSpawner.onAllWavesCompleted.RemoveListener(EvaluateCompletion);
        waveListenerAttached = false;
    }

    private void RegisterSpawnedEnemy(GameObject enemyRoot)
    {
        if (enemyRoot == null) return;
        SoldierHealth spawnedHealth = enemyRoot.GetComponentInChildren<SoldierHealth>(true);
        RegisterTarget(spawnedHealth);
    }

    public void RegisterTarget(SoldierHealth target)
    {
        if (target == null || subscribedTargets.Contains(target)) return;

        var expanded = new List<SoldierHealth>();
        if (targets != null)
            foreach (SoldierHealth existing in targets)
                if (existing != null && !expanded.Contains(existing))
                    expanded.Add(existing);
        expanded.Add(target);
        targets = expanded.ToArray();

        subscribedTargets.Add(target);
        target.onDeath.AddListener(HandleTargetDeath);
        EvaluateCompletion();
    }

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

    private void HandleTargetDeath()
    {
        // If the player eliminates an enemy before its squad can spot them,
        // still start the scripted reinforcement wave so the final objective
        // cannot become permanently blocked waiting for an alert that never came.
        if (reinforcementSpawner != null && !reinforcementSpawner.AreAllWavesCompleted)
            reinforcementSpawner.StartWaveOne();
        EvaluateCompletion();
    }

    private void EvaluateCompletion()
    {
        if (completed || missionDirector == null || targets == null || targets.Length == 0)
            return;
        if (reinforcementSpawner != null && !reinforcementSpawner.AreAllWavesCompleted)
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
