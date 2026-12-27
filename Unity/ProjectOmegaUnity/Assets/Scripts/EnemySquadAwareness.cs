using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ProjectOmega;

/// <summary>
/// Shares a confirmed hostile sighting with nearby members of the same team.
/// Each callback retains the exact observer that raised the alert, avoiding
/// ambiguous reporter selection when several enemies see the player together.
/// </summary>
[DisallowMultipleComponent]
public sealed class EnemySquadAwareness : MonoBehaviour
{
    [SerializeField] private EnemyAI[] squadMembers = new EnemyAI[0];
    [SerializeField, Min(1f)] private float alertRadius = 24f;
    [SerializeField] private bool shareOnlyWithSameTeam = true;
    [SerializeField] private bool requestReinforcementsOnFirstAlert = true;

    public UnityEvent<Transform> onSquadAlerted = new UnityEvent<Transform>();
    public UnityEvent onReinforcementRequested = new UnityEvent();

    private readonly Dictionary<EnemyAI, UnityAction> targetSpottedHandlers =
        new Dictionary<EnemyAI, UnityAction>();
    private bool isSharing;
    private bool reinforcementsRequested;
    private MissionWaveSpawner reinforcementSpawner;

    private void Awake()
    {
        RefreshRosterIfEmpty();
    }

    private void OnEnable()
    {
        RefreshRosterIfEmpty();
        AttachListeners();
        if (reinforcementSpawner != null)
            reinforcementSpawner.onEnemySpawned.AddListener(RegisterReinforcement);
    }

    private void OnDisable()
    {
        if (reinforcementSpawner != null)
            reinforcementSpawner.onEnemySpawned.RemoveListener(RegisterReinforcement);

        foreach (KeyValuePair<EnemyAI, UnityAction> pair in targetSpottedHandlers)
        {
            if (pair.Key != null)
                pair.Key.onTargetSpotted.RemoveListener(pair.Value);
        }
        targetSpottedHandlers.Clear();
    }

    private void RefreshRosterIfEmpty()
    {
        if (squadMembers == null || squadMembers.Length == 0)
            squadMembers = FindObjectsOfType<EnemyAI>();
    }

    private void AttachListeners()
    {
        if (squadMembers == null) return;

        AssignApproachOffsets();
        int memberCount = squadMembers.Length;
        for (int i = 0; i < memberCount; i++)
        {
            EnemyAI member = squadMembers[i];
            if (member == null) continue;

            if (targetSpottedHandlers.ContainsKey(member))
                continue;

            EnemyAI observer = member;
            UnityAction handler = () => HandleTargetSpotted(observer);
            targetSpottedHandlers.Add(observer, handler);
            observer.onTargetSpotted.AddListener(handler);
        }
    }

    public void SetReinforcementSpawner(MissionWaveSpawner spawner)
    {
        if (reinforcementSpawner == spawner) return;
        if (reinforcementSpawner != null)
            reinforcementSpawner.onEnemySpawned.RemoveListener(RegisterReinforcement);

        reinforcementSpawner = spawner;
        if (isActiveAndEnabled && reinforcementSpawner != null)
            reinforcementSpawner.onEnemySpawned.AddListener(RegisterReinforcement);
    }

    private void RegisterReinforcement(GameObject enemyRoot)
    {
        if (enemyRoot == null) return;
        EnemyAI[] spawnedMembers = enemyRoot.GetComponentsInChildren<EnemyAI>(true);
        if (spawnedMembers == null || spawnedMembers.Length == 0) return;

        var roster = new List<EnemyAI>();
        if (squadMembers != null)
            foreach (EnemyAI member in squadMembers)
                if (member != null && !roster.Contains(member)) roster.Add(member);

        foreach (EnemyAI member in spawnedMembers)
            if (member != null && !roster.Contains(member)) roster.Add(member);

        squadMembers = roster.ToArray();
        AssignApproachOffsets();
        AttachListeners();
    }

    private void AssignApproachOffsets()
    {
        if (squadMembers == null) return;

        // Build independent flank lanes for each team. Other hostile groups
        // elsewhere in a large mission must not shift this squad's formation.
        var membersByTeam = new Dictionary<int, List<EnemyAI>>();
        foreach (EnemyAI member in squadMembers)
        {
            if (member == null) continue;
            TeamMember team = member.GetComponent<TeamMember>() ??
                member.GetComponentInParent<TeamMember>() ??
                member.GetComponentInChildren<TeamMember>(true);
            int teamId = team != null ? team.teamId : int.MinValue;
            if (!membersByTeam.TryGetValue(teamId, out List<EnemyAI> teamMembers))
            {
                teamMembers = new List<EnemyAI>();
                membersByTeam.Add(teamId, teamMembers);
            }
            if (!teamMembers.Contains(member))
                teamMembers.Add(member);
        }

        foreach (KeyValuePair<int, List<EnemyAI>> group in membersByTeam)
        {
            List<EnemyAI> teamMembers = group.Value;
            teamMembers.Sort((left, right) => left.GetInstanceID().CompareTo(right.GetInstanceID()));
            int memberCount = teamMembers.Count;
            for (int i = 0; i < memberCount; i++)
            {
                float sideOffset = (i - (memberCount - 1) * 0.5f) * 4f;
                teamMembers[i].SetSquadApproachOffset(new Vector3(sideOffset, 0f, 0f));
            }
        }
    }

    private void HandleTargetSpotted(EnemyAI reporter)
    {
        if (isSharing || reporter == null || reporter.Target == null ||
            !reporter.HasLineOfSight)
            return;

        isSharing = true;
        try
        {
            Transform target = reporter.Target;
            TeamMember reporterTeam = reporter.GetComponent<TeamMember>() ??
                reporter.GetComponentInParent<TeamMember>() ??
                reporter.GetComponentInChildren<TeamMember>(true);
            float radiusSquared = alertRadius * alertRadius;

            foreach (EnemyAI member in squadMembers)
            {
                if (member == null || member == reporter ||
                    (member.transform.position - reporter.transform.position).sqrMagnitude > radiusSquared)
                    continue;

                if (shareOnlyWithSameTeam)
                {
                    TeamMember memberTeam = member.GetComponent<TeamMember>() ??
                        member.GetComponentInParent<TeamMember>() ??
                        member.GetComponentInChildren<TeamMember>(true);
                    if (reporterTeam == null || memberTeam == null ||
                        !reporterTeam.IsFriendlyTo(memberTeam))
                        continue;
                }

                member.SetTarget(target);
            }

            onSquadAlerted?.Invoke(target);
            if (requestReinforcementsOnFirstAlert && !reinforcementsRequested)
            {
                reinforcementsRequested = true;
                onReinforcementRequested?.Invoke();
                if (reinforcementSpawner != null)
                    reinforcementSpawner.StartWaveOne();
            }
        }
        finally
        {
            isSharing = false;
        }
    }
}
