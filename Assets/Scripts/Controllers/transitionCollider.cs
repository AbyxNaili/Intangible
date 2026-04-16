using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class transitionCollider : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private string TransitionToScene;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(TransitionToScene);
        }
    }
}
