using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using System.Collections;

public class TriggerSwitch : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string phasableLayerName = "Phasable";
    [SerializeField] private string unphasableLayerName = "Unphasable";
    [Header("Targets")]
    [SerializeField] private GameObject[] targets;

    private Animator anim;
    private bool isToggled = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    public void Toggle()
    {
        isToggled = !isToggled;
        anim.SetTrigger("doToggle");
        anim.SetBool("is_closed", !isToggled);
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
