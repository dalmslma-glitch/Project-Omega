using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a simple extruded building from a geographic polygon.
/// Input points are Vector2(latitude, longitude), ordered around the footprint.
/// Use one GeoCoordinateProjector per local region/scene (for example, separate
/// origins for Syria and London). Roof triangulation assumes a convex polygon.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BuildingFootprintExtruder : MonoBehaviour
{
    [Header("Geographic footprint")]
    public GeoCoordinateProjector projector;
    public Vector2[] footprintLatitudeLongitude;

    [Header("Building dimensions")]
    [Min(1f)] public float heightMeters = 12f;
    [Min(0f)] public float baseElevationMeters;
    [Min(0f)] public float wallInsetMeters;
    public Material wallMaterial;
    public Material roofMaterial;

    [ContextMenu("Build Building")]
    public void BuildBuilding()
    {
        if (projector == null || footprintLatitudeLongitude == null ||
            footprintLatitudeLongitude.Length < 3)
        {
            Debug.LogWarning("Building footprint needs a projector and at least 3 geographic points.", this);
            return;
        }

        List<Vector3> basePoints = new List<Vector3>();
        foreach (Vector2 point in footprintLatitudeLongitude)
        {
            Vector3 world = projector.ToWorld(point.x, point.y, baseElevationMeters);
            if (basePoints.Count == 0 || (basePoints[basePoints.Count - 1] - world).sqrMagnitude > 0.0001f)
                basePoints.Add(world);
        }

        if (basePoints.Count > 2 && (basePoints[0] - basePoints[basePoints.Count - 1]).sqrMagnitude < 0.0001f)
            basePoints.RemoveAt(basePoints.Count - 1);
        if (basePoints.Count < 3)
        {
            Debug.LogWarning("Building footprint collapsed to fewer than 3 unique points.", this);
            return;
        }

        Vector3 origin = basePoints[0];
        int count = basePoints.Count;
        Vector3[] vertices = new Vector3[count * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        float scale = Mathf.Max(0.01f, projector.metersToUnityUnits);
        float perimeter = 0f;
        float[] distances = new float[count];

        for (int i = 0; i < count; i++)
        {
            Vector3 local = basePoints[i] - origin;
            vertices[i] = local;
            vertices[i + count] = local + Vector3.up * (heightMeters * scale);
            if (i > 0) perimeter += Vector3.Distance(basePoints[i - 1], basePoints[i]);
            distances[i] = perimeter;
            uv[i] = new Vector2(distances[i], 0f);
            uv[i + count] = new Vector2(distances[i], heightMeters * scale);
        }

        List<int> wallTriangles = new List<int>();
        for (int i = 0; i < count; i++)
        {
            int next = (i + 1) % count;
            wallTriangles.Add(i);
            wallTriangles.Add(next);
            wallTriangles.Add(i + count);
            wallTriangles.Add(next);
            wallTriangles.Add(next + count);
            wallTriangles.Add(i + count);
        }

        // A fan is reliable for convex footprints. Concave outlines should be
        // triangulated by an editor-side GIS pipeline before production import.
        List<int> roofTriangles = new List<int>();
        for (int i = 1; i < count - 1; i++)
        {
            roofTriangles.Add(count);
            roofTriangles.Add(count + i);
            roofTriangles.Add(count + i + 1);
        }

        Mesh mesh = new Mesh { name = "GeneratedBuildingFootprint" };
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.subMeshCount = 2;
        mesh.SetTriangles(wallTriangles, 0);
        mesh.SetTriangles(roofTriangles, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        MeshFilter filter = GetComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterials = new Material[] { wallMaterial, roofMaterial };
        transform.position = origin;
    }
}
