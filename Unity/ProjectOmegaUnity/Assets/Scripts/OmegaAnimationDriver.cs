using UnityEngine;

/// <summary>Drives a character Animator from gameplay and lobby state.</summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public class OmegaAnimationDriver : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController characterController;

    [Header("Animator parameter names")]
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string groundedParameter = "Grounded";
    [SerializeField] private string verticalSpeedParameter = "VerticalSpeed";
    [SerializeField] private string crouchParameter = "Crouch";
    [SerializeField] private string downedParameter = "Downed";
    [SerializeField] private string aimParameter = "Aiming";
    [SerializeField] private string lobbyIdleParameter = "LobbyIdle";
    [SerializeField] private string fireTrigger = "Fire";
    [SerializeField] private string reloadTrigger = "Reload";
    [SerializeField] private string jumpTrigger = "Jump";
    [SerializeField] private string hitTrigger = "Hit";
    [SerializeField] private string deathTrigger = "Death";
    [SerializeField] private string reviveTrigger = "Revive";

    [Header("Smoothing")]
    [SerializeField, Min(0.01f)] private float speedDampTime = 0.12f;

    private Vector3 previousPosition;
    private bool crouching;
    private bool downed;
    private bool aiming;
    private bool lobbyIdle;

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
        if (characterController == null)
            characterController = GetComponentInParent<CharacterController>() ??
                                 GetComponentInChildren<CharacterController>(true);
        previousPosition = transform.position;
        if (animator != null) animator.applyRootMotion = false;
    }

    private void Update()
    {
        if (animator == null) return;

        Vector3 delta = transform.position - previousPosition;
        delta.y = 0f;
        float measuredSpeed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        previousPosition = transform.position;

        // Prefer the controller's actual horizontal velocity. This also works
        // when the Animator is on a child whose local transform barely moves.
        float speed = measuredSpeed;
        if (characterController != null)
        {
            Vector3 velocity = characterController.velocity;
            velocity.y = 0f;
            speed = velocity.magnitude;
        }

        SetFloatIfPresent(speedParameter, downed ? 0f : speed, speedDampTime);
        bool grounded = characterController == null || characterController.isGrounded;
        SetBoolIfPresent(groundedParameter, grounded);
        SetFloatIfPresent(verticalSpeedParameter,
            characterController != null ? characterController.velocity.y : 0f, speedDampTime);
        SetBoolIfPresent(crouchParameter, crouching);
        SetBoolIfPresent(downedParameter, downed);
        SetBoolIfPresent(aimParameter, aiming);
        SetBoolIfPresent(lobbyIdleParameter, lobbyIdle);
    }

    public void SetCrouching(bool value) => crouching = value;

    public void SetDowned(bool value)
    {
        downed = value;
        if (!value) return;

        // Clear queued combat one-shots so a late input cannot interrupt the
        // downed pose on the next Animator evaluation.
        ResetTriggerIfPresent(jumpTrigger);
        ResetTriggerIfPresent(fireTrigger);
        ResetTriggerIfPresent(reloadTrigger);
        ResetTriggerIfPresent(hitTrigger);
        ResetTriggerIfPresent(reviveTrigger);
    }

    public void SetAiming(bool value) => aiming = value;
    public void SetLobbyIdle(bool value) => lobbyIdle = value;
    public void PlayJump() { if (!downed) TriggerIfPresent(jumpTrigger); }
    public void PlayFire() { if (!downed) TriggerIfPresent(fireTrigger); }
    public void PlayReload() { if (!downed) TriggerIfPresent(reloadTrigger); }
    public void PlayHit() { if (!downed) TriggerIfPresent(hitTrigger); }
    public void PlayDeath()
    {
        // Death must take precedence over any buffered one-shot combat action.
        ResetTriggerIfPresent(jumpTrigger);
        ResetTriggerIfPresent(fireTrigger);
        ResetTriggerIfPresent(reloadTrigger);
        ResetTriggerIfPresent(hitTrigger);
        ResetTriggerIfPresent(reviveTrigger);
        TriggerIfPresent(deathTrigger);
    }

    public void PlayRevive()
    {
        ResetTriggerIfPresent(jumpTrigger);
        ResetTriggerIfPresent(fireTrigger);
        ResetTriggerIfPresent(reloadTrigger);
        ResetTriggerIfPresent(hitTrigger);
        ResetTriggerIfPresent(deathTrigger);
        TriggerIfPresent(reviveTrigger);
    }

    private bool HasParameter(string parameterName, AnimatorControllerParameterType type)
    {
        if (animator == null || string.IsNullOrEmpty(parameterName)) return false;
        foreach (AnimatorControllerParameter parameter in animator.parameters)
            if (parameter.name == parameterName && parameter.type == type) return true;
        return false;
    }

    private void SetFloatIfPresent(string parameterName, float value, float damp)
    {
        if (HasParameter(parameterName, AnimatorControllerParameterType.Float))
            animator.SetFloat(parameterName, value, damp, Time.deltaTime);
    }

    private void SetBoolIfPresent(string parameterName, bool value)
    {
        if (HasParameter(parameterName, AnimatorControllerParameterType.Bool))
            animator.SetBool(parameterName, value);
    }

    private void ResetTriggerIfPresent(string parameterName)
    {
        if (HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
            animator.ResetTrigger(parameterName);
    }

    private void TriggerIfPresent(string parameterName)
    {
        if (HasParameter(parameterName, AnimatorControllerParameterType.Trigger))
            animator.SetTrigger(parameterName);
    }
}