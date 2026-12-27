using UnityEngine;

/// <summary>
/// Procedural weapon feedback used when the source animation pack has no
/// firearm-specific shoot/reload clips. Recoil and bolt motion are applied to
/// authored weapon transforms, without pretending to be a character animation.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaWeaponFeedback : MonoBehaviour
{
    [Header("Recoil")]
    [SerializeField] private Transform recoilRoot;
    [SerializeField] private Vector3 recoilLocalOffset = new Vector3(0f, 0f, -0.075f);
    [SerializeField] private Vector3 recoilLocalEuler = new Vector3(-4.5f, 0f, 0f);
    [SerializeField, Min(0.01f)] private float recoilDuration = 0.11f;
    [SerializeField, Min(0.01f)] private float returnSpeed = 18f;

    [Header("Optional bolt / charging handle")]
    [SerializeField] private Transform bolt;
    [SerializeField] private Vector3 boltLocalOffset = new Vector3(0f, 0f, -0.045f);
    [SerializeField, Min(0.01f)] private float reloadDuration = 0.72f;

    private Vector3 recoilRestPosition;
    private Quaternion recoilRestRotation;
    private Vector3 boltRestPosition;
    private float recoilRemaining;
    private float reloadElapsed = -1f;
    private bool initialized;

    private void Awake()
    {
        if (recoilRoot == null) recoilRoot = transform;
        if (bolt == null) bolt = FindMarker(transform, "Bolt", "ChargingHandle", "Charging_Handle", "BoltCarrier");
        recoilRestPosition = recoilRoot.localPosition;
        recoilRestRotation = recoilRoot.localRotation;
        if (bolt != null) boltRestPosition = bolt.localPosition;
        initialized = true;
    }

    public void PlayFire()
    {
        EnsureInitialized();
        recoilRemaining = recoilDuration;
        if (bolt != null) reloadElapsed = -1f;
    }

    public void PlayReload()
    {
        EnsureInitialized();
        if (bolt != null) reloadElapsed = 0f;
    }

    private void Update()
    {
        if (!initialized) return;

        Vector3 targetPosition = recoilRestPosition;
        Quaternion targetRotation = recoilRestRotation;
        if (recoilRemaining > 0f)
        {
            float intensity = Mathf.Clamp01(recoilRemaining / recoilDuration);
            targetPosition += recoilLocalOffset * intensity;
            targetRotation = recoilRestRotation * Quaternion.Euler(recoilLocalEuler * intensity);
            recoilRemaining -= Time.deltaTime;
        }

        float blend = 1f - Mathf.Exp(-returnSpeed * Time.deltaTime);
        recoilRoot.localPosition = Vector3.Lerp(recoilRoot.localPosition, targetPosition, blend);
        recoilRoot.localRotation = Quaternion.Slerp(recoilRoot.localRotation, targetRotation, blend);

        if (bolt != null && reloadElapsed >= 0f)
        {
            reloadElapsed += Time.deltaTime;
            float half = reloadDuration * 0.5f;
            float phase = reloadElapsed <= half
                ? Mathf.Clamp01(reloadElapsed / half)
                : 1f - Mathf.Clamp01((reloadElapsed - half) / half);
            bolt.localPosition = boltRestPosition + boltLocalOffset * phase;
            if (reloadElapsed >= reloadDuration)
            {
                bolt.localPosition = boltRestPosition;
                reloadElapsed = -1f;
            }
        }
    }

    private void EnsureInitialized()
    {
        if (!initialized) Awake();
    }

    private static Transform FindMarker(Transform root, params string[] names)
    {
        Transform[] children = root.GetComponentsInChildren<Transform>(true);
        foreach (string name in names)
        {
            foreach (Transform child in children)
                if (child.name.Equals(name, System.StringComparison.OrdinalIgnoreCase))
                    return child;
        }
        return null;
    }
}
