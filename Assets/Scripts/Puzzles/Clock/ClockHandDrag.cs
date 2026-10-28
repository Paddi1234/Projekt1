using UnityEngine;
using UnityEngine.EventSystems;

public class ClockHandDrag :
    MonoBehaviour,
    IPointerDownHandler,
    IDragHandler
{
    [Header("Clock")]
    public ClockPuzzleController clockPuzzle;

    [Tooltip("Aktivieren, wenn dies der Stundenzeiger ist.")]
    public bool isHourHand;

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateHand(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateHand(eventData);
    }

    private void UpdateHand(PointerEventData eventData)
    {
        if (clockPuzzle == null)
            return;

        clockPuzzle.SetHandFromPointer(
            isHourHand,
            eventData.position,
            eventData.pressEventCamera
        );
    }
}