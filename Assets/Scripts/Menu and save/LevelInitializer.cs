using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    public GameObject player;

    void Start()
    {
        if (PlayerPrefs.GetInt("HasSaveData", 0) == 1)
        {
            float x = PlayerPrefs.GetFloat("PlayerX");
            float y = PlayerPrefs.GetFloat("PlayerY");
            float z = PlayerPrefs.GetFloat("PlayerZ");

            player.transform.position = new Vector3(x, y, z);
        }
    }
}