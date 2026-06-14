using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; 


public class IntroManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject storyPanel;

    public GameObject namePanel;

    public Image fadeImage;

    [Header("Player + Pause System")]
    public Animator animator;
    public MonoBehaviour playerController;
    public GameObject pauseSystem;

    [Header("Animations")]
    public string turnInBedAnimation = "TurnInBed";
    public string getUpAnimation = "GetUp";

    [Header("Audio")]
    public AudioSource footstepsAudio;
    public AudioSource sirenAudio;
    public AudioSource doorCloseAudio;


    [Header("Timings")]
    public float storyDuration = 15f;
    public float nameDuration = 3f;
    public float sleepBlackScreenDuration = 2f;
    public float fadeDuration = 1.5f;

    private void Start()
    {
        if(MainMenu.isNewGame)
        {
                StartCoroutine(IntroSequence());
            }
        else
            {
            playerController.enabled = true;
            pauseSystem.SetActive(true);
            animator.enabled = false;
            storyPanel.SetActive(false);
            namePanel.SetActive(false);
            SetFadeAlpha(0);
        }
    }

    IEnumerator IntroSequence()
    {
        // Disable controls
        playerController.enabled = false;
        pauseSystem.SetActive(false);
        animator.enabled = true;
        BackgroundMusicManager.Instance.FadeToMix(0f, 0.01f, 0.1f, 0.1f, 2f);

        // Start with black screen
        SetFadeAlpha(1);

        //--------------------------------
        // STORY PANEL
        //--------------------------------

        storyPanel.SetActive(true);

        if (footstepsAudio != null)
            footstepsAudio.Play();

        yield return new WaitForSeconds(footstepsAudio.clip.length);

        storyPanel.SetActive(false);

        //--------------------------------
        // CHARACTER NAME
        //--------------------------------

        namePanel.SetActive(true);


        if (doorCloseAudio != null)
            doorCloseAudio.Play();

        yield return new WaitForSeconds(doorCloseAudio.clip.length);

        if (doorCloseAudio != null)
            doorCloseAudio.Stop();

        namePanel.SetActive(false);


        //--------------------------------
        // TURN IN BED
        //--------------------------------

        animator.Play(turnInBedAnimation);
        yield return StartCoroutine(FadeFromBlack());


        yield return new WaitForSeconds(5f);

        //--------------------------------
        // FALL ASLEEP
        //--------------------------------

        yield return StartCoroutine(FadeToBlack());

        if (footstepsAudio != null)
            footstepsAudio.Stop();

        yield return new WaitForSeconds(1f);

        //--------------------------------
        // SIREN + WAKE UP FLASHES
        //--------------------------------

        if (sirenAudio != null)
            sirenAudio.Play();

        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(FadeFlash());
        yield return new WaitForSeconds(0.15f);

        yield return StartCoroutine(FadeFlash());
        yield return new WaitForSeconds(0.15f);

        yield return StartCoroutine(FadeFlash());

        yield return new WaitForSeconds(1.5f);

        yield return StartCoroutine(FadeFromBlack());

        //--------------------------------
        // GET UP
        //--------------------------------

        BackgroundMusicManager.Instance.FadeToMix(0.15f, 0.02f, 0.08f, 0.1f, 4f);

        animator.Play(getUpAnimation);

        yield return new WaitForSeconds(10f);

        if (sirenAudio != null)
            sirenAudio.Stop();

        animator.enabled = false;
        playerController.enabled = true;
        pauseSystem.SetActive(true);
    }

    IEnumerator FadeToBlack()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            float alpha = t / fadeDuration;
            SetFadeAlpha(alpha);

            yield return null;
        }

        SetFadeAlpha(1);
    }

    IEnumerator FadeFromBlack()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            float alpha = 1 - (t / fadeDuration);
            SetFadeAlpha(alpha);

            yield return null;
        }

        SetFadeAlpha(0);
    }

    IEnumerator FadeFlash()
    {
        float t = 0f;

        while (t < 0.25f)
        {
            t += Time.deltaTime;

            float alpha = Mathf.Lerp(1f, 0.4f, t / 0.25f);
            SetFadeAlpha(alpha);

            yield return null;
        }

        t = 0f;

        while (t < 0.25f)
        {
            t += Time.deltaTime;

            float alpha = Mathf.Lerp(0.4f, 1f, t / 0.25f);
            SetFadeAlpha(alpha);

            yield return null;
        }
    }

    void SetFadeAlpha(float alpha)
    {
        Color c = fadeImage.color;
        c.a = alpha;
        fadeImage.color = c;
    }
    
}