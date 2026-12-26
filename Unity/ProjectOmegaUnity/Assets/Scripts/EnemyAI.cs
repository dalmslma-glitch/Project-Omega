using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    /// <summary>
    /// Lightweight enemy perception and pursuit controller.
    /// Actual ranged attacks are delegated through OnAttackRequested.
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        [Header("Targeting")]
        [SerializeField] private Transform target;
        [SerializeField] private string targetTag = "Player";
        [SerializeField, Min(1f)] private float detectionRange = 32f;
        [SerializeField, Min(1f)] private float attackRange = 12f;
        [SerializeField] private LayerMask lineOfSightBlockers = ~0;
        [SerializeField] private WeaponController rangedWeapon;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 2.2f;
        [SerializeField, Min(0f)] private float turnSpeed = 6f;
        [SerializeField, Min(0f)] private float stopDistance = 8f;

        [Header("Attack cadence")]
        [SerializeField, Min(0.1f)] private float attackInterval = 1.4f;
        public UnityEvent onTargetSpotted = new UnityEvent();
        public UnityEvent onTargetLost = new UnityEvent();
        public UnityEvent onAttackRequested = new UnityEvent();

        private float nextAttackTime;
        private bool hasLineOfSight;
        private SoldierCoverController coverController;

        public Transform Target => target;
        public bool HasLineOfSight => hasLineOfSight;

        private void Awake()
        {
            coverController = GetComponent<SoldierCoverController>();
        }

        private void Update()
        {
            if (target == null)
            {
                TryAcquireTarget();
                return;
            }

            Vector3 toTarget = target.position - transform.position;
            Vector3 flatDirection = new Vector3(toTarget.x, 0f, toTarget.z);
            float distance = flatDirection.magnitude;

            if (distance > detectionRange * 1.35f)
            {
                LoseTarget();
                return;
            }

            hasLineOfSight = CheckLineOfSight(target);
            if (!hasLineOfSight)
            {
                if (coverController != null && !coverController.HasCover)
                    coverController.SeekCover(target);
                return;
            }

            if (coverController != null && coverController.HasCover)
                coverController.LeaveCover();

            if (flatDirection.sqrMagnitude > 0.001f)
            {
                Quaternion desired = Quaternion.LookRotation(flatDirection.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desired,
                    turnSpeed * Time.deltaTime);
            }

            if (distance > Mathf.Max(stopDistance, attackRange))
            {
                transform.position += transform.forward * moveSpeed * Time.deltaTime;
                return;
            }

            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackInterval;
                onAttackRequested.Invoke();
            }
        }

        private void TryAcquireTarget()
        {
            if (string.IsNullOrEmpty(targetTag)) return;
            GameObject candidate;
            try
            {
                candidate = GameObject.FindGameObjectWithTag(targetTag);
            }
            catch (UnityException)
            {
                // The configured tag may not exist yet in the project's Tag Manager.
                return;
            }
            if (candidate == null) return;

            Vector3 delta = candidate.transform.position - transform.position;
            if (delta.sqrMagnitude > detectionRange * detectionRange) return;
            if (!CheckLineOfSight(candidate.transform)) return;

            target = candidate.transform;
            hasLineOfSight = true;
            onTargetSpotted.Invoke();
        }

        private bool CheckLineOfSight(Transform candidate)
        {
            Vector3 origin = transform.position + Vector3.up * 1.5f;
            Vector3 destination = candidate.position + Vector3.up;
            if (SmokeScreenVolume.IsObscured(origin, destination)) return false;
            Vector3 direction = destination - origin;
            float distance = direction.magnitude;
            if (distance <= 0.01f) return true;

            RaycastHit[] hits = Physics.RaycastAll(origin, direction / distance,
                distance, lineOfSightBlockers, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                Transform hitTransform = hit.transform;
                if (hitTransform == transform || hitTransform.IsChildOf(transform))
                    continue;

                return hitTransform == candidate || hitTransform.IsChildOf(candidate);
            }
            return true;
        }

        private void LoseTarget()
        {
            target = null;
            hasLineOfSight = false;
            onTargetLost.Invoke();
        }

        public void SetTarget(Transform newTarget)
        {
            bool changed = target != newTarget;
            target = newTarget;
            hasLineOfSight = false;
            if (changed && target != null) onTargetSpotted.Invoke();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}