using UnityEngine;
using UnityEngine.Events;

public abstract class Interactable : MonoBehaviour
{
    [Header("Base Events")]
    [SerializeField] protected UnityEvent onInteract;
    [SerializeField] protected UnityEvent onFirstInteract;

    protected bool hasBeenUsed = false;

    public virtual void Interact()
    {
        onInteract?.Invoke();

        if (!hasBeenUsed)
        {
            hasBeenUsed = true;
            onFirstInteract?.Invoke();
        }

        OnInteract();
    }

    protected abstract void OnInteract();
}