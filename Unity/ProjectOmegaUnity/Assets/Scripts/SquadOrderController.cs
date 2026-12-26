using UnityEngine;

public class SquadOrderController : MonoBehaviour
{
    public Transform squadLeader;
    public Transform[] squadMembers;
    public float followSpacing = 2.5f;
    public bool holdPosition;

    public void OrderFollow()
    {
        holdPosition = false;
    }

    public void OrderHold()
    {
        holdPosition = true;
        foreach (Transform member in squadMembers)
        {
            if (member == null) continue;
            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion != null) companion.enabled = false;
        }
    }

    public void OrderRegroup()
    {
        holdPosition = false;
        for (int i = 0; i < squadMembers.Length; i++)
        {
            Transform member = squadMembers[i];
            if (member == null) continue;

            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion == null) companion = member.gameObject.AddComponent<SquadCompanion>();

            companion.leader = squadLeader;
            companion.followOffset = new Vector3((i % 2 == 0 ? -1f : 1f) * followSpacing,
                0f, -followSpacing * (1 + i / 2));
            companion.enabled = true;
        }
    }
}
