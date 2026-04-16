using UnityEngine;

public class PurpleWallScript : MonoBehaviour
{
    [SerializeField] private Vector3 ejectionVector;
    [SerializeField] private float ejectionSpeed = 20f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void OnTriggerStay(Collider other)
    {
        Phaser phaser = other.GetComponentInParent<Phaser>();
        if (phaser == null) return;
        if (!phaser.IsPhasing)
        {
            Vector3 worldEjectDir = transform.TransformDirection(ejectionVector);
            phaser.LaunchPlayer(worldEjectDir, ejectionSpeed);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawRay(transform.position, transform.TransformDirection(ejectionVector) * 2f);
    }
}
