using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class AlchemistBottleDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    public enum BottleColor
    {
        Red,
        Blue,
        Green,
        Yellow
    }

    [Header("Bottle")]
    public BottleColor bottleColor;

    [HideInInspector]
    public AlchemistPuzzleController controller;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Transform originalParent;
    private Vector2 originalPosition;
    private Vector3 originalScale;
    private Quaternion originalRotation;

    private AlchemistBottleSlot currentSlot;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

        originalParent = transform.parent;
        originalPosition = rectTransform.anchoredPosition;
        originalScale = rectTransform.localScale;
        originalRotation = rectTransform.localRotation;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (canvas == null)
            return;

        // Ursprüngliche Position nur aktualisieren,
        // wenn die Flasche nicht in einem Slot liegt.
        if (currentSlot == null)
        {
            originalParent = transform.parent;
            originalPosition = rectTransform.anchoredPosition;
            originalScale = rectTransform.localScale;
            originalRotation = rectTransform.localRotation;
        }

        canvasGroup.blocksRaycasts = false;

        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (canvas == null)
            return;

        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (controller != null &&
            controller.TryPlaceBottle(this, eventData))
        {
            return;
        }

        ReturnToOriginalPosition();
    }

    public void ReturnToOriginalPosition()
    {
        transform.SetParent(originalParent, false);
        rectTransform.anchoredPosition = originalPosition;
        rectTransform.localScale = originalScale;
        rectTransform.localRotation = originalRotation;
    }

    public void ReturnToTrayPosition()
    {
        currentSlot = null;

        if (originalParent != null)
            transform.SetParent(originalParent, false);

        rectTransform.anchoredPosition = originalPosition;
        rectTransform.localScale = originalScale;
        rectTransform.localRotation = originalRotation;

        canvasGroup.blocksRaycasts = true;
    }

    public void MoveToSlot(AlchemistBottleSlot slot)
    {
        if (slot == null)
            return;

        currentSlot = slot;

        transform.SetParent(slot.transform, false);

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.localScale = Vector3.one;
        rectTransform.localRotation = Quaternion.identity;

        slot.currentBottle = this;
    }
}

