using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    public EndManager endManager;
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            endManager.StartEndSequence();
        }
    }
}