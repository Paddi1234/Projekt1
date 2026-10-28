using UnityEngine;
using UnityEngine.EventSystems;

public class ClockDialInput : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    [Header("Clock")]
    public ClockPuzzleController clockPuzzle;
    public RectTransform clockFace;

    [Range(0.1f, 0.9f)]
    public float hourHandSelectionRadius = 0.55f;

    private bool isDragging;
    private bool selectedHourHand;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (clockPuzzle == null || clockFace == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            clockFace,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint))
        {
            return;
        }

        float dialRadius =
            Mathf.Min(clockFace.rect.width, clockFace.rect.height) * 0.5f;

        if (dialRadius <= 0f)
            return;

        float normalizedRadius = localPoint.magnitude / dialRadius;

        // Innen: Stundenzeiger. Außen: Minutenzeiger.
        selectedHourHand =
            normalizedRadius <= hourHandSelectionRadius;

        isDragging = true;
        UpdateSelectedHand(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        UpdateSelectedHand(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
    }

    private void UpdateSelectedHand(PointerEventData eventData)
    {
        clockPuzzle.SetHandFromPointer(
            selectedHourHand,
            eventData.position,
            eventData.pressEventCamera
        );
    }
}
