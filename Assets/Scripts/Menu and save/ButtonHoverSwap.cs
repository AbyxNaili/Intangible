using UnityEngine;
using UnityEngine.EventSystems; // Required for hover detection

public class ButtonHoverSwap : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Visual Frames")]
    public GameObject defaultFrame;
    public GameObject hoverFrame;
    void Start()
    {
        ResetVisuals();
    }

    // Called automatically when mouse enters the button area
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (defaultFrame != null) defaultFrame.SetActive(false);
        if (hoverFrame != null) hoverFrame.SetActive(true);

        //play sound
    }

    // Called automatically when mouse leaves the button area
    public void OnPointerExit(PointerEventData eventData)
    {
        ResetVisuals();
    }

    private void ResetVisuals()
    {
        if (defaultFrame != null) defaultFrame.SetActive(true);
        if (hoverFrame != null) hoverFrame.SetActive(false);
    }

    // if the button is disabled it should reset visuals too
    void OnDisable()
    {
        ResetVisuals();
    }
}