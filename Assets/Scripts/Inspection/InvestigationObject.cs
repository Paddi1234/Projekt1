using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InvestigationObject : MonoBehaviour
{
    [Header("Button")]
    public Button button;

    [Header("Object")]
    public string objectName = "Objekt";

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

    protected bool isInteracting = false;

    private void Awake()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.AddListener(Interact);
        }
    }

    public virtual void Interact()
    {
        if (isInteracting)
            return;

        StartCoroutine(PlayInteraction());
    }

    protected IEnumerator PlayInteraction()
    {
        isInteracting = true;

        if (AudioManager.Instance != null &&
            interactionSound != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        if (soundDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(soundDelay);
        }

        ShowDialogue(
            germanLines,
            germanAudioClips,
            englishLines,
            englishAudioClips
        );

        isInteracting = false;
    }

    protected void ShowDialogue(
        string[] germanTexts,
        AudioClip[] germanClips,
        string[] englishTexts,
        AudioClip[] englishClips)
    {
        if (DialogueManager.Instance == null)
            return;

        bool isGerman =
            LanguageManager.Instance != null &&
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.German;

        string[] lines = isGerman ? germanTexts : englishTexts;

        AudioClip[] audioClips =
            isGerman ? germanClips : englishClips;

        if (lines == null || lines.Length == 0)
            return;

        DialogueManager.Instance.ShowDialogue(
            objectName,
            lines,
            audioClips
        );
    }
}