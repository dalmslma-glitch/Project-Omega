using UnityEngine;

[CreateAssetMenu(fileName = "WorldEnvironmentProfile", menuName = "Project Omega/World Environment Profile")]
public class WorldEnvironmentProfile : ScriptableObject
{
    public enum Biome
    {
        Mediterranean,
        Desert,
        Alpine,
        TemperateForest,
        Tropical,
        Arctic,
        Urban
    }

    public enum ArchitectureStyle
    {
        Mediterranean,
        MiddleEastern,
        European,
        Modern,
        Industrial,
        Rural
    }

    [Header("Region identity")]
    public string regionName = "Mediterranean Coast";
    public Biome biome = Biome.Mediterranean;
    public ArchitectureStyle architecture = ArchitectureStyle.Mediterranean;

    [Header("Environment appearance")]
    public Color groundTint = new Color(0.48f, 0.42f, 0.28f);
    public Color vegetationTint = new Color(0.22f, 0.38f, 0.18f);
    public Color waterTint = new Color(0.08f, 0.35f, 0.48f);
    [Range(0f, 1f)] public float vegetationDensity = 0.45f;
    [Range(0f, 1f)] public float rockDensity = 0.2f;
    [Range(0f, 1f)] public float snowAmount;
    [Range(0f, 1f)] public float wetness;

    [Header("Terrain shape")]
    [Min(0f)] public float terrainHeight = 35f;
    [Min(0.001f)] public float terrainFrequency = 0.012f;
    [Min(0f)] public float detailStrength = 7f;

    [Header("Road style")]
    [Min(2f)] public float mainRoadWidth = 12f;
    [Min(1f)] public float sideRoadWidth = 6f;
    public bool useStoneRoadEdges;
    public bool useSnowRoadShoulders;
}
