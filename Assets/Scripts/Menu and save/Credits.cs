using UnityEngine;

public class Credits : MonoBehaviour
{
    private float scroll_speed = 40f;
    private RectTransform rectTransform;
    private Vector2 start_pos;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        start_pos = rectTransform.anchoredPosition; // store start position here
    }

    private void OnEnable()
    {
        rectTransform.anchoredPosition = start_pos;
    }
    void Update()
    {        
        rectTransform.anchoredPosition += new Vector2(0, scroll_speed * Time.deltaTime);
    }

    
}
