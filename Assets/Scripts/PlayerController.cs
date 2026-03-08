using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Collider myCollider;
    private Rigidbody myRigidbody;


    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundDistance = 1.1f; // Size of cylinder is 2 from the center
    [SerializeField] private LayerMask groundMask;      // what to count as a 'floor'

    [SerializeField] private ScriptableRendererFeature phasingFeature;


    void Start()
    {
        myCollider = GetComponent<Collider>();
        myRigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {

        int pLayer = LayerMask.NameToLayer("Player");
        int phLayer = LayerMask.NameToLayer("Phasable");

        if (Input.GetMouseButtonDown(1))
        {
            Physics.IgnoreLayerCollision(pLayer, phLayer, true); //disable collision between player and Phasable walls only.
            phasingFeature.SetActive(true);

        }

        if (Input.GetMouseButtonUp(1))
        {
            Physics.IgnoreLayerCollision(pLayer, phLayer, false);
            phasingFeature.SetActive(false);
        }

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            Jump();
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

    bool IsGrounded()
    {
        //shoot ray down and check if the ground is close enough
        return Physics.Raycast(transform.position, Vector3.down, groundDistance, groundMask);
    }

    void Jump()
    {
        myRigidbody.linearVelocity = new Vector3(myRigidbody.linearVelocity.x, 0, myRigidbody.linearVelocity.z);
        myRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }
}