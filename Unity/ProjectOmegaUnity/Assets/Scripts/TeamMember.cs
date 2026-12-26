using UnityEngine;

public class TeamMember : MonoBehaviour
{
    public int teamId = 1;
    public string callSign = "Alpha";
    public bool isPlayerControlled;
    public bool isActive = true;

    public bool IsFriendlyTo(TeamMember other)
    {
        return other != null && teamId == other.teamId;
    }

    public void SetTeam(int newTeamId, string newCallSign)
    {
        teamId = Mathf.Max(0, newTeamId);
        if (!string.IsNullOrWhiteSpace(newCallSign))
            callSign = newCallSign;
    }

    public void SetActiveStatus(bool active)
    {
        isActive = active;
    }
}
