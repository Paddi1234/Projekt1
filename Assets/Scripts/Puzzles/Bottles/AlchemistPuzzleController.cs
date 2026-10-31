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
        if (feedbackText != null)
            feedbackText.text = "";

        // Alle Flaschen in der Szene finden und zuweisen.
        // Funktioniert auch mit Flaschen in inaktiven UI-Objekten.
        AlchemistBottleDrag[] bottles =
            FindObjectsByType<AlchemistBottleDrag>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (AlchemistBottleDrag bottle in bottles)
        {
            bottle.controller = this;
            Debug.Log("Controller zugewiesen an: " + bottle.name);
        }

        // Das Geheimfach zunächst verbergen.
        if (secretCompartment != null)
            secretCompartment.SetActive(false);
    }

    public bool TryPlaceBottle(
        AlchemistBottleDrag bottle,
        PointerEventData eventData)
    {
        if (isSolved || EventSystem.current == null)
            return false;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        AlchemistBottleSlot targetSlot = null;

        foreach (RaycastResult result in results)
        {
            AlchemistBottleSlot foundSlot =
                result.gameObject.GetComponentInParent<AlchemistBottleSlot>();

            if (foundSlot != null)
            {
                // Nur Slots akzeptieren, die zu diesem Puzzle gehören.
                foreach (AlchemistBottleSlot slot in slots)
                {
                    if (slot == foundSlot)
                    {
                        targetSlot = foundSlot;
                        break;
                    }
                }
            }

            if (targetSlot != null)
                break;
        }

        if (targetSlot == null)
        {
            Debug.LogWarning("Kein gültiger Slot erkannt!");
            return false;
        }

        Debug.Log("Slot erkannt: " + targetSlot.name);

        PlaceBottle(bottle, targetSlot);
        return true;
    }

    private void PlaceBottle(
        AlchemistBottleDrag bottle,
        AlchemistBottleSlot targetSlot)
    {
        if (bottle == null || targetSlot == null)
            return;

        // Den Slot ermitteln, in dem die Flasche bisher lag.
        AlchemistBottleSlot oldSlot = null;

        foreach (AlchemistBottleSlot slot in slots)
        {
            if (slot != null && slot.currentBottle == bottle)
            {
                oldSlot = slot;
                break;
            }
        }

        AlchemistBottleDrag otherBottle = targetSlot.currentBottle;

        // Falls der Zielslot belegt ist, tauschen wir die Flaschen.
        if (otherBottle != null && otherBottle != bottle)
        {
            if (oldSlot != null)
            {
                otherBottle.MoveToSlot(oldSlot);
            }
            else if (bottleTray != null)
            {
                otherBottle.transform.SetParent(bottleTray, false);
                otherBottle.ReturnToTrayPosition();
                targetSlot.currentBottle = null;
            }
            else
            {
                Debug.LogWarning("Bottle Tray ist nicht zugewiesen!");
                return;
            }
        }

        // Alten Slot freigeben.
        if (oldSlot != null && oldSlot != targetSlot)
            oldSlot.currentBottle = null;

        // Flasche im neuen Slot ablegen.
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

        if (alchemistInspectable != null)
            alchemistInspectable.SetSolvedState();

        onPuzzleSolved?.Invoke();

        Debug.Log("Alchemistenrätsel gelöst!");
    }
}
