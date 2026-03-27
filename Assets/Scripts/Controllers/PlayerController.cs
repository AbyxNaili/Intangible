using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private LayerMask interactableLayer;

    private Collider myCollider;
    private Rigidbody myRigidbody;


    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float groundDistance = 1.1f; // Size of cylinder is 2 from the center, half a cylinder is 1.
    [SerializeField] private LayerMask groundMask;      // what to count as a 'floor'

    [SerializeField] private ScriptableRendererFeature phasingFeature;

    [SerializeField] private float distanceToTrigger = 3.0f;

    public bool isPhasing = false;


    void Start()
    {
        myCollider = GetComponent<Collider>();
        myRigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {

        int pLayer = LayerMask.NameToLayer("Player");
        int phLayer = LayerMask.NameToLayer("Phasable");

        if (Input.GetMouseButtonDown(1)) //triggger phasing
        {
            Physics.IgnoreLayerCollision(pLayer, phLayer, true); //disable collision between player and Phasable walls only.
            phasingFeature.SetActive(true);
            isPhasing = true;

        }

        if (Input.GetMouseButtonUp(1)) //disable phasing
        {
            Physics.IgnoreLayerCollision(pLayer, phLayer, false);
            phasingFeature.SetActive(false);
            isPhasing = false;
        }

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            //cast a ray and try to collide with a lever in distance
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out RaycastHit hit, distanceToTrigger, interactableLayer)) //look for interactable layer
            {
                //TriggerSwitch lever = hit.collider.GetComponentInChildren<TriggerSwitch>();
                //if (lever != null)
                //{
                //    lever.Toggle();
                //    return;
                //}

                //NumpadButton button = hit.collider.GetComponent<NumpadButton>();
                //if (button != null)
                //{
                //    button.Press(); 
                //}
                //good debugging
                //else
                //{                    
                //    string parentName = hit.collider.transform.parent != null ? hit.collider.transform.parent.name : "No Parent";
                //    Debug.Log($"Hit: {hit.collider.name} | Parent: {parentName}");
                //}
            }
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
        //shoot ray down and check if the ground is close enough to avoid double jump
        return Physics.Raycast(transform.position, Vector3.down, groundDistance, groundMask);
    }

    void Jump()
    {
        myRigidbody.linearVelocity = new Vector3(myRigidbody.linearVelocity.x, 0, myRigidbody.linearVelocity.z);
        myRigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Laser"))
        {
            GetComponent<PlayerRespawn>().Respawn();
        }
    }
}