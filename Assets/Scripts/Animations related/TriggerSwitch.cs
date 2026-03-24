using UnityEngine;

public class TriggerSwitchInteractable : Interactable
{
    [Header("Switch Settings")]
    [SerializeField] private string phasableLayerName = "Phasable";
    [SerializeField] private string unphasableLayerName = "Unphasable";

    [Header("References")]
    [SerializeField] private Animator anim;

    [Header("Targets")]
    [SerializeField] private GameObject[] targets;

    private bool isToggled = false;
    private int phasableLayer;
    private int unphasableLayer;

    protected void Awake()
    {

        phasableLayer = LayerMask.NameToLayer(phasableLayerName);
        unphasableLayer = LayerMask.NameToLayer(unphasableLayerName);

        if (phasableLayer == -1)
            Debug.LogError($"Layer '{phasableLayerName}' does not exist!", this);

        if (unphasableLayer == -1)
            Debug.LogError($"Layer '{unphasableLayerName}' does not exist!", this);
    }

    protected override void OnInteract()
    {
        isToggled = !isToggled;

        if (anim != null)
        {
            anim.SetTrigger("doToggle");
            anim.SetBool("is_closed", !isToggled);
        }

        foreach (GameObject obj in targets)
        {
            if (obj == null) continue;

            if (obj.CompareTag("Laser"))
            {
                obj.SetActive(!obj.activeSelf);
            }
            else
            {
                ToggleLayerRecursive(obj);
            }
        }
    }

    private void ToggleLayerRecursive(GameObject obj)
    {
        if (obj.layer == phasableLayer)
        {
            SetLayerRecursively(obj, unphasableLayer);
        }
        else if (obj.layer == unphasableLayer)
        {
            SetLayerRecursively(obj, phasableLayer);
        }
    }

    private void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;

        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }
}