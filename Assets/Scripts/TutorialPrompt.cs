using System.Collections;
using UnityEngine;
using TMPro; 

public class TutorialPrompt : MonoBehaviour
{
    [Header("UI Reference Elements")]
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private CanvasGroup uiCanvasGroup;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {            
            StartCoroutine(ShowAndHideRoutine());
        }
    }
    private IEnumerator ShowAndHideRoutine()
    {

        BoxCollider b = GetComponent<BoxCollider>();
        if (b != null) b.enabled = false;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        promptText.text = "<color=#FF3B30>■ RED Material</color>\\n\r\n<b>Phase:</b> Phasable only from <color=#FF9500>ABOVE</color>.\r\n<b>Effect:</b> Drags you <color=#FF3B30>DOWNWARD</color> if inside.";        
        yield return StartCoroutine(Fade(0, 1)); 
        
        yield return null;        
        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));        
        promptText.text = "<color=#007AFF>■ BLUE Material</color>\n\n<b>Phase:</b> Phasable only from <color=#FF9500>BELOW</color>.\n<b>Effect:</b> Launches you <color=#007AFF>UPWARD</color> if inside.";

        yield return null;

        yield return new WaitUntil(() => Input.GetMouseButtonDown(0));

        
        yield return StartCoroutine(Fade(1, 0));

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        this.enabled = false;
        Destroy(this.gameObject);
    }

    private IEnumerator Fade(float start, float end)
    {
        if (uiCanvasGroup == null) yield break;

        float duration = 0.4f; // Clean fade speed
        float elapsed = 0f;

        while (elapsed < duration)
        {            
            elapsed += Time.unscaledDeltaTime;
            uiCanvasGroup.alpha = Mathf.Lerp(start, end, elapsed / duration);
            yield return null;
        }
        uiCanvasGroup.alpha = end;
    }
}