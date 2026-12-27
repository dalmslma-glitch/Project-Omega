using UnityEngine;
using UnityEngine.Events;
using ProjectOmega;

/// <summary>
/// Shares a confirmed hostile sighting with nearby members of the same team.
/// Attach one instance to a squad command root and assign its member transforms.
/// </summary>
[DisallowMultipleComponent]
public sealed class EnemySquadAwareness : MonoBehaviour
{
    [SerializeField] private EnemyAI[] squadMembers = new EnemyAI[0];
    [SerializeField, Min(1f)] private float alertRadius = 24f;
    [SerializeField] private bool shareOnlyWithSameTeam = true;

    public UnityEvent<Transform> onSquadAlerted = new UnityEvent<Transform>();

    private void OnEnable()
    {
        if (squadMembers == null) return;
        foreach (EnemyAI member in squadMembers)
            if (member != null) member.onTargetSpotted.AddListener(HandleTargetSpotted);
    }

    private void OnDisable()
    {
        if (squadMembers == null) return;
        foreach (EnemyAI member in squadMembers)
            if (member != null) member.onTargetSpotted.RemoveListener(HandleTargetSpotted);
    }

    private bool isSharing;

    private void Awake()
    {
        if (squadMembers == null || squadMembers.Length == 0)
            squadMembers = FindObjectsOfType<EnemyAI>();
    }

    private void HandleTargetSpotted()
    {
        if (isSharing) return;
        isSharing = true;
        EnemyAI reporter = FindReporter();
        if (reporter == null || reporter.Target == null)
        {
            isSharing = false;
            return;
        }

        Transform target = reporter.Target;
        TeamMember reporterTeam = reporter.GetComponentInParent<TeamMember>();
        float radiusSquared = alertRadius * alertRadius;

        foreach (EnemyAI member in squadMembers)
        {
            if (member == null || member == reporter ||
                (member.transform.position - reporter.transform.position).sqrMagnitude > radiusSquared)
                continue;

            if (shareOnlyWithSameTeam)
            {
                TeamMember memberTeam = member.GetComponentInParent<TeamMember>();
                if (reporterTeam == null || memberTeam == null ||
                    !reporterTeam.IsFriendlyTo(memberTeam))
                    continue;
            }

            member.SetTarget(target);
        }

        onSquadAlerted?.Invoke(target);
        isSharing = false;
    }

    private EnemyAI FindReporter()
    {
        if (squadMembers == null) return null;
        foreach (EnemyAI member in squadMembers)
            if (member != null && member.Target != null && member.HasLineOfSight)
                return member;
        return null;
    }
}
