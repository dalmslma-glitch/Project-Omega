using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Stops player controls and displays a defeat overlay when the player is eliminated.</summary>
[DisallowMultipleComponent]
public sealed class OmegaPlayerDeathController : MonoBehaviour
{
    [SerializeField] private SoldierHealth playerHealth;
    [SerializeField] private Behaviour[] controlsToDisable;
    [SerializeField] private GameObject deathRoot;
    [SerializeField] private Text deathText;
    [SerializeField] private string mainMenuScene = "MainMenu";

    private string missionSceneName;

    private void Awake()
    {
        missionSceneName = SceneManager.GetActiveScene().name;
        if (playerHealth == null) playerHealth = GetComponent<SoldierHealth>();
    }

    private void OnEnable()
    {
        if (playerHealth != null) playerHealth.onDeath.AddListener(ShowDefeat);
    }

    private void OnDisable()
    {
        if (playerHealth != null) playerHealth.onDeath.RemoveListener(ShowDefeat);
    }

    private void ShowDefeat()
    {
        if (controlsToDisable != null)
            foreach (Behaviour control in controlsToDisable)
                if (control != null) control.enabled = false;
        if (deathText != null) deathText.text = "تم القضاء على الجندي";
        if (deathRoot != null) deathRoot.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RetryMission()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(missionSceneName);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}