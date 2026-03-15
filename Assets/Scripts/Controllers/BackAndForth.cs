using UnityEngine;

public class BackAndForth : MonoBehaviour
{
    [Header("Distance Settings")]
    [Tooltip("How far to move in the Forward (Local Z) direction")]
    public float distanceForward = 5f;
    [Tooltip("How far to move in the Backward direction")]
    public float distanceBackwards = 3f;

    public float speed = 1f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float wave = Mathf.Sin(Time.time * speed);
        float currentOffset;
        if (wave >= 0)
        {            
            currentOffset = wave * distanceForward;
        }
        else
        {
            currentOffset = wave * distanceBackwards;
        }
        transform.position = startPosition + (transform.forward * currentOffset);
    }
}
