using UnityEngine;

namespace ProjectOmega
{
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float moveSpeed = 2.2f;
        [SerializeField] private float attackRange = 12f;
        [SerializeField] private float turnSpeed = 6f;

        private void Update()
        {
            if (!target) return;
            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.01f) return;

            Quaternion look = Quaternion.LookRotation(toTarget.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, turnSpeed * Time.deltaTime);
            if (toTarget.magnitude > attackRange)
                transform.position += transform.forward * moveSpeed * Time.deltaTime;
            // Weapon firing and damage are intentionally delegated to a later combat component.
        }

        public void SetTarget(Transform newTarget) => target = newTarget;
    }
}
