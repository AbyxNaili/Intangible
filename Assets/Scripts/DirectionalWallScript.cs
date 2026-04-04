using UnityEngine;

public class DirectionalWallScript : MonoBehaviour
{
    public enum PhaseDirection { Above, Below, Both }

    [SerializeField] public PhaseDirection allowedSide;
    [SerializeField] private BoxCollider solidMeshCollider;
    public int wallLayer = 10;  

    private void OnTriggerStay(Collider other)
    {
        Phaser phaser = other.GetComponentInParent<Phaser>();
        if (phaser == null) return;

        
        Vector3 playerDir = (other.transform.position - transform.position).normalized;
        float dot = Vector3.Dot(transform.up, playerDir);
        bool isAbove = dot > 0;

        bool correctSide = (allowedSide == PhaseDirection.Above && isAbove) ||
                           (allowedSide == PhaseDirection.Below && !isAbove) || allowedSide==PhaseDirection.Both;
        bool shouldGhost = phaser.IsPhasing && correctSide;
        solidMeshCollider.enabled = !shouldGhost;
        Physics.IgnoreLayerCollision(9, wallLayer, shouldGhost);
    }

    private void OnTriggerExit(Collider other)
    {
        solidMeshCollider.enabled = true;
        Physics.IgnoreLayerCollision(9, wallLayer, true);
    }
}
