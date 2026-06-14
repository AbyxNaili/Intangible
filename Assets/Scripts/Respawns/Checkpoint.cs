using UnityEngine;
using UnityEngine.SceneManagement;

public class Checkpoint : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            // Find the respawn script on the player and update the position
            if (other.TryGetComponent(out PlayerRespawn respawnScript))
            {
                respawnScript.SetNewCheckpoint(transform.parent.position); // use parent's transform, not the collider one.
                if (TryGetComponent(out Collider myCollider))
                {
                    myCollider.enabled = false;
                }
            }
        }
    }
}