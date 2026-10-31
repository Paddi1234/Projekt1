
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class ManuscriptPageDrag : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("Page")]
    public int pageID;

    [HideInInspector]
    public ManuscriptPuzzleController controller;

    private RectTransform rectTransform;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Transform trayParent;
    private Vector2 trayPosition;
    private Vector3 trayScale;
    private Quaternion trayRotation;
    private Vector2 trayAnchorMin;
    private Vector2 trayAnchorMax;
    private Vector2 trayPivot;

    private ManuscriptPageSlot currentSlot;

    private Transform dragStartParent;
    private Vector2 dragStartPosition;
    private Vector3 dragStartScale;
    private Quaternion dragStartRotation;
    private Vector2 dragStartAnchorMin;
    private Vector2 dragStartAnchorMax;
    private Vector2 dragStartPivot;
    private ManuscriptPageSlot dragStartSlot;

    private bool isDragging;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();

        SaveTrayPosition();
    }

    private void Start()
    {
        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();
    }

    private void SaveTrayPosition()
    {
        trayParent = transform.parent;
        trayPosition = rectTransform.anchoredPosition;
        trayScale = rectTransform.localScale;
        trayRotation = rectTransform.localRotation;

        trayAnchorMin = rectTransform.anchorMin;
        trayAnchorMax = rectTransform.anchorMax;
        trayPivot = rectTransform.pivot;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (controller != null && controller.puzzleSolved)
            return;

        if (canvas == null)
        {
            Debug.LogError(
                "ManuscriptPageDrag: Kein Canvas gefunden!", this);
            return;
        }

        isDragging = true;

        // Zustand vor dem Ziehen merken.
        dragStartParent = transform.parent;
        dragStartPosition = rectTransform.anchoredPosition;
        dragStartScale = rectTransform.localScale;
        dragStartRotation = rectTransform.localRotation;

        dragStartAnchorMin = rectTransform.anchorMin;
        dragStartAnchorMax = rectTransform.anchorMax;
        dragStartPivot = rectTransform.pivot;

        dragStartSlot = currentSlot;

        // Alten Slot freigeben, während die Seite gezogen wird.
        if (currentSlot != null)
        {
            currentSlot.currentPage = null;
            currentSlot = null;
        }

        canvasGroup.blocksRaycasts = false;

        transform.SetParent(canvas.transform, true);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || canvas == null)
            return;

        if (controller != null && controller.puzzleSolved)
            return;

        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        isDragging = false;
        canvasGroup.blocksRaycasts = true;

        if (controller != null &&
            controller.TryPlacePage(this, eventData))
        {
            return;
        }

        // Ungültiger Drop: zum vorherigen Ort zurück.
        RestoreDragStartPosition();
    }

    private void RestoreDragStartPosition()
    {
        transform.SetParent(dragStartParent, false);

        rectTransform.anchorMin = dragStartAnchorMin;
        rectTransform.anchorMax = dragStartAnchorMax;
        rectTransform.pivot = dragStartPivot;

        rectTransform.anchoredPosition = dragStartPosition;
        rectTransform.localScale = dragStartScale;
        rectTransform.localRotation = dragStartRotation;

        currentSlot = dragStartSlot;

        if (currentSlot != null)
            currentSlot.currentPage = this;

        canvasGroup.blocksRaycasts = true;
    }

    public void ReturnToTrayPosition()
    {
        currentSlot = null;

        transform.SetParent(trayParent, false);

        rectTransform.anchorMin = trayAnchorMin;
        rectTransform.anchorMax = trayAnchorMax;
        rectTransform.pivot = trayPivot;

        rectTransform.anchoredPosition = trayPosition;
        rectTransform.localScale = trayScale;
        rectTransform.localRotation = trayRotation;

        canvasGroup.blocksRaycasts = true;
    }

    public void MoveToSlot(ManuscriptPageSlot slot)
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

        slot.currentPage = this;

        canvasGroup.blocksRaycasts = true;
    }

    public ManuscriptPageSlot CurrentSlot
    {
        get { return currentSlot; }
        set { currentSlot = value; }
    }
}
