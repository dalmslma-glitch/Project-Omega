using UnityEngine;
using UnityEngine.UI;
using ProjectOmega;

/// <summary>
/// Optional legacy-UI HUD binder for soldier health, weapon ammunition and mission progress.
/// Assign Text and Slider references in the Inspector; no prefab or scene is generated automatically.
/// </summary>
public class OmegaHUDController : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private SoldierHealth soldierHealth;
    [SerializeField] private WeaponController weapon;
    [SerializeField] private MissionDirector mission;
    [SerializeField] private WeaponInventory weaponInventory;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Text healthText;
    [SerializeField] private Text magazineText;
    [SerializeField] private Text reserveAmmoText;
    [SerializeField] private Text missionProgressText;

    private void Awake()
    {
        if (weaponInventory == null)
            weaponInventory = GetComponentInParent<WeaponInventory>();
        if (soldierHealth == null)
            soldierHealth = GetComponentInParent<SoldierHealth>();
        if (mission == null)
            mission = FindObjectOfType<MissionDirector>();
    }

    private void OnEnable()
    {
        if (soldierHealth != null)
        {
            soldierHealth.onHealthChanged.AddListener(UpdateHealth);
            UpdateHealth(soldierHealth.CurrentHealth);
        }

        if (weaponInventory != null)
        {
            weaponInventory.onWeaponChanged.AddListener(OnWeaponChanged);
            if (weaponInventory.CurrentWeapon != null)
                SetWeapon(weaponInventory.CurrentWeapon);
            else
                BindWeapon(weapon);
        }
        else
        {
            BindWeapon(weapon);
        }

        if (mission != null)
        {
            mission.OnProgressChanged.AddListener(UpdateMissionProgress);
            UpdateMissionProgress(mission.CompletedObjectives, mission.RequiredObjectives);
        }
    }

    private void OnDisable()
    {
        if (soldierHealth != null)
            soldierHealth.onHealthChanged.RemoveListener(UpdateHealth);

        UnbindWeapon(weapon);
        if (weaponInventory != null)
            weaponInventory.onWeaponChanged.RemoveListener(OnWeaponChanged);

        if (mission != null)
            mission.OnProgressChanged.RemoveListener(UpdateMissionProgress);
    }

    public void SetWeapon(WeaponController nextWeapon)
    {
        UnbindWeapon(weapon);
        weapon = nextWeapon;
        if (isActiveAndEnabled) BindWeapon(weapon);
    }

    private void OnWeaponChanged(int previousSlot, int currentSlot)
    {
        if (weaponInventory == null) return;
        SetWeapon(weaponInventory.GetWeaponAt(currentSlot));
    }

    private void BindWeapon(WeaponController source)
    {
        if (source == null) return;
        source.onAmmoChanged.AddListener(UpdateMagazine);
        source.onReserveAmmoChanged.AddListener(UpdateReserveAmmo);
        UpdateMagazine(source.CurrentAmmo);
        UpdateReserveAmmo(source.ReserveAmmo);
    }

    private void UnbindWeapon(WeaponController source)
    {
        if (source == null) return;
        source.onAmmoChanged.RemoveListener(UpdateMagazine);
        source.onReserveAmmoChanged.RemoveListener(UpdateReserveAmmo);
    }

    private void UpdateHealth(float value)
    {
        if (healthSlider != null)
        {
            float max = soldierHealth != null ? soldierHealth.maxHealth : 100f;
            healthSlider.value = max > 0f ? Mathf.Clamp01(value / max) : 0f;
        }
        if (healthText != null)
            healthText.text = Mathf.CeilToInt(value).ToString();
    }

    private void UpdateMagazine(float value)
    {
        if (magazineText != null)
            magazineText.text = Mathf.CeilToInt(value).ToString();
    }

    private void UpdateReserveAmmo(int value)
    {
        if (reserveAmmoText != null)
            reserveAmmoText.text = value.ToString();
    }

    private void UpdateMissionProgress(int completed, int required)
    {
        if (missionProgressText != null)
            missionProgressText.text = completed + " / " + required;
    }
}