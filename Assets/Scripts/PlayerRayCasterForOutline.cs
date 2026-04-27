using UnityEngine;

public class PlayerRayCasterForOutline : MonoBehaviour
{
    public float interactDistance = 3f;
    
    private string triggerLayerName = "Trigger Outline";
    private string outlineLayerName = "Outline interactable";
    private string interactableLayerName = "Interactable";
    private int outlineLayer;
    private int triggerLayer;
    private int interactableLayer;

    private GameObject lastHoveredObject;

    private void Start()
    {
        outlineLayer = LayerMask.NameToLayer(outlineLayerName);
        triggerLayer = LayerMask.NameToLayer(triggerLayerName);
        interactableLayer = LayerMask.NameToLayer(interactableLayerName);
}
    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            GameObject currentHit = hit.collider.gameObject;
    
            if (currentHit.layer == outlineLayer || currentHit.layer == triggerLayer || currentHit.layer == interactableLayer)
            {
                if (currentHit != lastHoveredObject)
                {
                    ClearOutline();
                    ApplyOutline(currentHit);
                    lastHoveredObject = currentHit;
                }
            }
            else
            {
                ClearOutline();
            }
        }
        else
        {
            ClearOutline();
        }
    }

    void ApplyOutline(GameObject obj)
    {
        if(checkForNumpad(obj))
        {
            obj.GetComponent<NumpadButton>().EnableOutline();
            return;
        }
        obj.layer = triggerLayer;
        obj.transform.GetChild(0).gameObject.layer = triggerLayer;
    }

    void ClearOutline()
    {
        if (lastHoveredObject == null) return;
        if (lastHoveredObject.layer == interactableLayer) //if numpad, disable outline
        {
            if(checkForNumpad(lastHoveredObject))
            {
                lastHoveredObject.GetComponent<NumpadButton>().DisableOutline();                   
            }
        }
        else //lever, reset to 'outline' layer
        {
            lastHoveredObject.layer = outlineLayer;
            if (transform.childCount > 0)
                lastHoveredObject.transform.GetChild(0).gameObject.layer = outlineLayer;            
        }
        lastHoveredObject = null;
    }
    bool checkForNumpad(GameObject obj)
    {        
        if (obj != null && obj.GetComponent<NumpadButton>() != null)
        {
            return true;
        }
        return false;
    }
}