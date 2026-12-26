using UnityEngine;

[CreateAssetMenu(fileName = "RealWorldMapTile", menuName = "Project Omega/Real World Map Tile")]
public class RealWorldMapTile : ScriptableObject
{
    public string tileId;
    public string regionId;
    public string displayName;
    [Header("Geographic bounds")]
    public double southLatitude;
    public double northLatitude;
    public double westLongitude;
    public double eastLongitude;
    [Header("Scene content")]
    public GameObject tileRootPrefab;
    public int estimatedBuildingCount;
    public int estimatedRoadSegmentCount;
    public bool hasTerrain;
    public bool hasWater;
    public bool hasInteriors;

    public bool Contains(double latitude, double longitude)
    {
        return latitude >= southLatitude && latitude <= northLatitude &&
               longitude >= westLongitude && longitude <= eastLongitude;
    }
}
