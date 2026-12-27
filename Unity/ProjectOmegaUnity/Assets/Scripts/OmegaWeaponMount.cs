using UnityEngine;

/// <summary>
/// Attaches a weapon model to a Humanoid character's right hand and optionally
/// drives two-hand IK targets. Calibrate local offsets for each weapon prefab.
/// </summary>
[DisallowMultipleComponent]
public class OmegaWeaponMount : MonoBehaviour
{
    [Header("Rig")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform weaponRoot;
    [SerializeField] private HumanBodyBones rightHandBone = HumanBodyBones.RightHand;

    [Header("Hand placement")]
    [SerializeField] private Vector3 weaponLocalPosition = Vector3.zero;
    [SerializeField] private Vector3 weaponLocalEulerAngles = Vector3.zero;
    [SerializeField] private Vector3 weaponLocalScale = Vector3.one;

    [Header("Optional two-hand IK")]
    [SerializeField] private bool useLeftHandIk;
    [SerializeField] private Transform leftHandGrip;
    [SerializeField, Range(0f, 1f)] private float leftHandPositionWeight = 1f;
    [SerializeField, Range(0f, 1f)] private float leftHandRotationWeight = 1f;

    public bool IsConfigured { get; private set; }

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>(true);
        AttachWeaponToHand();
    }

    public bool AttachWeaponToHand()
    {
        IsConfigured = false;
        if (animator == null || !animator.isHuman || weaponRoot == null)
        {
            Debug.LogWarning("PROJECT OMEGA: Weapon mount requires a Humanoid Animator and weapon root.", this);
            return false;
        }

        // Resolve the support-hand marker with the same ambiguity checks as
        // the firing-hand marker. Never bind IK to an arbitrary duplicate.
        if (leftHandGrip == null && weaponRoot != null)
        {
            leftHandGrip = FindGripMarker(weaponRoot,
                "LeftHandGrip", "LeftHandIK", "LeftHandTarget", "hand_l");
            useLeftHandIk = leftHandGrip != null;
        }

        Transform hand = animator.GetBoneTransform(rightHandBone);
        if (hand == null)
        {
            Debug.LogWarning("PROJECT OMEGA: Humanoid right-hand bone was not found.", this);
            return false;
        }

        Transform rightGrip = FindGripMarker(weaponRoot,
            "RightHandGrip", "RightHandIK", "RightHandTarget", "hand_r");
        weaponRoot.SetParent(hand, false);
        weaponRoot.localScale = weaponLocalScale;
        if (weaponRoot.GetComponent<OmegaWeaponFeedback>() == null)
            weaponRoot.gameObject.AddComponent<OmegaWeaponFeedback>();

        // If the weapon asset supplies an authored grip marker, align that marker
        // to the palm frame. Otherwise retain the per-prefab calibrated fallback.
        if (rightGrip != null)
        {
            Quaternion gripLocalRotation = rightGrip.localRotation;
            Vector3 gripLocalPosition = rightGrip.localPosition;
            weaponRoot.localRotation = Quaternion.Inverse(gripLocalRotation);
            weaponRoot.localPosition = -(weaponRoot.localRotation * gripLocalPosition);
        }
        else
        {
            weaponRoot.localPosition = weaponLocalPosition;
            weaponRoot.localRotation = Quaternion.Euler(weaponLocalEulerAngles);
        }

        if (leftHandGrip == null)
        {
            leftHandGrip = FindGripMarker(weaponRoot,
                "LeftHandGrip", "LeftHandIK", "LeftHandTarget", "hand_l");
            useLeftHandIk = leftHandGrip != null;
        }
        IsConfigured = true;
        return true;
    }

    private static Transform FindGripMarker(Transform root, params string[] markerNames)
    {
        if (root == null) return null;
        Transform[] children = root.GetComponentsInChildren<Transform>(true);
        foreach (string markerName in markerNames)
        {
            Transform[] matches = System.Array.FindAll(children, child =>
                child != root &&
                child.name.Equals(markerName, System.StringComparison.OrdinalIgnoreCase));

            if (matches.Length == 1)
                return matches[0];

            if (matches.Length > 1)
            {
                Debug.LogWarning("PROJECT OMEGA: ambiguous weapon grip marker '" +
                    markerName + "' matched " + matches.Length +
                    " transforms; trying the next supported marker name.", root);
            }
        }
        return null;
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (animator == null || !animator.isHuman)
            return;

        // IK weights are supplied per Animator IK pass. Explicitly clear them
        // when the optional support-hand target is unavailable so stale weights
        // cannot keep pulling the left hand toward an obsolete target.
        if (!useLeftHandIk || !IsConfigured || leftHandGrip == null)
        {
            animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f);
            animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f);
            return;
        }

        animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, leftHandPositionWeight);
        animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, leftHandRotationWeight);
        animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandGrip.position);
        animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandGrip.rotation);
    }
}