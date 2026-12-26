using UnityEngine;

public class EnvironmentPropScatterer : MonoBehaviour
{
    public WorldEnvironmentProfile environment;
    public Transform playerArea;
    public GameObject[] treePrefabs;
    public GameObject[] rockPrefabs;
    public GameObject[] bushPrefabs;
    [Min(1)] public int sampleCount = 500;
    [Min(1f)] public float areaSize = 800f;
    [Min(0.5f)] public float minimumSpacing = 7f;
    public LayerMask groundMask = ~0;
    public int seed = 2026;

    [ContextMenu("Scatter Environment")]
    public void ScatterEnvironment()
    {
        ClearScatter();
        Transform root = new GameObject("GeneratedEnvironmentProps").transform;
        root.SetParent(transform, false);

        float treeDensity = environment != null ? environment.vegetationDensity : 0.4f;
        float rockDensity = environment != null ? environment.rockDensity : 0.2f;
        System.Random random = new System.Random(seed);
        Vector3 center = playerArea != null ? playerArea.position : transform.position;
        int placed = 0;
        int attempts = sampleCount * 4;

        for (int i = 0; i < attempts && placed < sampleCount; i++)
        {
            float x = (float)random.NextDouble() * areaSize - areaSize * 0.5f;
            float z = (float)random.NextDouble() * areaSize - areaSize * 0.5f;
            Vector3 origin = center + new Vector3(x, 500f, z);
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 1000f, groundMask))
                continue;

            float roll = (float)random.NextDouble();
            GameObject prefab = null;
            if (roll < treeDensity) prefab = Pick(treePrefabs, random);
            else if (roll < treeDensity + rockDensity) prefab = Pick(rockPrefabs, random);
            else prefab = Pick(bushPrefabs, random);

            if (prefab == null) continue;
            Vector3 position = hit.point;
            if (Physics.CheckSphere(position + Vector3.up, minimumSpacing * 0.5f))
                continue;

            GameObject instance = Instantiate(prefab, position,
                Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f), root);
            float scale = Mathf.Lerp(0.8f, 1.25f, (float)random.NextDouble());
            instance.transform.localScale *= scale;
            placed++;
        }
    }

    private static GameObject Pick(GameObject[] prefabs, System.Random random)
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        return prefabs[random.Next(prefabs.Length)];
    }

    [ContextMenu("Clear Environment Props")]
    public void ClearScatter()
    {
        Transform old = transform.Find("GeneratedEnvironmentProps");
        if (old == null) return;
        if (Application.isPlaying) Destroy(old.gameObject);
        else DestroyImmediate(old.gameObject);
    }
}
