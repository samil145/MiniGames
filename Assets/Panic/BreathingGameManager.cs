using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BreathingGameManager : MonoBehaviour
{
    public Image balloonImage;

    public TMP_Text instructionText;
    public Button startPauseButton;
    public TMP_Text startPauseText;

    public Button continueButton;
    public TMP_Text continueButtonText;
    public Button restartButton;
    public TMP_Text restartButtonText;

    public Button exitButton;
    public GameObject exitPanel;
    public TMP_Text exitPanelText;
    public Button yesExitButton;
    public Button noExitButton;

    private Coroutine breathingRoutine;
    private bool isPaused = false;
    private bool isRunning = false;
    private bool isPausedByExitPanel = false;
    private bool wasRunningBeforeExitPanel = false;

    private float scaleMin = 1f, scaleMax = 1.5f;

    private enum BreathingPhase { Inhale, Hold, Exhale }

    void Start()
    {
        startPauseButton.onClick.AddListener(OnStartPausePressed);
        continueButton.onClick.AddListener(OnContinuePressed);
        restartButton.onClick.AddListener(OnRestartPressed);
        exitButton.onClick.AddListener(OnExitPressed);
        yesExitButton.onClick.AddListener(OnYesExitPressed);
        noExitButton.onClick.AddListener(OnNoExitPressed);

        ResetToStartState();
    }

    void ResetToStartState()
    {
        StopAllCoroutines();
        breathingRoutine = null;
        isPaused = false;
        isRunning = false;
        isPausedByExitPanel = false;

        balloonImage.rectTransform.localScale = Vector3.one;
        instructionText.text = "Nefes al: 4.0";

        startPauseText.text = "Başla";
        startPauseButton.gameObject.SetActive(true);
        continueButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        exitPanel.SetActive(false);
    }

    void OnStartPausePressed()
    {
        if (!isRunning)
        {
            StartCoroutine(ShowBeReadyAndStartCycle());
            isRunning = true;
            startPauseText.text = "Duraklat";
        }
        else
        {
            PauseGame();
        }
    }

    void PauseGame()
    {
        isPaused = true;
        continueButton.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
        startPauseButton.gameObject.SetActive(false);
    }

    void OnContinuePressed()
    {
        StartCoroutine(ShowBeReadyAndResume());
    }

    void OnRestartPressed()
    {
        StartCoroutine(AnimateBalloonToStartThenReset());
    }

    void OnExitPressed()
    {
        wasRunningBeforeExitPanel = isRunning && !isPaused;
        isPaused = true;
        isPausedByExitPanel = true;
        exitPanel.SetActive(true);
    }

    void OnYesExitPressed()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnNoExitPressed()
    {
        exitPanel.SetActive(false);

        if (wasRunningBeforeExitPanel)
        {
            StartCoroutine(ShowBeReadyAndResume());
        }
        else
        {
            isPaused = true; // remain paused
        }

        isPausedByExitPanel = false;
    }

    IEnumerator ShowBeReadyAndStartCycle()
    {
        instructionText.text = "Hazır ol...";
        yield return new WaitForSecondsRealtime(2f);
        isPaused = false;
        breathingRoutine = StartCoroutine(BreathingCycle());
    }

    IEnumerator ShowBeReadyAndResume()
    {
        instructionText.text = "Hazır ol...";
        yield return new WaitForSecondsRealtime(2f);

        isPaused = false;
        continueButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        startPauseButton.gameObject.SetActive(true);
    }

    IEnumerator AnimateBalloonToStartThenReset()
    {
        continueButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        startPauseButton.gameObject.SetActive(false);

        Vector3 currentScale = balloonImage.rectTransform.localScale;
        float duration = 1f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            balloonImage.rectTransform.localScale = Vector3.Lerp(currentScale, Vector3.one, elapsed / duration);
            yield return null;
        }

        balloonImage.rectTransform.localScale = Vector3.one;
        ResetToStartState();
    }

    IEnumerator BreathingCycle()
    {
        while (true)
        {
            yield return RunPhase("Nefes al", 4f, balloonImage.rectTransform.localScale, Vector3.one * scaleMax);
            yield return RunPhase("Nefesini tut", 7f, balloonImage.rectTransform.localScale, balloonImage.rectTransform.localScale, false);
            yield return RunPhase("Nefes ver", 8f, balloonImage.rectTransform.localScale, Vector3.one * scaleMin);
        }
    }

    IEnumerator RunPhase(string label, float duration, Vector3 fromScale, Vector3 toScale, bool animate = true)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (!isPaused)
            {
                elapsed += Time.unscaledDeltaTime;
                float remaining = Mathf.Clamp(duration - elapsed, 0f, duration);
                instructionText.text = $"{label}: {remaining:F1}";
                if (animate)
                {
                    balloonImage.rectTransform.localScale = Vector3.Lerp(fromScale, toScale, elapsed / duration);
                }
            }
            yield return null;
        }

        if (animate)
        {
            balloonImage.rectTransform.localScale = toScale;
        }
    }
}
