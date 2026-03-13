using UnityEngine;

public class LaserBeam : MonoBehaviour
{
    [Header("Settings")]
    public float beamWidth = 0.2f;
    public float maxRange = 50f;
    private CapsuleCollider beamTrigger;

        private void Start()
    {
        beamTrigger = GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        //Assumption - local 'y' axis points to the 'walls'
        //cast ray forward and backwards and shift the object to be exactly in between
        RaycastHit hitForward;
        float distForward = maxRange;
        if (Physics.Raycast(transform.position, transform.up, out hitForward, maxRange))
            distForward = hitForward.distance;

        RaycastHit hitBackward;
        float distBackward = maxRange;
        if (Physics.Raycast(transform.position, -transform.up, out hitBackward, maxRange))
            distBackward = hitBackward.distance;

        float totalLength = distForward + distBackward;

        float centerOffset = (distForward - distBackward) / 2f;
        transform.position += transform.up * centerOffset;
        
        // scale transform to fit the wall
        transform.localScale = new Vector3(beamWidth, totalLength / 2f, beamWidth);

        //reset collider to base values 
        beamTrigger.center = Vector3.zero;
        beamTrigger.height = 2f;
        beamTrigger.radius = 0.5f;
    }
}