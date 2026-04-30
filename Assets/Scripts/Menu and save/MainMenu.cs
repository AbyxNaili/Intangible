using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MainMenu : MonoBehaviour
{
    public Button continueButton;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private string startSceneName = "";
    [SerializeField] private GameObject precautionScreen;
    void Start()
    {
        if (PlayerPrefs.GetInt("HasSaveData", 0) == 0)
        {
            continueButton.gameObject.SetActive(false);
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
        PlayerPrefs.DeleteKey("HasSaveData");        
        PlayerPrefs.DeleteKey("PlayerX");
        PlayerPrefs.DeleteKey("PlayerY");
        PlayerPrefs.DeleteKey("PlayerZ");
        LockMouse();
        SceneManager.LoadScene(startSceneName);
    }
    public void ContinueGame()
    {
        string sceneToLoad = PlayerPrefs.GetString("SavedScene");
        LockMouse();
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
