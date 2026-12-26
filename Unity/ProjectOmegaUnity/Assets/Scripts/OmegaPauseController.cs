using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Mobile-friendly pause controller. Wire PausePressed and ResumePressed to UI buttons.
/// </summary>
public class OmegaPauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseRoot;
    [SerializeField] private bool pauseOnStart;
    [SerializeField] private bool allowEscapeKey = true;

    public UnityEvent onPaused = new UnityEvent();
    public UnityEvent onResumed = new UnityEvent();

    public bool IsPaused { get; private set; }

    private void Start()
    {
        if (pauseOnStart) Pause();
        else Resume();
    }

    private void Update()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        // Input.GetKeyDown throws when the project is configured for the new
        // Input System only. Touch pause/resume buttons work in either mode.
        if (allowEscapeKey && Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) Resume();
            else Pause();
        }
#endif
    }

    public void Pause()
    {
        if (IsPaused) return;
        IsPaused = true;
        Time.timeScale = 0f;
        if (pauseRoot != null) pauseRoot.SetActive(true);
        onPaused?.Invoke();
    }

    public void Resume()
    {
        bool wasPaused = IsPaused;
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseRoot != null) pauseRoot.SetActive(false);
        if (wasPaused) onResumed?.Invoke();
    }

    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    public void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.Scene active =
            UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        UnityEngine.SceneManagement.SceneManager.LoadScene(active.buildIndex);
    }

    public void QuitToMainMenu(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }

    private void OnDisable()
    {
        if (IsPaused) Resume();
    }

    private void OnDestroy()
    {
        if (Time.timeScale == 0f) Time.timeScale = 1f;
    }
}