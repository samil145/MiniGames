using System.Collections;
using UnityEngine;
using TMPro;

public class GroundingInputField : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text placeholderText;
    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.4f;

    private System.Action onSubmit;

    public void Init(System.Action onSubmitCallback, string placeholder)
    {
        onSubmit = onSubmitCallback;
        placeholderText.text = placeholder;
        inputField.onEndEdit.AddListener(OnEndEdit);
    }

    private void OnEndEdit(string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            inputField.interactable = false;
            StartCoroutine(FadeOut());
        }
    }

    private IEnumerator FadeOut()
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1, 0, t / fadeDuration);
            yield return null;
        }

        onSubmit?.Invoke();
        Destroy(gameObject);
    }
}
