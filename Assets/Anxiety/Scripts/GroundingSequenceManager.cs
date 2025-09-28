using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GroundingSequenceManager : MonoBehaviour
{
    [System.Serializable]
    public class Step
    {
        public string name;
        public string promptText;
        public string inputPlaceholderText;
        public GameObject imagePanel;
        public List<Transform> spawnPoints;
    }

    public List<Step> steps;
    public GameObject inputFieldPrefab;
    public Transform buttonContainer;

    public TextMeshProUGUI promptTextUI;
    public GameObject promptPanel;

    public GameObject startPanel;
    public CanvasGroup startCanvasGroup;
    public Button startOkButton;

    public GameObject endPanel;
    public CanvasGroup endCanvasGroup;
    public Button restartButton;
    public Button exitButton;

    private int currentStepIndex = 0;
    private int buttonsRemaining = 0;
    private bool isFirstRun = true;

    void Start()
    {
        startPanel.SetActive(true);
        endPanel.SetActive(false);

        startCanvasGroup.alpha = 1f;
        endCanvasGroup.alpha = 0f;

        startOkButton.onClick.AddListener(() =>
        {
            StartCoroutine(FadeCanvasGroup(startCanvasGroup, 1f, 0f, 0.5f, () =>
            {
                startPanel.SetActive(false);
                isFirstRun = false;
                promptPanel.SetActive(true);
                StartStep(0);
            }));
        });

        restartButton.onClick.AddListener(RestartGame);
        exitButton.onClick.AddListener(QuitApp);
    }

    void StartStep(int index)
    {
        currentStepIndex = index;
        var step = steps[index];
        buttonsRemaining = step.spawnPoints.Count;

        step.imagePanel.SetActive(true);
        promptTextUI.text = step.promptText;

        for (int i = 0; i < buttonsRemaining; i++)
        {
            GameObject fieldObj = Instantiate(inputFieldPrefab, buttonContainer);
            fieldObj.transform.position = step.spawnPoints[i].position;

            var groundingField = fieldObj.GetComponent<GroundingInputField>();
            groundingField.Init(() =>
            {
                buttonsRemaining--;
                if (buttonsRemaining <= 0)
                    StartCoroutine(NextStepWithTransition());
            }, step.inputPlaceholderText);
        }
    }

    private IEnumerator NextStepWithTransition()
    {
        var currentPanel = steps[currentStepIndex].imagePanel;
        CanvasGroup currentGroup = currentPanel.GetComponent<CanvasGroup>();

        yield return StartCoroutine(FadeCanvasGroup(currentGroup, 1f, 0f, 0.5f));
        currentPanel.SetActive(false);

        foreach (Transform child in buttonContainer)
            Destroy(child.gameObject);

        currentStepIndex++;

        if (currentStepIndex < steps.Count)
        {
            var nextStep = steps[currentStepIndex];
            var nextGroup = nextStep.imagePanel.GetComponent<CanvasGroup>();

            nextStep.imagePanel.SetActive(true);
            nextGroup.alpha = 0f;

            StartStep(currentStepIndex);
            yield return StartCoroutine(FadeCanvasGroup(nextGroup, 0f, 1f, 0.5f));
        }
        else
        {
            EndSession();
        }
    }

    private void EndSession()
    {
        promptTextUI.text = "";
        endPanel.SetActive(true);
        StartCoroutine(FadeCanvasGroup(endCanvasGroup, 0f, 1f, 0.5f));
    }

    private void RestartGame()
    {
        // Clean up previous UI
        foreach (Transform child in buttonContainer)
            Destroy(child.gameObject);

        foreach (var step in steps)
        {
            step.imagePanel.SetActive(false);
            var cg = step.imagePanel.GetComponent<CanvasGroup>();
            if (cg != null)
                cg.alpha = 0f;
        }

        endPanel.SetActive(false);
        currentStepIndex = 0;

        // Fade in first step’s panel
        var firstStep = steps[0];
        firstStep.imagePanel.SetActive(true);
        var firstCanvasGroup = firstStep.imagePanel.GetComponent<CanvasGroup>();

        StartCoroutine(FadeCanvasGroup(firstCanvasGroup, 0f, 1f, 0.5f, () =>
        {
            StartStep(0);
        }));
    }


    private void QuitApp()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup group, float from, float to, float duration, System.Action onComplete = null)
    {
        float t = 0f;
        group.alpha = from;

        while (t < duration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        group.alpha = to;
        onComplete?.Invoke();
    }
}
