
using System.Collections;
using UnityEngine;

public class RequiredItemInteraction : InvestigationObject
{
    [Header("Required Item")]
    public ItemData requiredItem;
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
    public Sprite resultImage;

    [Header("Objects To Hide")]
    public GameObject[] objectsToHide;

    [Header("Objects To Show")]
    public GameObject[] objectsToShow;

    [Header("Inspectables To Mark Solved")]
    public Inspectable[] inspectablesToMarkSolved;

    [Header("Inspectables To Mark Completed")]
    public Inspectable[] inspectablesToMarkCompleted;

    [Header("Doors To Unlock")]
    [Tooltip("Eindeutige ID dieses Rätsels.")]
    public string puzzleId;

    [Tooltip("Türen, die dieses Rätsel freischaltet.")]
    public RoomExitTrigger[] doorsToUnlock;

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

        if (AudioManager.Instance != null &&
            interactionSound != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        if (soundDelay > 0f)
            yield return new WaitForSecondsRealtime(soundDelay);

        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("Kein InventoryManager gefunden!");
            isInteracting = false;
            yield break;
        }

        ItemData selectedItem =
            InventoryManager.Instance.GetSelectedItem();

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
            InventoryManager.Instance.RemoveItem(requiredItem);
        else
            InventoryManager.Instance.DeselectItem();

        if (objectsToHide != null)
        {
            foreach (GameObject obj in objectsToHide)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        if (objectsToShow != null)
        {
            foreach (GameObject obj in objectsToShow)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }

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

        if (!hasInspectableStateChange &&
            resultImage != null &&
            InvestigationManager.Instance != null)
        {
            InvestigationManager.Instance.ChangeInvestigationImage(
                resultImage
            );
        }

        ShowDialogue(
            successGermanLines,
            successGermanAudioClips,
            successEnglishLines,
            successEnglishAudioClips
        );

        interactionCompleted = true;
        isInteracting = false;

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

        // Zugehörige Türen freischalten
        if (doorsToUnlock != null)
        {
            foreach (RoomExitTrigger door in doorsToUnlock)
            {
                if (door != null)
                    door.UnlockDoor(puzzleId);
            }
        }
    }
}
