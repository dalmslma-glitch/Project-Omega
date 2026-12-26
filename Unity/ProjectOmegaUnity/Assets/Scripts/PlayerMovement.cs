using UnityEngine;

namespace ProjectOmega
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private Transform cameraPivot;
        private CharacterController controller;
        private Vector3 verticalVelocity;

        private void Awake() => controller = GetComponent<CharacterController>();

        private void Update()
        {
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 forward = cameraPivot ? cameraPivot.forward : transform.forward;
            Vector3 right = cameraPivot ? cameraPivot.right : transform.right;
            forward.y = 0f; right.y = 0f;
            Vector3 move = (forward.normalized * z + right.normalized * x).normalized;

            if (move.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);

            controller.Move(move * moveSpeed * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
    }
}
