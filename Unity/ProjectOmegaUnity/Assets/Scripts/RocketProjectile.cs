using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Basic rocket projectile. Add a Rigidbody and Collider to the prefab.
/// Configure collision layers so the projectile does not hit its owner.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class RocketProjectile : MonoBehaviour
{
    [Header("Flight")]
    [SerializeField, Min(1f)] private float speed = 35f;
    [SerializeField, Min(0.1f)] private float lifetime = 8f;
    [SerializeField] private bool orientToVelocity = true;

    [Header("Impact")]
    [SerializeField, Min(0f)] private float directDamage = 100f;
    [SerializeField, Min(0f)] private float explosionDamage = 80f;
    [SerializeField, Min(0.1f)] private float explosionRadius = 6f;
    [SerializeField] private LayerMask damageLayers = ~0;
    [SerializeField] private bool preventFriendlyFire = true;
    [SerializeField] private GameObject impactEffectPrefab;

    private Rigidbody body;
    private Transform owner;
    private TeamMember ownerTeam;
    private bool detonated;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    private void Start()
    {
        body.velocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    public void SetOwner(Transform projectileOwner)
    {
        owner = projectileOwner;
        ownerTeam = owner != null
            ? owner.GetComponent<TeamMember>() ??
              owner.GetComponentInChildren<TeamMember>(true) ??
              owner.GetComponentInParent<TeamMember>()
            : null;
    }

    private void FixedUpdate()
    {
        if (orientToVelocity && body.velocity.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(body.velocity.normalized);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (detonated || (owner != null && collision.transform.IsChildOf(owner)))
            return;

        Vector3 point = collision.contactCount > 0
            ? collision.GetContact(0).point
            : transform.position;

        IDamageable directlyHit = ApplyDirectDamage(collision.collider, point);
        Detonate(point, directlyHit);
    }

    private IDamageable ApplyDirectDamage(Collider hit, Vector3 point)
    {
        if (((1 << hit.gameObject.layer) & damageLayers.value) == 0 ||
            IsFriendly(hit))
            return null;

        IDamageable damageable = hit.GetComponentInParent<IDamageable>();
        if (damageable != null && directDamage > 0f)
            damageable.TakeDamage(directDamage, point);
        return damageable;
    }

    private bool IsFriendly(Collider candidate)
    {
        if (!preventFriendlyFire || ownerTeam == null || candidate == null)
            return false;
        TeamMember targetTeam = candidate.GetComponentInParent<TeamMember>();
        return targetTeam != null && ownerTeam.IsFriendlyTo(targetTeam);
    }

    private void Detonate(Vector3 point, IDamageable directlyHit)
    {
        if (detonated) return;
        detonated = true;

        Collider[] hits = Physics.OverlapSphere(point, explosionRadius, damageLayers);
        HashSet<IDamageable> damagedTargets = new HashSet<IDamageable>();
        foreach (Collider hit in hits)
        {
            if ((owner != null && (hit.transform == owner || hit.transform.IsChildOf(owner))) ||
                IsFriendly(hit)) continue;

            IDamageable damageable = hit.GetComponentInParent<IDamageable>();
            // A direct-hit target receives directDamage only, not a second
            // overlapping blast hit from the same rocket.
            if (damageable == null || damageable == directlyHit ||
                !damagedTargets.Add(damageable)) continue;

            float distance = Vector3.Distance(point, hit.ClosestPoint(point));
            float falloff = Mathf.Clamp01(1f - distance / explosionRadius);
            damageable.TakeDamage(explosionDamage * falloff, point);
        }

        if (impactEffectPrefab != null)
            Instantiate(impactEffectPrefab, point, Quaternion.identity);

        Destroy(gameObject);
    }
}

/// <summary>Implement this interface on health-bearing targets.</summary>
public interface IDamageable
{
    void TakeDamage(float amount, Vector3 hitPoint);
}
