
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

public class ManuscriptPuzzleController : MonoBehaviour
{
    [Header("Pages")]
    public Transform pageTray;

    [Header("Slots - Reihenfolge von links nach rechts")]
    public ManuscriptPageSlot[] slots;

    [Header("Result")]
    public GameObject completedManuscript;
    public TMP_Text feedbackText;

    [TextArea(2, 5)]
    public string germanSuccessMessage =
        "Das Manuskript ist vollständig.";

    [TextArea(2, 5)]
    public string englishSuccessMessage =
        "The manuscript is complete.";

    [Header("Puzzle State")]
    public bool puzzleSolved;

    // Slot-Reihenfolge: Keimling, Pflanze, Baum,
    // Herbst, Winter, neuer Keimling.
    private readonly int[] correctOrder =
        { 1, 3, 5, 0, 2, 4 };

    private void Awake()
    {
        // Alle Seiten finden, auch wenn sie deaktiviert sind.
        ManuscriptPageDrag[] pages =
            GetComponentsInChildren<ManuscriptPageDrag>(true);

        foreach (ManuscriptPageDrag page in pages)
            page.controller = this;
    }

    private void Start()
    {
        puzzleSolved = false;

        // Seiten explizit über das PageTray zuweisen.
        if (pageTray != null)
        {
            ManuscriptPageDrag[] pages =
                pageTray.GetComponentsInChildren<ManuscriptPageDrag>(true);

            foreach (ManuscriptPageDrag page in pages)
            {
                page.controller = this;
                Debug.Log("Controller zugewiesen: " + page.name);
            }
        }
        else
        {
            Debug.LogError(
                "ManuscriptPuzzleController: Page Tray ist nicht zugewiesen!",
                this);
        }

        // Slots vorbereiten.
        if (slots != null)
        {
            foreach (ManuscriptPageSlot slot in slots)
            {
                if (slot != null)
                    slot.currentPage = null;
            }
        }

        if (completedManuscript != null)
            completedManuscript.SetActive(false);

        if (feedbackText != null)
            feedbackText.text = "";
    }

    public bool TryPlacePage(
        ManuscriptPageDrag page,
        PointerEventData eventData)
    {
        if (puzzleSolved || page == null)
            return false;

        if (EventSystem.current == null)
        {
            Debug.LogError("Kein EventSystem in der Szene!");
            return false;
        }

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        ManuscriptPageSlot targetSlot = null;

        foreach (RaycastResult result in results)
        {
            ManuscriptPageSlot foundSlot =
                result.gameObject.GetComponent<ManuscriptPageSlot>();

            if (foundSlot == null)
            {
                foundSlot =
                    result.gameObject.GetComponentInParent<ManuscriptPageSlot>();
            }

            if (foundSlot != null && IsValidSlot(foundSlot))
            {
                targetSlot = foundSlot;
                break;
            }
        }

        if (targetSlot == null)
        {
            Debug.LogWarning("DROP: Kein gültiger Slot gefunden!");
            return false;
        }

        Debug.Log("DROP: Slot erkannt: " + targetSlot.name);

        PlacePage(page, targetSlot);
        CheckSolution();

        return true;
    }

    private bool IsValidSlot(ManuscriptPageSlot slot)
    {
        if (slots == null)
            return false;

        foreach (ManuscriptPageSlot validSlot in slots)
        {
            if (validSlot == slot)
                return true;
        }

        return false;
    }

    private void PlacePage(
        ManuscriptPageDrag page,
        ManuscriptPageSlot targetSlot)
    {
        ManuscriptPageSlot oldSlot = page.CurrentSlot;
        ManuscriptPageDrag otherPage = targetSlot.currentPage;

        // Wird eine Seite auf ihren bisherigen Slot gezogen,
        // bleibt sie einfach dort.
        if (oldSlot == targetSlot)
        {
            page.MoveToSlot(targetSlot);
            return;
        }

        // Zielslot ist belegt: die Seiten tauschen.
        if (otherPage != null && otherPage != page)
        {
            if (oldSlot != null)
            {
                oldSlot.currentPage = null;
                otherPage.MoveToSlot(oldSlot);
            }
            else
            {
                otherPage.ReturnToTrayPosition();
            }
        }

        // Seite in den Zielslot verschieben.
        if (oldSlot != null)
            oldSlot.currentPage = null;

        page.MoveToSlot(targetSlot);
    }

    private void CheckSolution()
    {
        if (slots == null || slots.Length != correctOrder.Length)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null || slots[i].currentPage == null)
                return;

            if (slots[i].currentPage.pageID != correctOrder[i])
                return;
        }

        SolvePuzzle();
    }

    private void SolvePuzzle()
    {
        if (puzzleSolved)
            return;

        puzzleSolved = true;

        if (feedbackText != null)
        {
            bool german =
                LanguageManager.Instance == null ||
                LanguageManager.Instance.CurrentLanguage ==
                LanguageManager.Language.German;

            feedbackText.text = german
                ? germanSuccessMessage
                : englishSuccessMessage;
        }

        if (completedManuscript != null)
            completedManuscript.SetActive(true);

        ManuscriptPageDrag[] pages =
            GetComponentsInChildren<ManuscriptPageDrag>(true);

        foreach (ManuscriptPageDrag page in pages)
            page.enabled = false;

        Debug.Log("Manuskript-Rätsel gelöst!");
    }
}
