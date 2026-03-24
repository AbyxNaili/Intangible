using UnityEngine;

public class NumpadButton : MonoBehaviour
{
    [SerializeField] private string value;
    private KeypadManager manager;

    private void Start()
    {
        manager = GetComponentInParent<KeypadManager>();
    }

    public void Press()
    {
        if (value == "Enter") manager.Enter();
        else if (value == "Clear") manager.Clear();
        else manager.AddNumber(value);
    }
}
