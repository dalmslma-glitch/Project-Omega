using UnityEngine;\nusing UnityEngine.Events;

namespace ProjectOmega
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float jumpHeight = 1.4f;
        [SerializeField] private Transform cameraPivot;\n        [SerializeField, Range(0.4f, 1f)] private float crouchHeightRatio = 0.58f;\n        [SerializeField, Range(0.1f, 1f)] private float crouchSpeedMultiplier = 0.62f;\n        public UnityEvent onJump;\n\n        private float standingHeight;\n        private Vector3 standingCenter;\n        private bool crouching;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 mobileMoveInput;
        private bool mobileSprint;

        private void Awake()\n        {\n            controller = GetComponent<CharacterController>();\n            standingHeight = controller.height;\n            standingCenter = controller.center;\n        }

        public void SetMoveInput(Vector2 input) =>
            mobileMoveInput = Vector2.ClampMagnitude(input, 1f);

        public void SetSprint(bool sprinting) => mobileSprint = sprinting;\n\n        public void SetCrouch(bool value)\n        {\n            if (controller == null || crouching == value) return;\n            crouching = value;\n            float targetHeight = value ? standingHeight * crouchHeightRatio : standingHeight;\n            float heightDelta = standingHeight - targetHeight;\n            controller.height = targetHeight;\n            controller.center = value\n                ? standingCenter - Vector3.up * (heightDelta * 0.5f)\n                : standingCenter;\n        }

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

            float speed = moveSpeed * (mobileSprint ? sprintMultiplier : 1f) *\n                (crouching ? crouchSpeedMultiplier : 1f);
            controller.Move(move * speed * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
    }
}
