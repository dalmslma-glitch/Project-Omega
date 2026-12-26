using UnityEngine;

namespace ProjectOmega
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float jumpHeight = 1.4f;
        [SerializeField] private Transform cameraPivot;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 mobileMoveInput;
        private bool mobileSprint;

        private void Awake() => controller = GetComponent<CharacterController>();

        public void SetMoveInput(Vector2 input) =>
            mobileMoveInput = Vector2.ClampMagnitude(input, 1f);

        public void SetSprint(bool sprinting) => mobileSprint = sprinting;

        public void Jump()
        {
            if (controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        private void Update()
        {
            float x = Mathf.Abs(mobileMoveInput.x) > 0.001f
                ? mobileMoveInput.x : Input.GetAxisRaw("Horizontal");
            float z = Mathf.Abs(mobileMoveInput.y) > 0.001f
                ? mobileMoveInput.y : Input.GetAxisRaw("Vertical");

            Vector3 forward = cameraPivot ? cameraPivot.forward : transform.forward;
            Vector3 right = cameraPivot ? cameraPivot.right : transform.right;
            forward.y = 0f; right.y = 0f;
            Vector3 move = (forward.normalized * z + right.normalized * x);
            move = Vector3.ClampMagnitude(move, 1f);

            if (move.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(move), 12f * Time.deltaTime);

            float speed = moveSpeed * (mobileSprint ? sprintMultiplier : 1f);
            controller.Move(move * speed * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
    }
}
