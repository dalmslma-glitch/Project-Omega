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

        if (leftHandGrip == null && weaponRoot != null)
        {
            string[] gripNames = { "LeftHandGrip", "LeftHandIK", "LeftHandTarget", "hand_l" };
            Transform[] children = weaponRoot.GetComponentsInChildren<Transform>(true);
            foreach (string gripName in gripNames)
            {
                foreach (Transform child in children)
                {
                    if (!child.name.Equals(gripName, System.StringComparison.OrdinalIgnoreCase)) continue;
                    leftHandGrip = child;
                    useLeftHandIk = true;
                    break;
                }
                if (leftHandGrip != null) break;
            }
        }

        Transform hand = animator.GetBoneTransform(rightHandBone);
        if (hand == null)
        {
            Debug.LogWarning("PROJECT OMEGA: Humanoid right-hand bone was not found.", this);
            return false;
        }

        weaponRoot.SetParent(hand, false);
        weaponRoot.localPosition = weaponLocalPosition;
        weaponRoot.localRotation = Quaternion.Euler(weaponLocalEulerAngles);
        weaponRoot.localScale = weaponLocalScale;
        IsConfigured = true;
        return true;
    }

    private void OnAnimatorIK(int layerIndex)
    {
        if (!useLeftHandIk || !IsConfigured || animator == null ||
            !animator.isHuman || leftHandGrip == null)
            return;

        animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, leftHandPositionWeight);
        animator.SetIKRotationWeight(AvatarIKGoal.LeftHand, leftHandRotationWeight);
        animator.SetIKPosition(AvatarIKGoal.LeftHand, leftHandGrip.position);
        animator.SetIKRotation(AvatarIKGoal.LeftHand, leftHandGrip.rotation);
    }
}