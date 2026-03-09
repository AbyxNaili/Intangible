using UnityEngine;

public class TriggerSwitch : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string phasableLayerName = "Phasable";
    [SerializeField] private string unphasableLayerName = "Unphasable";
    [SerializeField] private float distanceToTrigger = 3.0f;
    [Header("Targets")]
    [SerializeField] private GameObject[] targets;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        // Shoot ray from the center of the screen
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distanceToTrigger))
        {
            // Check if the object we hit has the TriggerSwitch script
            if (hit.collider.TryGetComponent(out TriggerSwitch lever))
            {
                lever.Toggle();
                // Trigger animation of level/button here
            }
        }
    }
    private void Toggle()
    {
        int phasableLayer = LayerMask.NameToLayer(phasableLayerName);
        int unphasableLayer = LayerMask.NameToLayer(unphasableLayerName);

        foreach (GameObject obj in targets)
        {
            if (obj == null) continue;

            if (obj.CompareTag("Laser")) // switch lasers on and off
            {
                if (obj.activeSelf)
                    obj.SetActive(false);
                else
                    obj.SetActive(true);
            }
            else if (obj.CompareTag("Wall")) // switch phasable to unphasable or vice verca.
            {
                if (obj.layer == phasableLayer)
                {
                    obj.layer = unphasableLayer;
                }
                else if (obj.layer == unphasableLayer)
                {
                    obj.layer = phasableLayer;
                }
            }
        }
    }
}
