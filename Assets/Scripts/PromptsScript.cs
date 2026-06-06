using UnityEngine;
using System.Collections;

public class PromptsScript : MonoBehaviour
{
    public CanvasGroup promptCanvasGroup;
    public float fadeDuration = 0.5f;
    public float displayDuration = 3.0f;
    private bool hasShown = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasShown)
        {
            hasShown = true;
            StartCoroutine(ShowAndHideRoutine());
        }
    }

    IEnumerator ShowAndHideRoutine()
    {
        BoxCollider b = GetComponent<BoxCollider>();
        if (b != null)
            b.enabled = false;
        yield return StartCoroutine(Fade(0, 1));
        yield return new WaitForSeconds(displayDuration);
        yield return StartCoroutine(Fade(1, 0));

        this.enabled = false;
        Destroy(this.gameObject);

    }

    IEnumerator Fade(float startAlpha, float targetAlpha)
    {
        float time = 0;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            promptCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / fadeDuration);
            yield return null;
        }
        promptCanvasGroup.alpha = targetAlpha;
    }
}