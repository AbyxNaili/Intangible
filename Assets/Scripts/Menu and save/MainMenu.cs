using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    public static bool isNewGame = false;

    public Button continueButton;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private string startSceneName = "";
    [SerializeField] private GameObject precautionScreen;

    private void Awake()
    {
        RefreshContinueButton();
    }
    private void OnEnable()
    {
        RefreshContinueButton();
    }

    public void RefreshContinueButton()
    {
        if (continueButton != null)
        {
            bool hasSave = PlayerPrefs.GetInt("HasSaveData", 0) == 1;
            string savedScene = PlayerPrefs.GetString("SavedScene", "NONE");

            // This will tell us EXACTLY what the build read from your computer's registry
            Debug.Log($"[Save Check] HasSave: {hasSave} | SavedScene String: '{savedScene}'");

            continueButton.gameObject.SetActive(hasSave);
        }
    }

    public void PrecautionNewGame() //checks if a 'continue' button is active
    {
        if (continueButton.gameObject.activeSelf)
        {
            ShowMakeSureScreen();
        }
        else
            NewGame();
    }
    public void NewGame()
    {
        isNewGame = true;
        PlayerPrefs.DeleteKey("HasSaveData");        
        PlayerPrefs.DeleteKey("PlayerX");
        PlayerPrefs.DeleteKey("PlayerY");
        PlayerPrefs.DeleteKey("PlayerZ");
        LockMouse();
        SceneManager.LoadScene(startSceneName);
    }
    public void ContinueGame()
    {
        isNewGame = false;
        string sceneToLoad = PlayerPrefs.GetString("SavedScene");
        LockMouse();
        BackgroundMusicManager.Instance.FadeToMix(0.15f, 0.02f, 0.08f, 0.1f, 4f);
        SceneManager.LoadScene(sceneToLoad);        
    }
    private void LockMouse()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    
    public void ShowMakeSureScreen()
    {
        precautionScreen.SetActive(true);
        mainMenu.SetActive(false);
        
    }

    public void ShowMainMenu()
    {
        precautionScreen.SetActive(false);
        mainMenu.SetActive(true);
    }
}
