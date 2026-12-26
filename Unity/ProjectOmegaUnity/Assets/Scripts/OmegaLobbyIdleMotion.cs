using UnityEngine;

/// <summary>
/// Subtle transform-only idle motion for lobby character showcase.
/// Add to the visual model root, not the gameplay controller root.
/// Animator idle clips can be layered on top once imported.
/// </summary>
public class OmegaLobbyIdleMotion : MonoBehaviour
{
    [SerializeField, Min(0f)] private float breathingHeight = 0.018f;
    [SerializeField, Min(0f)] private float breathingSpeed = 1.35f;
    [SerializeField, Min(0f)] private float shoulderSwayDegrees = 1.1f;
    [SerializeField, Min(0f)] private float swaySpeed = 0.75f;
    [SerializeField] private bool motionEnabled = true;

    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;
    private float phaseOffset;

    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void OnEnable()
    {
        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;
    }

    private void LateUpdate()
    {
        if (!motionEnabled) return;

        float time = Time.time + phaseOffset;
        float breathing = Mathf.Sin(time * breathingSpeed) * breathingHeight;
        float sway = Mathf.Sin(time * swaySpeed) * shoulderSwayDegrees;

        transform.localPosition = startLocalPosition + Vector3.up * breathing;
        transform.localRotation = startLocalRotation * Quaternion.Euler(0f, sway, 0f);
    }

    public void SetMotionEnabled(bool enabled)
    {
        motionEnabled = enabled;
        if (!enabled)
        {
            transform.localPosition = startLocalPosition;
            transform.localRotation = startLocalRotation;
        }
    }
}
