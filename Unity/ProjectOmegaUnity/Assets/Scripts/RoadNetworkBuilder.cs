using UnityEngine;
using System.Collections.Generic;

public class RoadNetworkBuilder : MonoBehaviour
{
    [System.Serializable]
    public class RoadRoute
    {
        public string routeName = "Main Road";
        public Transform[] points;
        [Min(2f)] public float width = 10f;
        public Material roadMaterial;
        public bool createShoulders = true;
        [Min(0.1f)] public float shoulderWidth = 1.2f;
    }

    public RoadRoute[] routes;
    public float surfaceOffset = 0.08f;

    [ContextMenu("Build Road Network")]
    public void BuildRoadNetwork()
    {
        ClearRoadNetwork();
        Transform root = new GameObject("GeneratedRoadNetwork").transform;
        root.SetParent(transform, false);

        if (routes == null) return;
        foreach (RoadRoute route in routes)
        {
            if (route == null || route.points == null || route.points.Length < 2) continue;
            BuildRoute(route, root);
        }
    }

    private void BuildRoute(RoadRoute route, Transform root)
    {
        // Remove missing waypoint references before calculating segment directions.
        List<Vector3> points = new List<Vector3>();
        foreach (Transform point in route.points)
            if (point != null && (points.Count == 0 || (points[points.Count - 1] - point.position).sqrMagnitude > 0.001f))
                points.Add(point.position);
        if (points.Count < 2) return;

        List<Vector3> left = new List<Vector3>();
        List<Vector3> right = new List<Vector3>();

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 forward;
            if (i == 0) forward = points[i + 1] - points[i];
            else if (i == points.Count - 1) forward = points[i] - points[i - 1];
            else forward = points[i + 1] - points[i - 1];

            forward.y = 0f;
            if (forward.sqrMagnitude < 0.001f) continue;
            Vector3 side = Vector3.Cross(Vector3.up, forward.normalized);
            Vector3 center = points[i] + Vector3.up * surfaceOffset;
            left.Add(center - side * route.width * 0.5f);
            right.Add(center + side * route.width * 0.5f);
        }

        if (left.Count < 2) return;
        CreateStrip(route.routeName, left, right, route.roadMaterial, root);

        if (route.createShoulders)
        {
            List<Vector3> outerLeft = new List<Vector3>();
            List<Vector3> outerRight = new List<Vector3>();
            for (int i = 0; i < left.Count; i++)
            {
                Vector3 direction = (right[i] - left[i]).normalized;
                outerLeft.Add(left[i] - direction * route.shoulderWidth);
                outerRight.Add(right[i] + direction * route.shoulderWidth);
            }
            CreateStrip(route.routeName + "_Shoulders", outerLeft, left, route.roadMaterial, root);
            CreateStrip(route.routeName + "_Shoulders_R", right, outerRight, route.roadMaterial, root);
        }
    }

    private static void CreateStrip(string meshName, List<Vector3> edgeA, List<Vector3> edgeB,
                                     Material material, Transform parent)
    {
        int count = edgeA.Count;
        Vector3[] vertices = new Vector3[count * 2];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[(count - 1) * 6];

        for (int i = 0; i < count; i++)
        {
            vertices[i * 2] = parent.InverseTransformPoint(edgeA[i]);
            vertices[i * 2 + 1] = parent.InverseTransformPoint(edgeB[i]);
            uv[i * 2] = new Vector2(0f, i);
            uv[i * 2 + 1] = new Vector2(1f, i);
        }

        int t = 0;
        for (int i = 0; i < count - 1; i++)
        {
            int a = i * 2;
            triangles[t++] = a;
            triangles[t++] = a + 2;
            triangles[t++] = a + 1;
            triangles[t++] = a + 1;
            triangles[t++] = a + 2;
            triangles[t++] = a + 3;
        }

        Mesh mesh = new Mesh { name = meshName };
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GameObject road = new GameObject(meshName);
        road.transform.SetParent(parent, false);
        MeshFilter filter = road.AddComponent<MeshFilter>();
        filter.sharedMesh = mesh;
        MeshRenderer renderer = road.AddComponent<MeshRenderer>();
        if (material != null) renderer.sharedMaterial = material;
    }

    [ContextMenu("Clear Road Network")]
    public void ClearRoadNetwork()
    {
        Transform old = transform.Find("GeneratedRoadNetwork");
        if (old == null) return;
        if (Application.isPlaying) Destroy(old.gameObject);
        else DestroyImmediate(old.gameObject);
    }
}
