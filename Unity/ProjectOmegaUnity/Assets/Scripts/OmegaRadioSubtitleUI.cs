using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays localized radio subtitles and briefly fades the subtitle panel
/// after each voice line. Missing voice audio never suppresses authored text.
/// </summary>
[DisallowMultipleComponent]
public sealed class OmegaRadioSubtitleUI : MonoBehaviour
{
    [SerializeField] private OmegaRadioVoiceController radio;
    [SerializeField] private Text subtitleText;
    [SerializeField] private CanvasGroup panel;
    [SerializeField, Min(0.5f)] private float visibleSeconds = 3.8f;
    [SerializeField, Min(0.05f)] private float fadeSeconds = 0.45f;

    private Coroutine hideRoutine;

    private void Awake()
    {
        if (panel == null) panel = GetComponent<CanvasGroup>();
        if (panel != null) panel.alpha = 0f;
        if (subtitleText != null) subtitleText.text = string.Empty;
    }

    private void OnEnable()
    {
        if (radio != null)
            radio.onSubtitleChanged.AddListener(ShowSubtitle);
    }

    private void OnDisable()
    {
        if (radio != null)
            radio.onSubtitleChanged.RemoveListener(ShowSubtitle);
        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }
    }

    public void SetRadio(OmegaRadioVoiceController source)
    {
        if (radio == source) return;
        if (isActiveAndEnabled && radio != null)
            radio.onSubtitleChanged.RemoveListener(ShowSubtitle);
        radio = source;
        if (isActiveAndEnabled && radio != null)
            radio.onSubtitleChanged.AddListener(ShowSubtitle);
    }

    public void ShowSubtitle(string value)
    {
        if (subtitleText == null) return;
        subtitleText.text = value ?? string.Empty;
        if (panel != null) panel.alpha = 1f;

        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(visibleSeconds);

        if (panel == null)
        {
            if (subtitleText != null) subtitleText.text = string.Empty;
            hideRoutine = null;
            yield break;
        }

        float elapsed = 0f;
        float startAlpha = panel.alpha;
        while (elapsed < fadeSeconds)
        {
            elapsed += Time.deltaTime;
            panel.alpha = Mathf.Lerp(startAlpha, 0f,
                Mathf.Clamp01(elapsed / Mathf.Max(0.05f, fadeSeconds)));
            yield return null;
        }

        panel.alpha = 0f;
        if (subtitleText != null) subtitleText.text = string.Empty;
        hideRoutine = null;
    }
}
