using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float fallThreshold = -10f; // Y-level where player "dies" ane needs to respawn

    [Header("Current Status")]
    [SerializeField] private Vector3 currentCheckpoint;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentCheckpoint = transform.position;
    }

    void Update()
    {
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    public void SetNewCheckpoint(Vector3 newPos)
    {
        currentCheckpoint = newPos;
        Debug.Log("Checkpoint Updated!");
    }

    private void Respawn()
    {
        transform.position = currentCheckpoint;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Player Respawned.");
    }
}