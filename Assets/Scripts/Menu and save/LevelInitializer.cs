using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelInitializer : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private string thisSceneName;
    void Start()
    {
        // if there is a saved data and its in this scene -> load it
        // otherwise, load the default position
        if (PlayerPrefs.GetInt("HasSaveData", 0) == 1 && thisSceneName == PlayerPrefs.GetString("SavedScene")) 
        {
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            float z = PlayerPrefs.GetFloat("PlayerZ");

            player.transform.position = new Vector3(x, y, z);
        }
    }
}