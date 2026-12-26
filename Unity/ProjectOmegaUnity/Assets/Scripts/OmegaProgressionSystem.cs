using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Local XP and rank progression. XP awards are persisted immediately.
/// </summary>
[System.Serializable]
public class OmegaRankChangedEvent : UnityEvent<int, int> { }

public class OmegaProgressionSystem : MonoBehaviour
{
    [Tooltip("XP required to reach each rank, in ascending order. Index 0 is rank 2.")]
    [SerializeField] private int[] xpThresholds = { 100, 250, 500, 900, 1400, 2100, 3000, 4200, 5700 };

    public UnityEvent<int> onExperienceChanged = new UnityEvent<int>();
    public OmegaRankChangedEvent onRankChanged = new OmegaRankChangedEvent();

    public int Experience => OmegaSaveSystem.Experience;
    public int Rank => CalculateRank(Experience);
    public int ExperienceForNextRank
    {
        get
        {
            int nextIndex = Rank - 1;
            return xpThresholds != null && nextIndex >= 0 && nextIndex < xpThresholds.Length
                ? Mathf.Max(0, xpThresholds[nextIndex]) : 0;
        }
    }

    public float RankProgress
    {
        get
        {
            if (ExperienceForNextRank <= 0) return 1f;
            int previousThreshold = Rank <= 1 ? 0 : Mathf.Max(0, xpThresholds[Rank - 2]);
            return Mathf.Clamp01((float)(Experience - previousThreshold) /
                Mathf.Max(1, ExperienceForNextRank - previousThreshold));
        }
    }

    private void Start()
    {
        OmegaSaveSystem.Load();
        onExperienceChanged?.Invoke(Experience);
    }

    public void AwardExperience(int amount)
    {
        if (amount <= 0) return;
        int oldRank = Rank;
        OmegaSaveSystem.AddExperience(amount);
        onExperienceChanged?.Invoke(Experience);
        int newRank = Rank;
        if (newRank > oldRank) onRankChanged?.Invoke(oldRank, newRank);
    }

    public void AwardMissionBonus()
    {
        AwardExperience(100);
    }

    public void AwardEliminationBonus()
    {
        AwardExperience(25);
    }

    private int CalculateRank(int xp)
    {
        int rank = 1;
        if (xpThresholds == null) return rank;
        for (int i = 0; i < xpThresholds.Length; i++)
        {
            if (xp < Mathf.Max(0, xpThresholds[i])) break;
            rank++;
        }
        return rank;
    }
}