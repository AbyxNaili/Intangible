using UnityEngine;

public class DirectionalWallScript : MonoBehaviour
{
    enum PhaseDirection { Above, Below, Both }

    [SerializeField] private PhaseDirection allowedSide;
    [SerializeField] private BoxCollider solidMeshCollider;
    [SerializeField] private int wallLayer = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        Phaser phaser = other.GetComponentInParent<Phaser>();
        if (phaser == null) return;

        // MATH: Are we on the correct side?
        Vector3 playerDir = (other.transform.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.up, playerDir);
        bool isAbove = dot > 0;

        bool correctSide = (allowedSide == PhaseDirection.Above && isAbove) ||
                           (allowedSide == PhaseDirection.Below && !isAbove) || allowedSide==PhaseDirection.Both;
        bool shouldGhost = phaser.IsPhasing && correctSide;
        //solidMeshCollider.enabled = !shouldGhost;
        Physics.IgnoreLayerCollision(9, wallLayer, shouldGhost);
    }

    private void OnTriggerExit(Collider other)
    {
        //solidMeshCollider.enabled = true;
        Physics.IgnoreLayerCollision(9, wallLayer, true);
    }
}
