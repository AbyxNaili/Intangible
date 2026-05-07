using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class transitionCollider : MonoBehaviour
{
    [SerializeField] private string TransitionToScene;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(TransitionAndLoad());
        }
    }

    IEnumerator TransitionAndLoad()
    {        
        yield return GetComponent<SimpleFader>().FadeToBlackRoutine();     
        SceneManager.LoadScene(TransitionToScene);
    }

}
