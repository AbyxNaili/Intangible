using UnityEngine;
using UnityEngine.UI;

public class LaserBeam : MonoBehaviour
{
    [Header("Settings")]
    public Transform beamVisualChild;
    public float beamWidth = 0.2f;
    public float maxRange = 50f;
    private CapsuleCollider beamTrigger;
    
    private void Start()
    {
        beamTrigger = beamVisualChild.GetComponent<CapsuleCollider>();
    }

    void Update()
    {
        //Assumption - local 'y' axis points to the 'walls'
        //cast ray forward and backwards from the parent object.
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

        // shift the child to the center of the walls and scale him to fit the gap
        beamVisualChild.localPosition = new Vector3(0, centerOffset, 0);

        //adjust collider
        beamVisualChild.localScale = new Vector3(beamWidth, totalLength / 2f, beamWidth);
        
        beamTrigger.center = Vector3.zero;
        beamTrigger.height = 2f;
        beamTrigger.radius = 0.5f;
    }
}