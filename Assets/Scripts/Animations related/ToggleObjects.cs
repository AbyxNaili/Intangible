using UnityEngine;
using System.Collections;

public class ToggleObjects : Interactable
{
    [Header("References")]
    [SerializeField] private Animator anim;

    [Header("Targets")]
    [SerializeField] private GameObject[] targets;

    [Header("Auto Revert Settings")]
    [SerializeField] private bool autoRevert = false;
    [SerializeField] private float revertDelay = 3.0f;

    private bool isToggled = false;
    private bool[] initialStates; // Ovdje pamtimo kako je bilo na samom
    private Coroutine revertCoroutine;

    private void Awake()
    {
        if (targets != null)
        {
            initialStates = new bool[targets.Length];
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                {
                    initialStates[i] = targets[i].activeSelf;
                }
            }
        }
    }

    protected override void OnInteract()
    {
        ToggleLogic();

        if (autoRevert)
        {
            if (revertCoroutine != null)
            {
                StopCoroutine(revertCoroutine);
            }

            revertCoroutine = StartCoroutine(RevertAfterDelay());
        }
    }

    private void ToggleLogic()
    {
        isToggled = !isToggled;

        if (anim != null)
        {
            anim.SetTrigger("doToggle");
            anim.SetBool("is_closed", !isToggled);
        }

        foreach (GameObject obj in targets)
        {
            if (obj != null)
            {
                obj.SetActive(!obj.activeSelf);
            }
        }
    }

    private IEnumerator RevertAfterDelay()
    {
        yield return new WaitForSeconds(revertDelay);

        isToggled = false;

        if (anim != null)
        {
            anim.SetTrigger("doToggle");
            anim.SetBool("is_closed", true); 
        }

        for (int i = 0; i < targets.Length; i++)
        {
            if (targets[i] != null)
            {
                targets[i].SetActive(initialStates[i]);
            }
        }

        revertCoroutine = null;
    }
}