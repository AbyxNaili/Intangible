using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Collider myCollider;
    private Rigidbody myRigidbody;

    void Start()
    {
        myCollider = GetComponent<Collider>();
        myRigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            myCollider.isTrigger = true;
        }
        if (Input.GetMouseButtonUp(1))
        {
            myCollider.isTrigger = false;
        }
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        Vector3 moveDirection = (transform.forward * moveZ + transform.right * moveX).normalized;


        myRigidbody.linearVelocity = new Vector3(
            moveDirection.x * moveSpeed,
            myRigidbody.linearVelocity.y,
            moveDirection.z * moveSpeed
        );
    }
}