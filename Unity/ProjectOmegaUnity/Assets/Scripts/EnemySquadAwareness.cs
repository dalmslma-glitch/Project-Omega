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

    public UnityEvent<Transform> onSquadAlerted = new UnityEvent<Transform>();

    private readonly Dictionary<EnemyAI, UnityAction> targetSpottedHandlers =
        new Dictionary<EnemyAI, UnityAction>();
    private bool isSharing;

    private void Awake()
    {
        RefreshRosterIfEmpty();
    }

    private void OnEnable()
    {
        RefreshRosterIfEmpty();
        AttachListeners();
    }

    private void OnDisable()
    {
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

        int memberCount = squadMembers.Length;
        for (int i = 0; i < memberCount; i++)
        {
            EnemyAI member = squadMembers[i];
            if (member == null) continue;

            // Reserve three natural approach lanes (left, center, right) so
            // alerted hostiles do not stack on one another behind one another.
            float sideOffset = (i - (memberCount - 1) * 0.5f) * 4f;
            member.SetSquadApproachOffset(new Vector3(sideOffset, 0f, 0f));

            if (targetSpottedHandlers.ContainsKey(member))
                continue;

            EnemyAI observer = member;
            UnityAction handler = () => HandleTargetSpotted(observer);
            targetSpottedHandlers.Add(observer, handler);
            observer.onTargetSpotted.AddListener(handler);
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
        }
        finally
        {
            isSharing = false;
        }
    }
}
