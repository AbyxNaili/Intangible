using UnityEngine;

public class MapIconModifier : MonoBehaviour
{
    [SerializeField] private GameObject[] posterIcons;

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            MakePostersVisible();
        }
    }

    private void MakePostersVisible()
    {
        foreach (var poster in posterIcons)
        {
            poster.gameObject.SetActive(true);
        }
        this.enabled = false;
    }
}
