using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.EventSystems.StandaloneInputModule;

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

    [Header("Blink Settings")]
    [SerializeField] private float blinkInterval = 0.5f;
    private bool _underscoreIsVisible = true;
    private Coroutine _blinkCoroutine;

    [SerializeField] private Camera playerCamera;
    private bool _isBlinking = false;

    private void Awake()
    {
        originalFaceColor = displayText.color;
        originalGlowColor = displayText.fontMaterial.GetColor(ShaderUtilities.ID_GlowColor);
    }
    private bool isProcessing = false; //for animating purposes

    private void Start()
    {
        if (playerCamera != null)
            StartCoroutine(VisibilityMathCheckLoop());
        else
            Debug.Log("No camera attached to Numpad");

    }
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

        StopBlinking();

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
        string builtString = "";

        for (int i = inputCode.Length; i < lengthOfCorrectCode; i++)
        {
            if (i == inputCode.Length)
            {
                if (_underscoreIsVisible)
                {
                    builtString += "_ "; // Visible underscore character
                }
                else
                {
                    builtString += "<color=#FFFFFF00>_</color> ";
                }
            }
            else
            {
                builtString += "_ ";
            }
        }

        displayText.text = inputCode + builtString.TrimEnd();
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
        StartBlinking();
    }

    private void ResetColors()
    {
        displayText.color = originalFaceColor;
        displayText.fontMaterial.SetColor(ShaderUtilities.ID_GlowColor, originalFaceColor);
    }

    public void StartBlinking()
    {
        _underscoreIsVisible = true;
        UpdateDisplay();
        if (_blinkCoroutine == null)
        {
            _blinkCoroutine = StartCoroutine(BlinkSequence());
        }
    }

    public void StopBlinking()
    {
        if (_blinkCoroutine != null)
        {
            StopCoroutine(_blinkCoroutine);
            _blinkCoroutine = null;
        }
    }

    private IEnumerator BlinkSequence()
    {
        while (true)
        {
            yield return new WaitForSeconds(blinkInterval);
            _underscoreIsVisible = !_underscoreIsVisible;
            UpdateDisplay();
        }
    }

    private IEnumerator VisibilityMathCheckLoop()
    {
        while (true)
        {
            if (playerCamera != null && !isProcessing)
            {
                Vector3 viewportPoint = playerCamera.WorldToViewportPoint(transform.position);

                bool isOnScreen = viewportPoint.x >= 0f && viewportPoint.x <= 1f &&
                                  viewportPoint.y >= 0f && viewportPoint.y <= 1f &&
                                  viewportPoint.z > 0f; // z > 0 ensures it's in front of the camera, not behind it

                if (isOnScreen)
                {
                    if (_isBlinking == false)
                    {
                        _isBlinking = true;
                        StartBlinking();
                    }

                }
                else
                {
                    _isBlinking = false;
                    StopBlinking();
                    _underscoreIsVisible = true;
                    UpdateDisplay();
                }
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

}
