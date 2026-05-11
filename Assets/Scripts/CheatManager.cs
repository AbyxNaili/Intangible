using UnityEngine;

namespace StarterAssets
{
    public class CheatManager : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private GameObject[] mapIcons;        
        public void ToggleMapIcons()
        {
            foreach (GameObject icon in mapIcons)
            {
                if (icon != null)
                    icon.SetActive(true);
            }
            this.enabled = false; //or create a boolean to remember this
        }
    }
}