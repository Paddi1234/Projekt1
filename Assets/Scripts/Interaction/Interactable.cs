
using System.Collections;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    [Header("Object")]
    public string objectName = "Object";

    [Header("Interaction Sound")]
    public AudioClip interactionSound;
    public float soundDelay = 0.2f;

    [Header("German")]
    [TextArea(2, 5)]
    public string[] germanLines;

    public AudioClip[] germanAudioClips;

    [Tooltip("Sprecher für jede deutsche Dialogzeile")]
    public string[] germanSpeakers;

    [Header("English")]
    [TextArea(2, 5)]
    public string[] englishLines;

    public AudioClip[] englishAudioClips;

    [Tooltip("Sprecher für jede englische Dialogzeile")]
    public string[] englishSpeakers;

    private bool isInteracting = false;

    public virtual void Interact()
    {
        if (isInteracting)
            return;

        if (DialogueManager.Instance == null)
        {
            Debug.LogWarning(
                "Interactable: DialogueManager fehlt!"
            );
            return;
        }

        StartCoroutine(PlayInteraction());
    }

    private IEnumerator PlayInteraction()
    {
        isInteracting = true;

        // Interaktions-Sound
        if (AudioManager.Instance != null &&
            interactionSound != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        // Kurze Pause vor dem Dialog
        if (soundDelay > 0f)
        {
            yield return new WaitForSeconds(soundDelay);
        }

        string[] lines;
        AudioClip[] audioClips;
        string[] speakers;

        // Sprache auswählen
        if (LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.German)
        {
            lines = germanLines;
            audioClips = germanAudioClips;
            speakers = germanSpeakers;
        }
        else
        {
            lines = englishLines;
            audioClips = englishAudioClips;
            speakers = englishSpeakers;
        }

        DialogueManager.Instance.ShowDialogue(
            objectName,
            lines,
            audioClips,
            speakers
        );

        isInteracting = false;
    }
}