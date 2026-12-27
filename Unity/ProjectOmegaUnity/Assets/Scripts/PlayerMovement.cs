using UnityEngine;
using UnityEngine.Events;

namespace ProjectOmega
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField, Range(0.25f, 1f)] private float injurySpeedMultiplier = 1f;
        [SerializeField] private float sprintMultiplier = 1.5f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float jumpHeight = 1.4f;
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Range(0.4f, 1f)] private float crouchHeightRatio = 0.58f;
        [SerializeField, Range(0.1f, 1f)] private float crouchSpeedMultiplier = 0.62f;

        public UnityEvent onJump = new UnityEvent();
        public bool IsCrouching => crouching;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 mobileMoveInput;
        private bool mobileSprint;
        private bool crouching;
        private float standingHeight;
        private Vector3 standingCenter;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            standingHeight = controller.height;
            standingCenter = controller.center;
        }

        public void SetMoveInput(Vector2 input) =>
            mobileMoveInput = Vector2.ClampMagnitude(input, 1f);

        public void SetSprint(bool sprinting) => mobileSprint = sprinting;

        public void SetInjurySpeedMultiplier(float multiplier) =>
            injurySpeedMultiplier = Mathf.Clamp(multiplier, 0.25f, 1f);

        public void SetCrouch(bool value)
        {
            if (controller == null || crouching == value) return;

            if (!value && !CanStandUp()) return;

            crouching = value;
            float targetHeight = value ? standingHeight * crouchHeightRatio : standingHeight;
            float heightDelta = standingHeight - targetHeight;
            controller.height = targetHeight;
            controller.center = value
                ? standingCenter - Vector3.up * (heightDelta * 0.5f)
                : standingCenter;
        }

        private bool CanStandUp()
        {
            float radius = Mathf.Max(0.05f, controller.radius - 0.02f);
            Vector3 worldCenter = transform.TransformPoint(standingCenter);
            float halfSegment = Mathf.Max(0f, standingHeight * 0.5f - radius);
            Vector3 top = worldCenter + Vector3.up * halfSegment;
            Vector3 bottom = worldCenter - Vector3.up * halfSegment;
            Collider[] overlaps = Physics.OverlapCapsule(bottom, top, radius,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            foreach (Collider overlap in overlaps)
            {
                if (overlap == null || overlap.transform == transform ||
                    overlap.transform.IsChildOf(transform)) continue;
                return false;
            }
            return true;
        }

        public void Jump()
        {
            if (controller != null && controller.isGrounded && !crouching)
            {
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                onJump.Invoke();
            }
        }

        private void Update()
        {
            float x = mobileMoveInput.x;
            float z = mobileMoveInput.y;

#if ENABLE_LEGACY_INPUT_MANAGER
            // Optional editor/desktop fallback. Mobile controls remain fully usable
            // when the project is configured for the new Input System only.
            if (Mathf.Abs(x) <= 0.001f) x = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(z) <= 0.001f) z = Input.GetAxisRaw("Vertical");
#endif

            Vector3 forward = cameraPivot ? cameraPivot.forward : transform.forward;
            Vector3 right = cameraPivot ? cameraPivot.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            Vector3 move = Vector3.ClampMagnitude(
                forward.normalized * z + right.normalized * x, 1f);

            if (move.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(move), 12f * Time.deltaTime);

            float speed = moveSpeed * injurySpeedMultiplier *
                (mobileSprint ? sprintMultiplier : 1f) *
                (crouching ? crouchSpeedMultiplier : 1f);
            controller.Move(move * speed * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }
    }
}