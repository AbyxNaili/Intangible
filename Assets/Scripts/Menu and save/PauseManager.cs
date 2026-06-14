using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    public static bool isPaused = false;
    public GameObject pauseMenuUI;
    public Vector3 StoredPosition;

    [SerializeField] private PlayerRespawn playerRespawnScript;
    [SerializeField] private PlayerInput playerInput;

    private void Start()
    {
        pauseMenuUI.SetActive(false);
        isPaused = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;

        if (playerInput != null)
        {
            playerInput.actions.Enable();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        if (playerInput != null)
        {
            playerInput.actions.Disable();
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SaveAndExit()
    {
        SaveCurrentState();
        Time.timeScale = 1f;
        BackgroundMusicManager.Instance.FadeToMix(0.5f, 0f, 0f, 0f, 1.5f);
        SceneManager.LoadScene("Main Menu");
    }

    void SaveCurrentState()
    {
        if (playerRespawnScript != null)
        {
            Vector3 storedPos = playerRespawnScript.GetCurrentCheckpoint();
            PlayerPrefs.SetString("SavedScene", SceneManager.GetActiveScene().name);
            PlayerPrefs.SetFloat("PlayerX", storedPos.x);
            PlayerPrefs.SetFloat("PlayerY", storedPos.y);
            PlayerPrefs.SetFloat("PlayerZ", storedPos.z);
            PlayerPrefs.SetInt("HasSaveData", 1);
            PlayerPrefs.Save();
            Debug.Log("Game Saved via Pause Menu");
        }
        else
        {
            Debug.LogError("Save Failed: Player Respawn Script reference is missing in this scene!");
        }
    }
}