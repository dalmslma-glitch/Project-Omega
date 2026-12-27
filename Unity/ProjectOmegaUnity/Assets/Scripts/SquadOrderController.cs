using UnityEngine;

public class SquadOrderController : MonoBehaviour
{
    public Transform squadLeader;
    public Transform[] squadMembers = new Transform[0];
    [Min(0.5f)] public float followSpacing = 2.5f;
    [Min(0.5f)] public float attackFlankSpacing = 2.2f;
    public bool holdPosition;

    private void Start()
    {
        if (squadLeader != null && squadMembers != null && squadMembers.Length > 0)
            OrderFollow();
    }

    public void OrderFollow()
    {
        holdPosition = false;
        if (squadMembers == null) return;

        for (int i = 0; i < squadMembers.Length; i++)
        {
            Transform member = squadMembers[i];
            if (member == null || !IsOperationalMember(member)) continue;
            Vector3 offset = new Vector3(
                (i % 2 == 0 ? -1f : 1f) * followSpacing,
                0f, -followSpacing * (1 + i / 2));

            SquadTacticalMember tactics = GetTactics(member);
            tactics.IssueFollow(squadLeader, offset);

            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion != null) companion.enabled = false;
        }
    }

    public void OrderHold()
    {
        holdPosition = true;
        if (squadMembers == null) return;
        foreach (Transform member in squadMembers)
        {
            if (member == null || !IsOperationalMember(member)) continue;
            GetTactics(member).IssueHold();
            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion != null) companion.enabled = false;
        }
    }

    public void OrderRegroup() => OrderFollow();

    public void OrderDefendCurrentPositions()
    {
        holdPosition = true;
        if (squadMembers == null) return;
        foreach (Transform member in squadMembers)
        {
            if (member == null || !IsOperationalMember(member)) continue;
            GetTactics(member).IssueDefend(member.position);
            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion != null) companion.enabled = false;
        }
    }

    public void OrderAttackTarget(Transform target)
    {
        if (target == null || squadMembers == null) return;
        holdPosition = false;

        int validMemberCount = 0;
        foreach (Transform member in squadMembers)
            if (member != null && IsOperationalMember(member)) validMemberCount++;


        int slot = 0;
        foreach (Transform member in squadMembers)
        {
            if (member == null || !IsOperationalMember(member)) continue;

            // Spread attackers into parallel approach lanes around the target.
            // A two-person team naturally takes left/right positions; larger
            // teams fan out evenly without changing their assigned target.
            float sideOffset = (slot - (validMemberCount - 1) * 0.5f) *
                Mathf.Max(0.5f, attackFlankSpacing);
            Vector3 approachOffset = new Vector3(sideOffset, 0f, -1.5f);
            GetTactics(member).IssueAttack(target, approachOffset);
            slot++;

            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion != null) companion.enabled = false;
        }
    }

    public void OrderAttackNearestEnemy()
    {
        if (squadLeader == null) return;
        TeamMember leaderTeam = squadLeader.GetComponentInParent<TeamMember>();
        TeamMember[] allTeams = FindObjectsOfType<TeamMember>();
        Transform nearest = null;
        float bestDistance = float.MaxValue;

        foreach (TeamMember candidate in allTeams)
        {
            if (candidate == null || !candidate.isActive ||
                candidate.transform == squadLeader ||
                candidate.transform.root == squadLeader.root ||
                (leaderTeam != null && leaderTeam.IsFriendlyTo(candidate)))
                continue;

            // Do not let a nearby downed/dead unit mask the next valid enemy.
            SoldierHealth health = candidate.GetComponent<SoldierHealth>() ??
                candidate.GetComponentInParent<SoldierHealth>() ??
                candidate.GetComponentInChildren<SoldierHealth>(true);
            if (health != null && (health.IsDead || health.IsDowned))
                continue;

            float distance = (candidate.transform.position - squadLeader.position).sqrMagnitude;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                nearest = candidate.transform;
            }
        }

        if (nearest != null) OrderAttackTarget(nearest);
    }

    private static bool IsOperationalMember(Transform member)
    {
        SoldierHealth health = member.GetComponent<SoldierHealth>() ??
            member.GetComponentInChildren<SoldierHealth>(true) ??
            member.GetComponentInParent<SoldierHealth>();
        return health == null || (!health.IsDead && !health.IsDowned);
    }

    private static SquadTacticalMember GetTactics(Transform member)
    {
        SquadTacticalMember tactics = member.GetComponent<SquadTacticalMember>();
        if (tactics == null) tactics = member.gameObject.AddComponent<SquadTacticalMember>();
        return tactics;
    }
}