using UnityEngine;
using System.Collections;

public class ToggleObject : Interactable
{
    [Header("References")]
    [SerializeField] private Animator anim;

    [Header("Targets")]
    [SerializeField] private GameObject[] targets;

    [Header("Auto Revert Settings")]
    [SerializeField] private bool autoRevert = false;
    [SerializeField] private float revertDelay = 3.0f;

    private bool isToggled = false;
    private bool[] initialStates;
    private Coroutine revertCoroutine;

    protected void Awake()
    {
        if (targets != null && targets.Length > 0)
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
        PerformToggle();

        if (autoRevert)
        {
            if (revertCoroutine != null)
            {
                StopCoroutine(revertCoroutine);
            }
            revertCoroutine = StartCoroutine(RevertAfterDelay());
        }
    }

    private void PerformToggle()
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

            obj.SetActive(!obj.activeSelf);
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