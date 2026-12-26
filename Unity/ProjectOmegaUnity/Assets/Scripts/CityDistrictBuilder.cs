using UnityEngine;

/// <summary>
/// Runtime blockout builder for a modular city district.
/// Assign road, building and prop prefabs in the Inspector.
/// This creates a greybox layout, not a finished art-level city.
/// </summary>
public class CityDistrictBuilder : MonoBehaviour
{
    [Header("District dimensions")]
    [Min(1)] public int blocksX = 5;
    [Min(1)] public int blocksZ = 5;
    [Min(10f)] public float blockSize = 70f;
    [Min(4f)] public float roadWidth = 14f;
    public int randomSeed = 2026;

    [Header("Optional modular prefabs")]
    public GameObject[] buildingPrefabs;
    public GameObject[] roadSegmentPrefabs;
    public GameObject[] propPrefabs;
    public bool buildOnStart;

    [Header("Placement")]
    [Min(0)] public int propsPerBlock = 3;
    [Min(0f)] public float buildingInset = 8f;
    public Vector2 buildingScaleRange = new Vector2(0.9f, 1.15f);

    private Transform generatedRoot;

    private void Start()
    {
        if (buildOnStart) BuildDistrict();
    }

    [ContextMenu("Build District")]
    public void BuildDistrict()
    {
        ClearDistrict();

        generatedRoot = new GameObject("GeneratedCityDistrict").transform;
        generatedRoot.SetParent(transform, false);

        Random.State previousState = Random.state;
        Random.InitState(randomSeed);

        float halfBlock = blockSize * 0.5f;
        for (int x = 0; x < blocksX; x++)
        {
            for (int z = 0; z < blocksZ; z++)
            {
                Vector3 center = new Vector3(x * blockSize, 0f, z * blockSize);
                BuildBlock(center, halfBlock, x, z);
            }
        }

        Random.state = previousState;
    }

    private void BuildBlock(Vector3 center, float halfBlock, int x, int z)
    {
        float usable = Mathf.Max(2f, halfBlock - roadWidth * 0.5f - buildingInset);
        Vector3[] corners =
        {
            new Vector3(-usable * 0.5f, 0f, -usable * 0.5f),
            new Vector3( usable * 0.5f, 0f, -usable * 0.5f),
            new Vector3(-usable * 0.5f, 0f,  usable * 0.5f),
            new Vector3( usable * 0.5f, 0f,  usable * 0.5f)
        };

        for (int i = 0; i < corners.Length; i++)
        {
            GameObject prefab = Pick(buildingPrefabs);
            if (prefab == null) continue;

            Vector3 position = center + corners[i];
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0, 4) * 90f, 0f);
            GameObject building = Instantiate(prefab, position, rotation, generatedRoot);
            float scale = Random.Range(buildingScaleRange.x, buildingScaleRange.y);
            building.transform.localScale *= scale;
            building.name = $"Building_{x}_{z}_{i}";
        }

        for (int i = 0; i < propsPerBlock; i++)
        {
            GameObject prefab = Pick(propPrefabs);
            if (prefab == null) break;

            Vector3 offset = new Vector3(
                Random.Range(-usable, usable), 0f,
                Random.Range(-usable, usable));
            Instantiate(prefab, center + offset,
                Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), generatedRoot);
        }

        GameObject road = Pick(roadSegmentPrefabs);
        if (road != null)
        {
            Vector3 roadPosition = center + new Vector3(0f, -0.02f, 0f);
            Instantiate(road, roadPosition, Quaternion.identity, generatedRoot);
        }
    }

    private static GameObject Pick(GameObject[] prefabs)
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        return prefabs[Random.Range(0, prefabs.Length)];
    }

    [ContextMenu("Clear Generated District")]
    public void ClearDistrict()
    {
        Transform existing = transform.Find("GeneratedCityDistrict");
        if (existing == null) return;

        if (Application.isPlaying) Destroy(existing.gameObject);
        else DestroyImmediate(existing.gameObject);
        generatedRoot = null;
    }
}
