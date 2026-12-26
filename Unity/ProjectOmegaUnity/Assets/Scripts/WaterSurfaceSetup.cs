using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class WaterSurfaceSetup : MonoBehaviour
{
    public Material waterMaterial;
    [Min(0.1f)] public float surfaceSize = 100f;
    [Min(0.1f)] public float depth = 12f;
    public bool createOnStart = true;
    public bool isOcean;
    private GameObject waterVisual;

    private void Start()
    {
        if (createOnStart) BuildWaterSurface();
    }

    [ContextMenu("Build Water Surface")]
    public void BuildWaterSurface()
    {
        if (waterVisual != null)
        {
            if (Application.isPlaying) Destroy(waterVisual);
            else DestroyImmediate(waterVisual);
        }

        waterVisual = GameObject.CreatePrimitive(PrimitiveType.Plane);
        waterVisual.name = isOcean ? "OceanSurface" : "LakeOrRiverSurface";
        waterVisual.transform.SetParent(transform, false);
        waterVisual.transform.localPosition = Vector3.zero;
        waterVisual.transform.localScale = new Vector3(surfaceSize / 10f, 1f, surfaceSize / 10f);
        Collider visualCollider = waterVisual.GetComponent<Collider>();
        if (visualCollider != null)
        {
            if (Application.isPlaying) Destroy(visualCollider);
            else DestroyImmediate(visualCollider);
        }
        if (waterMaterial != null)
            waterVisual.GetComponent<MeshRenderer>().sharedMaterial = waterMaterial;

        BoxCollider volume = GetComponent<BoxCollider>();
        volume.isTrigger = true;
        volume.size = new Vector3(surfaceSize, depth, surfaceSize);
        volume.center = new Vector3(0f, -depth * 0.5f, 0f);
    }
}
