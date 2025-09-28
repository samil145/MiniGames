using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;

public class GroundingButton : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.4f;

    public void StartFadeOut(System.Action onComplete)
    {
        StartCoroutine(FadeAndDestroy(onComplete));
    }

    private IEnumerator FadeAndDestroy(System.Action onComplete)
    {
        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1, 0, t / fadeDuration);
            yield return null;
        }
        onComplete?.Invoke();
        Destroy(gameObject);
    }
}
