using UnityEngine;
using System.Collections;

public class SimpleFader : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float fadeDuration = 1.5f;

    private void Start()
    {
        FadeToClear();
    }
    public void FadeToBlack()
    {
        StartCoroutine(FadeRoutine(1f));
    }

    public void FadeToClear()
    {
        StartCoroutine(FadeRoutine(0f));
    }

    IEnumerator FadeRoutine(float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float time = 0;

        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }
    public IEnumerator FadeToBlackRoutine()
    {        
        yield return StartCoroutine(FadeRoutine(1f));
    }
}