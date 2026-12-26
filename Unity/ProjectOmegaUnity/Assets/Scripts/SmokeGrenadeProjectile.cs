using UnityEngine;

/// <summary>
/// Game-only throwable that deploys a non-damaging concealment cloud after a fuse.
/// Add a Rigidbody and Collider; assign a SmokeScreenVolume prefab.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class SmokeGrenadeProjectile : MonoBehaviour
{
    [SerializeField] private SmokeScreenVolume smokePrefab;
    [SerializeField, Min(0.1f)] private float fuseSeconds = 1.8f;
    [SerializeField, Min(0f)] private float throwForce = 11f;
    [SerializeField, Min(0f)] private float upwardForce = 2.5f;
    [SerializeField] private bool deployOnCollision;

    private Rigidbody body;
    private bool deployed;
    private Transform ownerRoot;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
    }

    public void Launch(Vector3 direction, Transform owner = null)
    {
        if (body == null) body = GetComponent<Rigidbody>();
        ownerRoot = owner;
        if (ownerRoot != null)
        {
            Collider grenadeCollider = GetComponent<Collider>();
            foreach (Collider ownerCollider in ownerRoot.GetComponentsInChildren<Collider>())
                if (ownerCollider != null && grenadeCollider != null)
                    Physics.IgnoreCollision(grenadeCollider, ownerCollider, true);
        }
        Vector3 launchDirection = direction.sqrMagnitude > 0.001f ? direction.normalized : transform.forward;
        body.AddForce(launchDirection * throwForce + Vector3.up * upwardForce, ForceMode.VelocityChange);
        Invoke(nameof(Deploy), fuseSeconds);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (deployOnCollision) Deploy();
    }

    public void Deploy()
    {
        if (deployed) return;
        deployed = true;
        CancelInvoke(nameof(Deploy));
        if (smokePrefab != null)
            Instantiate(smokePrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
