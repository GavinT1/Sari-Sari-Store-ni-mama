using UnityEngine;
using UnityEngine.EventSystems;

public class PaperZoom : MonoBehaviour
{
    public RectTransform paper;
    public GameObject blurPanel;

    private Vector2 originalSize;
    private Vector3 originalPos;
    private bool isZoomed = false;

    void Start()
    {
        originalSize = paper.sizeDelta;
        originalPos = paper.localPosition;
        blurPanel.SetActive(false);
    }

    void Update()
    {
        if (isZoomed && Input.GetMouseButtonDown(0))
        {
            
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                TogglePaper(); 
            }
        }
    }

    public void TogglePaper()
    {
        isZoomed = !isZoomed;

        if (isZoomed)
        {
            paper.sizeDelta = new Vector2(600, 400); 
            paper.localPosition = Vector3.zero;
            blurPanel.SetActive(true);
        }
        else
        {
            paper.sizeDelta = originalSize;
            paper.localPosition = originalPos;
            blurPanel.SetActive(false);
        }
    }
}
