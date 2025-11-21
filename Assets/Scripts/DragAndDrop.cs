using UnityEngine;
using UnityEngine.EventSystems;

public class DragAndDrop : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    // private Canvas canvas;
    private Canvas parentCanvas;
    private CanvasGroup canvasGroup;
    // private Vector2 startPosition;
    private Vector2 initialAnchoredPosition;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        // canvas = GetComponentInParent<Canvas>();
        parentCanvas = GetComponentInParent<Canvas>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // startPosition = rectTransform.anchoredPosition;
        initialAnchoredPosition = rectTransform.anchoredPosition;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
        rectTransform.anchoredPosition += eventData.delta / parentCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
    }
}
