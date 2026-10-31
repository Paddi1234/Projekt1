using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.Events;

public class AlchemistPuzzleController : MonoBehaviour
{
    [Header("Bottle Slots")]
    public AlchemistBottleSlot[] slots;

    [Header("Bottle Tray")]
    public Transform bottleTray;

    [Header("Feedback")]
    public TMP_Text feedbackText;

    [Header("Puzzle Result")]
    public Inspectable alchemistInspectable;
    public GameObject secretCompartment;
    public GameObject gearItem;

    [Header("Events")]
    public UnityEvent onPuzzleSolved;

    private bool isSolved;

    private void Start()
    {
        if (secretCompartment != null)
            secretCompartment.SetActive(false);

        if (gearItem != null)
            gearItem.SetActive(false);

        if (feedbackText != null)
            feedbackText.text = "";

        AlchemistBottleDrag[] bottles =
            GetComponentsInChildren<AlchemistBottleDrag>(true);

        foreach (AlchemistBottleDrag bottle in bottles)
        {
            bottle.controller = this;
        }
    }

    public bool TryPlaceBottle(
        AlchemistBottleDrag bottle,
        PointerEventData eventData)
    {
        if (isSolved || EventSystem.current == null)
            return false;

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(eventData, results);

        AlchemistBottleSlot targetSlot = null;

        foreach (RaycastResult result in results)
        {
            targetSlot =
                result.gameObject.GetComponentInParent
                <AlchemistBottleSlot>();

            if (targetSlot != null)
                break;
        }

        if (targetSlot == null)
            return false;

        PlaceBottle(bottle, targetSlot);

        return true;
    }

    private void PlaceBottle(
        AlchemistBottleDrag bottle,
        AlchemistBottleSlot targetSlot)
    {
        AlchemistBottleSlot oldSlot =
            bottle.transform.parent
            .GetComponent<AlchemistBottleSlot>();

        if (oldSlot != null && oldSlot != targetSlot)
            oldSlot.currentBottle = null;

        AlchemistBottleDrag otherBottle =
            targetSlot.currentBottle;

        if (otherBottle != null && otherBottle != bottle)
        {
            if (oldSlot != null)
            {
                oldSlot.currentBottle = otherBottle;
                otherBottle.MoveToSlot(oldSlot);
            }
            else
            {
                if (bottleTray != null)
                    otherBottle.transform.SetParent(
                        bottleTray, false);
            }
        }

        targetSlot.currentBottle = bottle;
        bottle.MoveToSlot(targetSlot);

        CheckSolution();
    }

    private void CheckSolution()
    {
        if (slots == null || slots.Length != 4)
            return;

        foreach (AlchemistBottleSlot slot in slots)
        {
            if (slot == null || slot.currentBottle == null)
                return;
        }

        bool correct =
            slots[0].currentBottle.bottleColor ==
                AlchemistBottleDrag.BottleColor.Blue &&
            slots[1].currentBottle.bottleColor ==
                AlchemistBottleDrag.BottleColor.Green &&
            slots[2].currentBottle.bottleColor ==
                AlchemistBottleDrag.BottleColor.Yellow &&
            slots[3].currentBottle.bottleColor ==
                AlchemistBottleDrag.BottleColor.Red;

        if (correct)
        {
            SolvePuzzle();
        }
        else if (feedbackText != null)
        {
            feedbackText.text =
                "Hm. Das scheint nicht die richtige Mischung zu sein.";
        }
    }

    private void SolvePuzzle()
    {
        if (isSolved)
            return;

        isSolved = true;

        if (feedbackText != null)
        {
            feedbackText.text =
                "Na bitte. Ein bisschen Alchemie kann nicht schaden.";
        }

        if (secretCompartment != null)
            secretCompartment.SetActive(true);

        if (gearItem != null)
            gearItem.SetActive(true);

        if (alchemistInspectable != null)
            alchemistInspectable.SetSolvedState();

        onPuzzleSolved?.Invoke();

        Debug.Log("Alchemistenrätsel gelöst!");
    }
}
