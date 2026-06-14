using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EndManager : MonoBehaviour
{
    [Header("UI")]
    public Image fadeImage;
    public GameObject gameOverPanel;
    public GameObject pauseSystem;

    [Header("Player & Animation")]
    public MonoBehaviour playerController;
    public Animator animator;
    public string walkAndFallAnimation = "WalkAndFall";
    public string turnInBedAnimation = "TurnInBed";

    [Header("Teleport")]
    public Transform bedPosition;

    [Header("Settings")]
    public string menuSceneName = "MainMenu";
    public float thudDelay = 14f;
    public float audioFadeDuration = 5f;

    [Header("Audio")]
    public AudioSource footstepsAudio;
    public AudioSource doorCloseAudio;
    public AudioSource thudAudio;
    public AudioSource buzzingAudio;
    public AudioSource heartbeatAudio;

    public void StartEndSequence()
    {
        StartCoroutine(EndSequenceRoutine());
    }

    IEnumerator EndSequenceRoutine()
    {
        playerController.enabled = false;
        pauseSystem.SetActive(false);
        BackgroundMusicManager.Instance.FadeToMix(0f, 0.01f, 0.1f, 0.1f, 2f);

        animator.enabled = true;
        animator.Play(walkAndFallAnimation);

        if (heartbeatAudio != null)
        {
            heartbeatAudio.volume = 1f;
            heartbeatAudio.Play();
        }

        if (buzzingAudio != null)
        {
            buzzingAudio.volume = 0f;
            buzzingAudio.Play();

            float t = 0;
            while (t < audioFadeDuration)
            {
                t += Time.deltaTime;
                float normalizedTime = t / audioFadeDuration;

                buzzingAudio.volume = normalizedTime;
                if (heartbeatAudio != null)
                    heartbeatAudio.volume = 1f - normalizedTime;

                yield return null;
            }
        }

        if (heartbeatAudio != null) heartbeatAudio.Stop();

        float remainingTimeBeforeThud = thudDelay - audioFadeDuration;
        if (remainingTimeBeforeThud > 0)
            yield return new WaitForSeconds(remainingTimeBeforeThud);

        yield return StartCoroutine(Fade(0, 1, 0.5f));
        yield return StartCoroutine(Fade(1, 0.3f, 0.2f));
        yield return StartCoroutine(Fade(0.3f, 1, 0.5f));

        if (thudAudio != null)
            thudAudio.Play();

        yield return new WaitForSeconds(3f);

        if (buzzingAudio != null) buzzingAudio.Stop();
        if (thudAudio != null) thudAudio.Stop();



        if (footstepsAudio != null)
            footstepsAudio.Play();

        playerController.transform.position = bedPosition.position;
        playerController.transform.rotation = bedPosition.rotation;

        yield return new WaitForSeconds(1f);

        animator.Play(turnInBedAnimation);
        yield return StartCoroutine(Fade(1, 0, 1.5f));

        yield return new WaitForSeconds(6.5f);

        if (doorCloseAudio != null)
            doorCloseAudio.Play();

        yield return StartCoroutine(Fade(0, 1, 1.5f));

        BackgroundMusicManager.Instance.FadeToMix(0.5f, 0f, 0f, 0f, 10f);


        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        yield return new WaitForSeconds(10f);

        PlayerPrefs.DeleteKey("HasSaveData");
        PlayerPrefs.DeleteKey("PlayerX");
        PlayerPrefs.DeleteKey("PlayerY");
        PlayerPrefs.DeleteKey("PlayerZ");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(menuSceneName);
    }

    IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float t = 0;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(startAlpha, endAlpha, t / duration);
            Color c = fadeImage.color;
            c.a = a;
            fadeImage.color = c;
            yield return null;
        }
        fadeImage.color = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, endAlpha);
    }
}