using UnityEngine;

namespace ProjectOmega
{
    public class SquadCompanion : MonoBehaviour
    {
        [SerializeField] private Transform leader;
        [SerializeField] private Vector3 followOffset = new Vector3(-1.5f, 0f, -2f);
        [SerializeField] private float followSpeed = 4f;
        [SerializeField] private float stopDistance = 1.8f;

        private void LateUpdate()
        {
            if (!leader) return;
            Vector3 destination = leader.TransformPoint(followOffset);
            destination.y = transform.position.y;
            if (Vector3.Distance(transform.position, destination) > stopDistance)
                transform.position = Vector3.MoveTowards(transform.position, destination, followSpeed * Time.deltaTime);
            Vector3 look = leader.position - transform.position;
            look.y = 0f;
            if (look.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), 5f * Time.deltaTime);
        }

        public void SetLeader(Transform newLeader) => leader = newLeader;

        public void ConfigureFollow(Transform newLeader, Vector3 offset)
        {
            leader = newLeader;
            followOffset = offset;
        }
    }
}
