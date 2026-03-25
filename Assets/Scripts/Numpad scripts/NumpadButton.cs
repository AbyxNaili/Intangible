using UnityEngine;

public class NumpadButton : Interactable
{
    [SerializeField] private string value;
    private KeypadManager manager;

    private void Start()
    {
        manager = GetComponentInParent<KeypadManager>();

        if (manager == null)
        {
            Debug.LogError("NumpadButton could not find KeypadManager!", this);
        }
    }

    protected override void OnInteract()
    {
        if (manager == null) return;

        if (value == "Enter")
            manager.Enter();
        else if (value == "Clear")
            manager.Clear();
        else
        {
            manager.AddNumber(value);
        }
    }
}