using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    /// <summary>
    /// Lightweight enemy perception and pursuit controller.
    /// A configured WeaponController performs real gameplay damage; events remain
    /// available for animation, audio and UI feedback.
    /// </summary>
    public class EnemyAI : MonoBehaviour
    {
        [Header("Targeting")]
        [SerializeField] private Transform target;
        [SerializeField] private string targetTag = "Player";
        [SerializeField, Min(1f)] private float detectionRange = 32f;
        [SerializeField, Min(1f)] private float attackRange = 12f;
        [SerializeField, Min(0.05f)] private float targetSearchInterval = 0.35f;
        [SerializeField] private LayerMask lineOfSightBlockers = ~0;
        [SerializeField] private WeaponController rangedWeapon;
        [SerializeField, Min(0f)] private float weaponAimHeight = 1f;
        [SerializeField, Min(0f)] private float coverHoldAfterDamage = 4f;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 2.2f;
        [SerializeField, Range(0.25f, 1f)] private float injurySpeedMultiplier = 1f;
        [SerializeField, Min(0f)] private float turnSpeed = 6f;
        [SerializeField, Min(0f)] private float stopDistance = 8f;

        [Header("Attack cadence")]
        [SerializeField, Min(0.1f)] private float attackInterval = 1.4f;
        public UnityEvent onTargetSpotted = new UnityEvent();
        public UnityEvent onTargetLost = new UnityEvent();
        public UnityEvent onAttackRequested = new UnityEvent();

        private float nextAttackTime;
        private float nextTargetSearchTime;
        private bool hasLineOfSight;
        private SoldierCoverController coverController;
        private TeamMember ownTeam;
        private SoldierHealth ownHealth;
        private CharacterController characterController;
        private float coverHoldUntilTime;
        private Vector3 squadApproachOffset;

        public Transform Target => target;
        public bool HasLineOfSight => hasLineOfSight;

        public void SetInjurySpeedMultiplier(float multiplier) =>
            injurySpeedMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);

        public void SetSquadApproachOffset(Vector3 localOffset)
        {
            squadApproachOffset = new Vector3(localOffset.x, 0f, localOffset.z);
        }

        private void Awake()
        {
            coverController = GetComponent<SoldierCoverController>();
            characterController = GetComponent<CharacterController>();
            ownHealth = GetComponent<SoldierHealth>() ??
                GetComponentInChildren<SoldierHealth>(true) ??
                GetComponentInParent<SoldierHealth>();
            ownTeam = GetComponent<TeamMember>() ??
                GetComponentInChildren<TeamMember>(true) ??
                GetComponentInParent<TeamMember>();
            if (rangedWeapon == null) rangedWeapon = GetComponentInChildren<WeaponController>();
        }

        private void OnEnable()
        {
            if (ownHealth == null)
                ownHealth = GetComponent<SoldierHealth>() ??
                    GetComponentInChildren<SoldierHealth>(true) ??
                    GetComponentInParent<SoldierHealth>();
            if (ownHealth != null)
                ownHealth.onDamaged.AddListener(HandleSelfDamaged);
        }

        private void OnDisable()
        {
            if (ownHealth != null)
                ownHealth.onDamaged.RemoveListener(HandleSelfDamaged);
            if (coverController != null)
                coverController.LeaveCover();
        }

        private void HandleSelfDamaged()
        {
            if (ownHealth == null || ownHealth.IsDead || ownHealth.IsDowned ||
                target == null || coverController == null)
                return;

            if (coverController.SeekCover(target))
                coverHoldUntilTime = Time.time + coverHoldAfterDamage;
        }

        private void Update()
        {
            if (ownHealth != null && (ownHealth.IsDead || ownHealth.IsDowned))
            {
                if (coverController != null) coverController.LeaveCover();
                return;
            }

            if (target == null)
            {
                if (Time.time >= nextTargetSearchTime)
                {
                    nextTargetSearchTime = Time.time + targetSearchInterval;
                    TryAcquireTarget();
                }
                return;
            }

            if (!IsValidTarget(target))
            {
                LoseTarget();
                return;
            }

            SoldierHealth targetHealth = FindSoldierHealth(target);
            if (targetHealth != null && (targetHealth.IsDead || targetHealth.IsDowned))
            {
                LoseTarget();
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
            {
                // After taking a hit, keep the reserved position while moving
                // into cover and for a short firing window once safely there.
                if (Time.time < coverHoldUntilTime)
                {
                    if (!coverController.IsAtCover) return;
                }
                else
                {
                    coverController.LeaveCover();
                }
            }

            // Each soldier approaches a distinct side of the target. Once
            // inside engagement range, they turn back toward the hostile
            // target to fire rather than aiming at the flank point.
            Vector3 approachPosition = target.position +
                target.right * squadApproachOffset.x +
                target.forward * squadApproachOffset.z;
            Vector3 approachDirection = approachPosition - transform.position;
            approachDirection.y = 0f;
            float approachDistance = approachDirection.magnitude;
            bool closingToFlank = squadApproachOffset.sqrMagnitude > 0.01f &&
                approachDistance > Mathf.Max(stopDistance, attackRange);

            Vector3 facingDirection = closingToFlank ? approachDirection : flatDirection;
            if (facingDirection.sqrMagnitude > 0.001f)
            {
                Quaternion desired = Quaternion.LookRotation(facingDirection.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, desired,
                    turnSpeed * Time.deltaTime);
            }

            if (distance > Mathf.Max(stopDistance, attackRange) ||
                closingToFlank)
            {
                Vector3 movement = transform.forward * moveSpeed *
                    injurySpeedMultiplier * Time.deltaTime;
                if (characterController != null && characterController.enabled)
                    characterController.Move(movement);
                else
                    transform.position += movement;
                return;
            }

            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackInterval;
                if (rangedWeapon != null)
                    rangedWeapon.FireAt(target.position + Vector3.up * weaponAimHeight);
                onAttackRequested.Invoke();
            }
        }

        private void TryAcquireTarget()
        {
            if (string.IsNullOrEmpty(targetTag)) return;
            GameObject[] candidates;
            try
            {
                candidates = GameObject.FindGameObjectsWithTag(targetTag);
            }
            catch (UnityException)
            {
                return;
            }

            Transform bestTarget = null;
            float bestDistanceSquared = detectionRange * detectionRange;
            foreach (GameObject candidate in candidates)
            {
                if (candidate == null || !IsValidTarget(candidate.transform))
                    continue;

                SoldierHealth candidateHealth = FindSoldierHealth(candidate.transform);
                if (candidateHealth != null && (candidateHealth.IsDead || candidateHealth.IsDowned))
                    continue;

                float distanceSquared = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distanceSquared > bestDistanceSquared)
                    continue;

                if (!CheckLineOfSight(candidate.transform))
                    continue;

                bestTarget = candidate.transform;
                bestDistanceSquared = distanceSquared;
            }

            if (bestTarget == null) return;
            target = bestTarget;
            hasLineOfSight = true;
            onTargetSpotted.Invoke();
        }

        private static SoldierHealth FindSoldierHealth(Transform candidate)
        {
            if (candidate == null) return null;
            return candidate.GetComponent<SoldierHealth>() ??
                candidate.GetComponentInParent<SoldierHealth>() ??
                candidate.GetComponentInChildren<SoldierHealth>(true);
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

            Transform ownRoot = transform.root;
            Transform targetRoot = candidate.root;
            foreach (RaycastHit hit in hits)
            {
                Transform hitTransform = hit.transform;
                // Ignore every collider belonging to this soldier, even when
                // the AI component is mounted below the soldier root.
                if (hitTransform == ownRoot || hitTransform.IsChildOf(ownRoot))
                    continue;

                // A target may be supplied as a child transform while its
                // damage collider is mounted on the parent/root object.
                if (hitTransform == targetRoot || hitTransform.IsChildOf(targetRoot) ||
                    targetRoot.IsChildOf(hitTransform))
                    return true;

                return false;
            }
            return true;
        }

        private void LoseTarget()
        {
            target = null;
            hasLineOfSight = false;
            if (coverController != null) coverController.LeaveCover();
            onTargetLost.Invoke();
        }

        private bool IsValidTarget(Transform candidate)
        {
            if (candidate == null) return false;

            TeamMember candidateTeam = candidate.GetComponent<TeamMember>() ??
                candidate.GetComponentInParent<TeamMember>() ??
                candidate.GetComponentInChildren<TeamMember>(true);

            if (candidateTeam != null && !candidateTeam.isActive)
                return false;

            return ownTeam == null || candidateTeam == null ||
                !ownTeam.IsFriendlyTo(candidateTeam);
        }

        public void SetTarget(Transform newTarget)
        {
            if (newTarget != null && (!IsValidTarget(newTarget) ||
                (FindSoldierHealth(newTarget) is SoldierHealth health &&
                 (health.IsDead || health.IsDowned))))
                newTarget = null;

            bool changed = target != newTarget;
            target = newTarget;
            if (target != null) nextTargetSearchTime = Time.time + targetSearchInterval;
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