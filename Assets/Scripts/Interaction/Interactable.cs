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

    [Header("English")]
    [TextArea(2, 5)]
    public string[] englishLines;
    public AudioClip[] englishAudioClips;

    private bool isInteracting = false;

    public virtual void Interact()
    {
        if (isInteracting)
            return;

        StartCoroutine(PlayInteraction());
    }

    private IEnumerator PlayInteraction()
    {
        isInteracting = true;

        // Interaktions-Sound
        if (AudioManager.Instance != null && interactionSound != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        // kurze Pause
        yield return new WaitForSeconds(soundDelay);

        string[] lines;
        AudioClip[] audioClips;

        if (LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.German)
        {
            lines = germanLines;
            audioClips = germanAudioClips;
        }
        else
        {
            lines = englishLines;
            audioClips = englishAudioClips;
        }

        DialogueManager.Instance.ShowDialogue(
            objectName,
            lines,
            audioClips
        );

        isInteracting = false;
    }
}