using UnityEngine;

public class SquadOrderController : MonoBehaviour
{
    public Transform squadLeader;
    public Transform[] squadMembers = new Transform[0];
    public float followSpacing = 2.5f;
    public bool holdPosition;

    public void OrderFollow()
    {
        holdPosition = false;
        if (squadMembers == null) return;
        foreach (Transform member in squadMembers)
        {
            if (member == null) continue;
            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion == null) companion = member.gameObject.AddComponent<SquadCompanion>();
            companion.ConfigureFollow(squadLeader, new Vector3(0f, 0f, -followSpacing));
            companion.enabled = true;
        }
    }

    public void OrderHold()
    {
        holdPosition = true;
        if (squadMembers == null) return;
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
        if (squadMembers == null) return;
        for (int i = 0; i < squadMembers.Length; i++)
        {
            Transform member = squadMembers[i];
            if (member == null) continue;

            SquadCompanion companion = member.GetComponent<SquadCompanion>();
            if (companion == null) companion = member.gameObject.AddComponent<SquadCompanion>();

            Vector3 offset = new Vector3((i % 2 == 0 ? -1f : 1f) * followSpacing,
                0f, -followSpacing * (1 + i / 2));
            companion.ConfigureFollow(squadLeader, offset);
            companion.enabled = true;
        }
    }
}
