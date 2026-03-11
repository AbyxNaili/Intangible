using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool isActivated = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isActivated && other.CompareTag("Player"))
        {
            
            // Find the respawn script on the player and update the position
            if (other.TryGetComponent(out PlayerRespawn respawnScript))
            {
                respawnScript.SetNewCheckpoint(transform.parent.position); // use parent's transform, not the collider one.
                isActivated = true;
            }
        }
    }
}