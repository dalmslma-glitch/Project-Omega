using UnityEngine;
using System;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ProceduralTerrainGenerator : MonoBehaviour
{
    [Header("Grid")]
    [Min(10f)] public float worldSize = 1000f;
    [Range(16, 256)] public int resolution = 96;
    public int seed = 2026;

    [Header("Terrain")]
    public WorldEnvironmentProfile environment;
    [Min(0f)] public float baseHeight = 4f;
    [Min(0f)] public float ridgeStrength = 0.25f;

    [Header("Optional material")]
    public Material terrainMaterial;

    [ContextMenu("Generate Terrain")]
    public void GenerateTerrain()
    {
        int side = resolution + 1;
        Vector3[] vertices = new Vector3[side * side];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[resolution * resolution * 6];

        float heightScale = environment != null ? environment.terrainHeight : 30f;
        float frequency = environment != null ? environment.terrainFrequency : 0.012f;
        float detail = environment != null ? environment.detailStrength : 6f;

        System.Random random = new System.Random(seed);
        float offsetX = (float)random.NextDouble() * 10000f;
        float offsetZ = (float)random.NextDouble() * 10000f;

        for (int z = 0; z < side; z++)
        {
            for (int x = 0; x < side; x++)
            {
                float u = (float)x / resolution;
                float v = (float)z / resolution;
                float worldX = (u - 0.5f) * worldSize;
                float worldZ = (v - 0.5f) * worldSize;

                float broad = Mathf.PerlinNoise((worldX + offsetX) * frequency, (worldZ + offsetZ) * frequency);
                float fine = Mathf.PerlinNoise((worldX + offsetX + 173f) * frequency * 4f,
                                               (worldZ + offsetZ + 91f) * frequency * 4f);
                float ridges = 1f - Mathf.Abs(2f * broad - 1f);
                float height = baseHeight + broad * heightScale + fine * detail + ridges * heightScale * ridgeStrength;

                int index = z * side + x;
                vertices[index] = new Vector3(worldX, height, worldZ);
                uv[index] = new Vector2(u * 12f, v * 12f);
            }
        }

        int triangleIndex = 0;
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int i = z * side + x;
                triangles[triangleIndex++] = i;
                triangles[triangleIndex++] = i + side;
                triangles[triangleIndex++] = i + 1;
                triangles[triangleIndex++] = i + 1;
                triangles[triangleIndex++] = i + side;
                triangles[triangleIndex++] = i + side + 1;
            }
        }

        Mesh mesh = new Mesh { name = "GeneratedWorldTerrain" };
        mesh.indexFormat = vertices.Length > 65000
            ? UnityEngine.Rendering.IndexFormat.UInt32
            : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        MeshFilter filter = GetComponent<MeshFilter>();
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (filter.sharedMesh != null)
        {
            if (Application.isPlaying) Destroy(filter.sharedMesh);
            else DestroyImmediate(filter.sharedMesh);
        }
        filter.sharedMesh = mesh;
        meshCollider.sharedMesh = null;
        meshCollider.sharedMesh = mesh;

        if (terrainMaterial != null)
            GetComponent<MeshRenderer>().sharedMaterial = terrainMaterial;
    }
}
