using System.Collections;
using UnityEngine;

public class ItemPickupInteraction : InvestigationObject
{
    [Header("Inventory")]
    public ItemData itemToGive;

    [Header("Object To Hide")]
    public GameObject objectToHide;

    [Header("Inspectable State Changes")]
    public Inspectable[] inspectablesToMarkCompleted;

    public override void Interact()
    {
        if (isInteracting)
            return;

        if (itemToGive == null)
        {
            Debug.LogWarning(
                "Kein Item To Give bei " + gameObject.name
            );

            return;
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning("Kein InventoryManager gefunden!");
            return;
        }

        if (InventoryManager.Instance.HasItem(itemToGive))
        {
            Debug.Log("Dieses Item befindet sich bereits im Inventar.");
            return;
        }

        bool added =
            InventoryManager.Instance.AddItem(itemToGive);

        if (!added)
            return;

        isInteracting = true;

        StartCoroutine(FinishPickup());
    }

    private IEnumerator FinishPickup()
    {
        if (AudioManager.Instance != null &&
            interactionSound != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        if (soundDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(soundDelay);
        }

        // Dialog anzeigen, bevor das angeklickte Objekt
        // oder seine Gruppe deaktiviert wird.
        ShowDialogue(
            germanLines,
            germanAudioClips,
            englishLines,
            englishAudioClips
        );

        isInteracting = false;

        // Verknüpfte Objekte auf den abgeschlossenen
        // Zustand setzen. Das aktualisiert bei Bedarf
        // auch das aktuell offene Untersuchungsfenster.
        if (inspectablesToMarkCompleted != null)
        {
            foreach (Inspectable inspectable in inspectablesToMarkCompleted)
            {
                if (inspectable != null)
                {
                    inspectable.SetCompletedState();
                }
            }
        }

        // Sichtbares Pickup verstecken.
        if (objectToHide != null)
        {
            objectToHide.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}