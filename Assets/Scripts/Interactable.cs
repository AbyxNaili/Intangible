using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    [Header("Events")]
    public UnityEvent onInteract;
    public UnityEvent onFirstInteract;

    [Header("Trigger Switch Behaviour")]
    [SerializeField] private bool useTriggerSwitchBehaviour = false;
    [SerializeField] private string phasableLayerName = "Phasable";
    [SerializeField] private string unphasableLayerName = "Unphasable";
    [SerializeField] private GameObject[] targets;

    private bool hasBeenUsed = false;
    private bool isToggled = false;
    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Interact()
    {
        // original interact event
        onInteract?.Invoke();

        // first interact event
        if (!hasBeenUsed)
        {
            hasBeenUsed = true;
            onFirstInteract?.Invoke();
        }

        // optional trigger-switch behaviour
        if (useTriggerSwitchBehaviour)
        {
            ToggleTargets();
        }
    }

    private void ToggleTargets()
    {
        isToggled = !isToggled;

        if (anim != null)
        {
            anim.SetTrigger("doToggle");
            anim.SetBool("is_closed", !isToggled);
        }

        int phasableLayer = LayerMask.NameToLayer(phasableLayerName);
        int unphasableLayer = LayerMask.NameToLayer(unphasableLayerName);

        foreach (GameObject obj in targets)
        {
            if (obj == null) continue;

            if (obj.CompareTag("Laser"))
            {
                obj.SetActive(!obj.activeSelf);
            }
            else if (obj.CompareTag("Wall"))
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