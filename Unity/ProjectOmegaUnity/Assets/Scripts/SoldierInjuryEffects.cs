using ProjectOmega;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Converts repeated arm and leg hitbox damage into persistent combat penalties.
/// A successful revive restores functional mobility and weapon handling.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(SoldierHealth))]
public sealed class SoldierInjuryEffects : MonoBehaviour
{
    [Header("Injury thresholds")]
    [SerializeField, Min(1f)] private float armInjuryThreshold = 35f;
    [SerializeField, Min(1f)] private float legInjuryThreshold = 30f;
    [SerializeField, Range(0.25f, 1f)] private float severeArmFireRate = 0.6f;
    [SerializeField, Range(0.25f, 1f)] private float severeLegMovementSpeed = 0.5f;

    [Header("Linked systems")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private SquadTacticalMember squadTactics;
    [SerializeField] private EnemyAI enemyAI;
    [SerializeField] private SoldierCoverController coverController;
    [SerializeField] private SoldierHealth health;

    public UnityEvent<float> onArmInjuryChanged = new UnityEvent<float>();
    public UnityEvent<float> onLegInjuryChanged = new UnityEvent<float>();

    public float ArmInjury => armDamage;
    public float LegInjury => legDamage;
    public bool HasArmInjury => armDamage >= armInjuryThreshold;
    public bool HasLegInjury => legDamage >= legInjuryThreshold;

    private float armDamage;
    private float legDamage;

    private void Awake()
    {
        if (health == null) health = GetComponent<SoldierHealth>();
        if (playerMovement == null) playerMovement = GetComponent<PlayerMovement>();
        if (weaponController == null)
            weaponController = GetComponentInChildren<WeaponController>(true);
        ResolveLinkedSystems();
        ApplyPenalties();
    }

    private void OnEnable()
    {
        if (health == null) health = GetComponent<SoldierHealth>();
        if (health != null) health.onRevived.AddListener(ResetInjuries);
    }

    private void OnDisable()
    {
        if (health != null) health.onRevived.RemoveListener(ResetInjuries);
    }

    public void ApplyZoneDamage(SoldierDamageZone.BodyZone zone, float appliedDamage)
    {
        if (appliedDamage <= 0f || health == null || health.IsDead) return;

        switch (zone)
        {
            case SoldierDamageZone.BodyZone.Arm:
                armDamage += appliedDamage;
                onArmInjuryChanged?.Invoke(armDamage);
                ApplyPenalties();
                break;

            case SoldierDamageZone.BodyZone.Leg:
                legDamage += appliedDamage;
                onLegInjuryChanged?.Invoke(legDamage);
                ApplyPenalties();
                break;
        }
    }

    public void ResetInjuries()
    {
        armDamage = 0f;
        legDamage = 0f;
        onArmInjuryChanged?.Invoke(armDamage);
        onLegInjuryChanged?.Invoke(legDamage);
        ApplyPenalties();
    }

    private void ResolveLinkedSystems()
    {
        // Scene bootstrap may add the weapon, AI and squad controllers after
        // this component's Awake. Resolve again when damage is applied so
        // injury effects never silently miss late-created gameplay systems.
        if (health == null) health = GetComponent<SoldierHealth>();
        if (playerMovement == null) playerMovement = GetComponent<PlayerMovement>();
        if (weaponController == null)
            weaponController = GetComponentInChildren<WeaponController>(true);
        if (squadTactics == null) squadTactics = GetComponent<SquadTacticalMember>();
        if (enemyAI == null) enemyAI = GetComponent<EnemyAI>();
        if (coverController == null) coverController = GetComponent<SoldierCoverController>();
    }

    private void ApplyPenalties()
    {
        ResolveLinkedSystems();
        float armProgress = Mathf.Clamp01(armDamage / Mathf.Max(1f, armInjuryThreshold));
        float legProgress = Mathf.Clamp01(legDamage / Mathf.Max(1f, legInjuryThreshold));

        float fireRateMultiplier = Mathf.Lerp(1f, severeArmFireRate, armProgress);
        float movementMultiplier = Mathf.Lerp(1f, severeLegMovementSpeed, legProgress);

        if (weaponController != null)
            weaponController.SetInjuryFireRateMultiplier(fireRateMultiplier);
        if (playerMovement != null)
            playerMovement.SetInjurySpeedMultiplier(movementMultiplier);
        if (squadTactics != null)
            squadTactics.SetInjurySpeedMultiplier(movementMultiplier);
        if (enemyAI != null)
            enemyAI.SetInjurySpeedMultiplier(movementMultiplier);
        if (coverController != null)
            coverController.SetMovementSpeedMultiplier(movementMultiplier);
    }
}
