using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ProjectOmega;

/// <summary>Displays the mission-complete overlay and safely returns to the menu.</summary>
[DisallowMultipleComponent]
public sealed class OmegaMissionCompletionUI : MonoBehaviour
{
    [SerializeField] private MissionDirector missionDirector;
    [SerializeField] private GameObject completionRoot;
    [SerializeField] private Text completionText;
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private bool pauseOnCompletion = true;

    private void OnEnable()
    {
        if (missionDirector == null)
            missionDirector = FindObjectOfType<MissionDirector>();
        if (missionDirector != null)
            missionDirector.OnMissionCompleted.AddListener(ShowCompletion);
    }

    private void OnDisable()
    {
        if (missionDirector != null)
            missionDirector.OnMissionCompleted.RemoveListener(ShowCompletion);
    }

    private void ShowCompletion()
    {
        if (completionRoot != null) completionRoot.SetActive(true);
        if (completionText != null) completionText.text = "تم تأمين القطاع بنجاح";
        if (pauseOnCompletion) Time.timeScale = 0f;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuScene))
            SceneManager.LoadScene(mainMenuScene);
    }
}