using UnityEngine;
using UnityEngine.EventSystems;

public class SundialShadowDrag :
    MonoBehaviour,
    IPointerDownHandler,
    IDragHandler
{
    [Header("Sundial")]
    public SundialPuzzleController sundialPuzzle;

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateShadow(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateShadow(eventData);
    }

    private void UpdateShadow(PointerEventData eventData)
    {
        if (sundialPuzzle == null)
            return;

        sundialPuzzle.SetShadowFromPointer(
            eventData.position,
            eventData.pressEventCamera
        );
    }
}

