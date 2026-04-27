using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static bool isPaused = false;
    public GameObject pauseMenuUI;
    public Vector3 StoredPosition;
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
        Time.timeScale = 1f; // Resumes game time
        isPaused = false;

        // Re-lock the cursor for gameplay
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Freezes game time
        isPaused = true;

        // Unlock the cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SaveAndExit()
    {   
        SaveCurrentState();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }

    void SaveCurrentState()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            if(player.TryGetComponent(out PlayerRespawn respawnScript))
            {
                Vector3 storedPos = respawnScript.GetCurrentCheckpoint();
                PlayerPrefs.SetString("SavedScene", SceneManager.GetActiveScene().name);
                PlayerPrefs.SetFloat("PlayerX", storedPos.x);
                PlayerPrefs.SetFloat("PlayerY", storedPos.y);
                PlayerPrefs.SetFloat("PlayerZ", storedPos.z);
                PlayerPrefs.SetInt("HasSaveData", 1);
                PlayerPrefs.Save();
                Debug.Log("Game Saved via Pause Menu");
            }
        }
    }
}