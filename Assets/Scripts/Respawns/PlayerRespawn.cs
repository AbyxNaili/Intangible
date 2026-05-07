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
        if (currentCheckpoint == Vector3.zero)
        {
            currentCheckpoint = transform.position;
        }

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

    public void Respawn()
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        transform.position = currentCheckpoint;

        if (cc != null) cc.enabled = true;
        Debug.Log("Player Respawned.");
    }

    public Vector3 GetCurrentCheckpoint()
    {
        return currentCheckpoint;
    }
}