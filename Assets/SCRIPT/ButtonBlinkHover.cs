using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;

public class ButtonBlinkHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI targetText;
    public Color blinkColor = Color.yellow;
    public float blinkSpeed = 0.5f;

    private Color originalColor;
    private Coroutine blinkCoroutine;

    void Start()
    {
        if (targetText == null)
            targetText = GetComponentInChildren<TextMeshProUGUI>();

        originalColor = targetText.color;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        blinkCoroutine = StartCoroutine(Blink());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        targetText.color = originalColor;
    }

    IEnumerator Blink()
    {
        while (true)
        {
            targetText.color = blinkColor;
            yield return new WaitForSeconds(blinkSpeed);
            targetText.color = originalColor;
            yield return new WaitForSeconds(blinkSpeed);
        }
    }
}
