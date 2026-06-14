using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackgroundMusicManager : MonoBehaviour
{
    public static BackgroundMusicManager Instance { get; private set; }

    [Header("Ambient Sources")]
    public AudioSource source1;
    public AudioSource source2;
    public AudioSource source3;
    public AudioSource source4;

    private Coroutine _fadeCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SetupSource(source1);
        SetupSource(source2);
        SetupSource(source3);
        SetupSource(source4);
    }

    private void SetupSource(AudioSource source)
    {
        if (source != null)
        {
            source.loop = true;
            source.playOnAwake = true;
            source.ignoreListenerPause = true;
            if (!source.isPlaying) source.Play();
        }
    }

    public void SetAmbientMix(float vol1, float vol2, float vol3, float vol4)
    {
        if (source1) source1.volume = vol1;
        if (source2) source2.volume = vol2;
        if (source3) source3.volume = vol3;
        if (source4) source4.volume = vol4;
    }

    public void FadeOutAll(float duration)
    {
        FadeToMix(0, 0, 0, 0, duration);
    }

    public void FadeInAll(float duration, float targetVolume = 1.0f)
    {
        FadeToMix(targetVolume, targetVolume, targetVolume, targetVolume, duration);
    }

    public void FadeToMix(float v1, float v2, float v3, float v4, float duration)
    {
        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
        _fadeCoroutine = StartCoroutine(FadeRoutine(v1, v2, v3, v4, duration));
    }

    private IEnumerator FadeRoutine(float t1, float t2, float t3, float t4, float duration)
    {
        float s1 = source1 ? source1.volume : 0;
        float s2 = source2 ? source2.volume : 0;
        float s3 = source3 ? source3.volume : 0;
        float s4 = source4 ? source4.volume : 0;

        float elapsed = 0;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float pct = elapsed / duration;

            if (source1) source1.volume = Mathf.Lerp(s1, t1, pct);
            if (source2) source2.volume = Mathf.Lerp(s2, t2, pct);
            if (source3) source3.volume = Mathf.Lerp(s3, t3, pct);
            if (source4) source4.volume = Mathf.Lerp(s4, t4, pct);

            yield return null;
        }

        SetAmbientMix(t1, t2, t3, t4);
    }

    public void StopAllAmbient()
    {
        if (source1) source1.Stop();
        if (source2) source2.Stop();
        if (source3) source3.Stop();
        if (source4) source4.Stop();
    }
}