using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{    
    public static BackgroundMusicManager Instance { get; private set; }

    private AudioSource _audioSource;

    private void Awake()
    {
        // --- SINGLETON PATTERN ---        
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        //otherwise
        Instance = this;        
        DontDestroyOnLoad(gameObject);
        
        _audioSource = GetComponent<AudioSource>();
        if (_audioSource != null)
        {
            _audioSource.loop = true;
            _audioSource.playOnAwake = true;            
            _audioSource.ignoreListenerPause = true;

            if (!_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }
    }
}