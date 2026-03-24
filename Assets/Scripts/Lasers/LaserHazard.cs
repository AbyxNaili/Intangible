using UnityEngine;

public class LaserHazard : MonoBehaviour
{
    private void Awake()
    {
        CapsuleCollider col = GetComponent<CapsuleCollider>();

        if (col == null)
        {
            Debug.LogError("LaserHazard requires a CapsuleCollider!", this);
            return;
        }

        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Laser touched: " + other.name);

        PlayerRespawn player = other.GetComponentInParent<PlayerRespawn>();

        if (player != null)
        {
            Debug.Log("Player hit by laser!");
            player.Respawn();
        }
    }
}