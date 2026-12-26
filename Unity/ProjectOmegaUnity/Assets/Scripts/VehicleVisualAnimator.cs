using UnityEngine;

/// <summary>
/// Visual-only wheel and tank-track animation. Does not control vehicle physics.
/// Assign wheel meshes (or tank road wheels) and optional track renderers.
/// </summary>
public class VehicleVisualAnimator : MonoBehaviour
{
    [Header("Rolling wheels / tank road wheels")]
    [SerializeField] private Transform[] rollingWheels;
    [SerializeField] private Vector3 localSpinAxis = Vector3.right;
    [SerializeField] private float wheelDegreesPerMeter = 360f;

    [Header("Tank track belt UV animation")]
    [SerializeField] private Renderer[] trackRenderers;
    [SerializeField] private Vector2 trackUvDirection = Vector2.right;
    [SerializeField] private float trackUvPerMeter = 0.08f;

    private Rigidbody vehicleBody;
    private Material[][] trackMaterials;
    private static readonly int BaseMap = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTex = Shader.PropertyToID("_MainTex");

    private void Awake()
    {
        vehicleBody = GetComponentInParent<Rigidbody>();
        trackMaterials = new Material[trackRenderers == null ? 0 : trackRenderers.Length][];

        for (int i = 0; i < trackMaterials.Length; i++)
        {
            if (trackRenderers[i] == null) continue;
            trackMaterials[i] = trackRenderers[i].materials;
        }
    }

    private void Update()
    {
        if (vehicleBody == null) return;

        float distance = Vector3.Dot(vehicleBody.velocity, vehicleBody.transform.forward)
                         * Time.deltaTime;
        float wheelAngle = distance * wheelDegreesPerMeter;

        if (rollingWheels != null)
        {
            Vector3 axis = localSpinAxis.sqrMagnitude > 0.001f
                ? localSpinAxis.normalized : Vector3.right;

            foreach (Transform wheel in rollingWheels)
            {
                if (wheel != null)
                    wheel.Rotate(axis, wheelAngle, Space.Self);
            }
        }

        Vector2 uvDelta = trackUvDirection * (distance * trackUvPerMeter);
        for (int i = 0; i < trackMaterials.Length; i++)
        {
            Material[] materials = trackMaterials[i];
            if (materials == null) continue;

            foreach (Material material in materials)
            {
                if (material == null) continue;
                int property = material.HasProperty(BaseMap) ? BaseMap :
                    (material.HasProperty(MainTex) ? MainTex : -1);
                if (property < 0) continue;

                Vector2 offset = material.GetTextureOffset(property);
                material.SetTextureOffset(property, offset + uvDelta);
            }
        }
    }

    private void OnDestroy()
    {
        if (trackMaterials == null) return;
        foreach (Material[] materials in trackMaterials)
        {
            if (materials == null) continue;
            foreach (Material material in materials)
                if (material != null) Destroy(material);
        }
    }
}
