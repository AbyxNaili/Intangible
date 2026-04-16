using System.Collections;
using TMPro;
using UnityEngine;

public class KeypadManager : MonoBehaviour
{

    [SerializeField] private int lengthOfCorrectCode;
    [SerializeField] private string correctCode = "729";
    private string inputCode = "";
    [SerializeField] private TextMeshPro displayText;
    [SerializeField] private DoorController escapeDoor;

    [Header("Default Colors")]
    private Color originalFaceColor;
    private Color originalGlowColor;

    private void Awake()
    {
        originalFaceColor = displayText.color;
        originalGlowColor = displayText.fontMaterial.GetColor(ShaderUtilities.ID_GlowColor);
    }

    private bool isProcessing = false; //for animating purposes
    public void AddNumber(string number)
    {
        if (isProcessing) return;

        if (inputCode.Length < lengthOfCorrectCode) // limit size of input
        {
            inputCode += number; //concatenate
            UpdateDisplay();
        }
    }

    public void Enter()
    {
        if (isProcessing) return;

        if (inputCode == correctCode)
        {
            escapeDoor.UnlockDoor();
            StartCoroutine(SuccessAnimation());
        }
        else
        {
            StartCoroutine(FailureAnimation());
        }
    }

    public void Clear()
    {
        inputCode = "";
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        displayText.text = inputCode;
    }

    private IEnumerator SuccessAnimation()
    {
        isProcessing = true;

        string target = "CORRECT";
        displayText.text = "";
        foreach (char c in target)
        {
            displayText.text += c;
            yield return new WaitForSeconds(0.1f);
        }

        // 2. Blink
        for (int i = 0; i < 3; i++)
        {
            displayText.color = Color.green;
            displayText.fontMaterial.SetColor(ShaderUtilities.ID_GlowColor, Color.green);
            yield return new WaitForSeconds(0.2f);
            displayText.color = Color.clear;
            displayText.fontMaterial.SetColor(ShaderUtilities.ID_GlowColor, Color.clear);
            yield return new WaitForSeconds(0.2f);
        }

        displayText.color = Color.green;
        displayText.fontMaterial.SetColor(ShaderUtilities.ID_GlowColor, Color.green);
        
        this.enabled = false; // disable script since we no longer have use of it        
    }

    private IEnumerator FailureAnimation()
    {
        isProcessing = true;
        displayText.text = "WRONG";
        displayText.color = Color.red;


        displayText.fontMaterial.SetColor(ShaderUtilities.ID_GlowColor, Color.red);

        // Blink Red
        for (int i = 0; i < 4; i++)
        {
            displayText.enabled = false;
            yield return new WaitForSeconds(0.15f);
            displayText.enabled = true;
            yield return new WaitForSeconds(0.15f);
        }

        // Reset
        ResetColors();
        inputCode = "";
        UpdateDisplay();
        isProcessing = false; // Unlock input
    }

    private void ResetColors()
    {
        displayText.color = originalFaceColor;
        displayText.fontMaterial.SetColor(ShaderUtilities.ID_GlowColor, originalFaceColor);
    }
}
