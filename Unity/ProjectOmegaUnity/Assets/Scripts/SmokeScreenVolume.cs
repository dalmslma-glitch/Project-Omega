using UnityEngine;

/// <summary>
/// Temporary visual concealment volume. It blocks AI sight checks but does not
/// inflict damage. Assign an optional particle system for the visible smoke.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SphereCollider))]
public class SmokeScreenVolume : MonoBehaviour
{
    [SerializeField, Min(0.5f)] private float radius = 7f;
    [SerializeField, Min(1f)] private float duration = 14f;
    [SerializeField] private ParticleSystem smokeParticles;
    [SerializeField] private bool obscureLineOfSight = true;

    private static readonly System.Collections.Generic.HashSet<SmokeScreenVolume> Active =
        new System.Collections.Generic.HashSet<SmokeScreenVolume>();

    public static bool IsObscured(Vector3 from, Vector3 to)
    {
        foreach (SmokeScreenVolume volume in Active)
        {
            if (volume == null || !volume.isActiveAndEnabled || !volume.obscureLineOfSight)
                continue;
            if (SegmentIntersectsSphere(from, to, volume.transform.position, volume.radius))
                return true;
        }
        return false;
    }

    private static bool SegmentIntersectsSphere(Vector3 a, Vector3 b, Vector3 center, float r)
    {
        Vector3 segment = b - a;
        float lengthSquared = segment.sqrMagnitude;
        if (lengthSquared < 0.0001f) return Vector3.Distance(a, center) <= r;
        float t = Mathf.Clamp01(Vector3.Dot(center - a, segment) / lengthSquared);
        Vector3 closest = a + segment * t;
        return (closest - center).sqrMagnitude <= r * r;
    }

    private void Awake()
    {
        SphereCollider trigger = GetComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = radius;
        if (smokeParticles != null)
        {
            var shape = smokeParticles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = radius;
            smokeParticles.Play();
        }
    }

    private void OnEnable() => Active.Add(this);
    private void OnDisable() => Active.Remove(this);

    private void Start() => Destroy(gameObject, duration);

    private void OnDestroy() => Active.Remove(this);

    private void OnValidate()
    {
        radius = Mathf.Max(0.5f, radius);
        duration = Mathf.Max(1f, duration);
        SphereCollider sphere = GetComponent<SphereCollider>();
        if (sphere != null) sphere.radius = radius;
    }
}
