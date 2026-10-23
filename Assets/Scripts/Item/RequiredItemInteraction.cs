using System.Collections;
using UnityEngine;

public class RequiredItemInteraction : InvestigationObject
{
    [Header("Required Item")]
    public ItemData requiredItem;

    [Tooltip("Soll das Item nach erfolgreicher Verwendung entfernt werden?")]
    public bool consumeItem = true;

    [Header("No Item Selected - German")]
    [TextArea(2, 5)]
    public string[] noItemSelectedGermanLines;
    public AudioClip[] noItemSelectedGermanAudioClips;

    [Header("No Item Selected - English")]
    [TextArea(2, 5)]
    public string[] noItemSelectedEnglishLines;
    public AudioClip[] noItemSelectedEnglishAudioClips;

    [Header("Wrong Item - German")]
    [TextArea(2, 5)]
    public string[] wrongItemGermanLines;
    public AudioClip[] wrongItemGermanAudioClips;

    [Header("Wrong Item - English")]
    [TextArea(2, 5)]
    public string[] wrongItemEnglishLines;
    public AudioClip[] wrongItemEnglishAudioClips;

    [Header("Success - German")]
    [TextArea(2, 5)]
    public string[] successGermanLines;
    public AudioClip[] successGermanAudioClips;

    [Header("Success - English")]
    [TextArea(2, 5)]
    public string[] successEnglishLines;
    public AudioClip[] successEnglishAudioClips;

    [Header("Optional Result Image")]
    [Tooltip("Nur verwenden, wenn kein verknüpftes Inspectable den Bildwechsel übernimmt.")]
    public Sprite resultImage;

    [Header("Objects To Hide")]
    public GameObject[] objectsToHide;

    [Header("Objects To Show")]
    public GameObject[] objectsToShow;

    [Header("Inspectables To Mark Solved")]
    public Inspectable[] inspectablesToMarkSolved;

    [Header("Inspectables To Mark Completed")]
    public Inspectable[] inspectablesToMarkCompleted;

    [Header("Interaction")]
    public bool onlyOnce = true;

    private bool interactionCompleted = false;

    public override void Interact()
    {
        if (isInteracting)
            return;

        if (onlyOnce && interactionCompleted)
            return;

        StartCoroutine(HandleInteraction());
    }

    private IEnumerator HandleInteraction()
    {
        isInteracting = true;

        // Interaktionssound
        if (AudioManager.Instance != null &&
            interactionSound != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        if (soundDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(soundDelay);
        }

        // Inventar prüfen
        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("Kein InventoryManager gefunden!");

            isInteracting = false;
            yield break;
        }

        ItemData selectedItem =
            InventoryManager.Instance.GetSelectedItem();

        // Kein Item ausgewählt
        if (selectedItem == null)
        {
            ShowDialogue(
                noItemSelectedGermanLines,
                noItemSelectedGermanAudioClips,
                noItemSelectedEnglishLines,
                noItemSelectedEnglishAudioClips
            );

            isInteracting = false;
            yield break;
        }

        // Falsches Item ausgewählt
        if (requiredItem == null || selectedItem != requiredItem)
        {
            ShowDialogue(
                wrongItemGermanLines,
                wrongItemGermanAudioClips,
                wrongItemEnglishLines,
                wrongItemEnglishAudioClips
            );

            isInteracting = false;
            yield break;
        }

        // Richtiges Item verwendet
        if (consumeItem)
        {
            InventoryManager.Instance.RemoveItem(requiredItem);
        }
        else
        {
            InventoryManager.Instance.DeselectItem();
        }

        // Objekte verstecken
        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        // Neue Objekte anzeigen
        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

        // Prüfen, ob ein Inspectable den Bildwechsel übernimmt
        bool hasInspectableStateChange = false;

        if (inspectablesToMarkSolved != null)
        {
            foreach (Inspectable inspectable in inspectablesToMarkSolved)
            {
                if (inspectable != null)
                    hasInspectableStateChange = true;
            }
        }

        if (inspectablesToMarkCompleted != null)
        {
            foreach (Inspectable inspectable in inspectablesToMarkCompleted)
            {
                if (inspectable != null)
                    hasInspectableStateChange = true;
            }
        }

        // Optionaler direkter Bildwechsel als Fallback
        if (!hasInspectableStateChange &&
            resultImage != null &&
            InvestigationManager.Instance != null)
        {
            InvestigationManager.Instance.ChangeInvestigationImage(
                resultImage
            );
        }

        // Erfolgsdialog anzeigen
        ShowDialogue(
            successGermanLines,
            successGermanAudioClips,
            successEnglishLines,
            successEnglishAudioClips
        );

        interactionCompleted = true;
        isInteracting = false;

        // Zustände zuletzt aktualisieren, da dadurch die
        // aktuelle Interactive-Objects-Gruppe verschwinden kann.
        if (inspectablesToMarkSolved != null)
        {
            foreach (Inspectable inspectable in inspectablesToMarkSolved)
            {
                if (inspectable != null)
                    inspectable.SetSolvedState(true);
            }
        }

        if (inspectablesToMarkCompleted != null)
        {
            foreach (Inspectable inspectable in inspectablesToMarkCompleted)
            {
                if (inspectable != null)
                    inspectable.SetCompletedState();
            }
        }
    }
}