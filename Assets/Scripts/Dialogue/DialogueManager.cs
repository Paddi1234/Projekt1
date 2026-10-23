using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("UI")]
    public GameObject dialoguePanel;
    public TMP_Text speakerNameText;
    public TMP_Text dialogueText;

    [Header("Player")]
    public PlayerMovementController player;

    private string[] currentLines;
    private AudioClip[] currentAudioClips;
    private int currentLineIndex;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    // =========================================================
    // DIALOG ÖFFNEN
    // =========================================================

    public void ShowDialogue(
        string speakerName,
        string[] lines,
        AudioClip[] audioClips = null)
    {
        if (lines == null || lines.Length == 0)
            return;

        if (dialoguePanel == null)
        {
            Debug.LogWarning(
                "DialogueManager: Dialogue Panel fehlt!"
            );
            return;
        }

        currentLines = lines;
        currentAudioClips = audioClips;
        currentLineIndex = 0;

        dialoguePanel.SetActive(true);
        dialoguePanel.transform.SetAsLastSibling();

        if (speakerNameText != null)
        {
            speakerNameText.text = speakerName;
        }

        ShowCurrentLine();

        // Bewegung sperren, solange der Dialog offen ist.
        if (player != null)
        {
            player.LockMovement();
        }
    }

    // =========================================================
    // AKTUELLE DIALOGZEILE ANZEIGEN
    // =========================================================

    private void ShowCurrentLine()
    {
        if (currentLines == null ||
            currentLineIndex < 0 ||
            currentLineIndex >= currentLines.Length)
        {
            return;
        }

        if (dialogueText != null)
        {
            dialogueText.text =
                currentLines[currentLineIndex];
        }

        PlayCurrentVoice();
    }

    // =========================================================
    // VOICE ABSPIELEN
    // =========================================================

    private void PlayCurrentVoice()
    {
        if (AudioManager.Instance == null)
            return;

        if (currentAudioClips == null ||
            currentLineIndex >= currentAudioClips.Length)
        {
            AudioManager.Instance.StopVoice();
            return;
        }

        AudioClip clip =
            currentAudioClips[currentLineIndex];

        if (clip != null)
        {
            AudioManager.Instance.PlayVoice(clip);
        }
        else
        {
            AudioManager.Instance.StopVoice();
        }
    }

    // =========================================================
    // NÄCHSTE DIALOGZEILE
    // =========================================================

    public void NextLine()
    {
        if (currentLines == null)
            return;

        currentLineIndex++;

        if (currentLineIndex >= currentLines.Length)
        {
            CloseDialogue();
            return;
        }

        ShowCurrentLine();
    }

    // =========================================================
    // DIALOG SCHLIESSEN
    // =========================================================

    public void CloseDialogue()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopVoice();
        }

        currentLines = null;
        currentAudioClips = null;
        currentLineIndex = 0;

        if (player == null)
            return;

        // Ist noch eine Untersuchung offen?
        bool investigationOpen =
            InvestigationManager.Instance != null &&
            InvestigationManager.Instance.investigationPanel != null &&
            InvestigationManager.Instance.investigationPanel.activeInHierarchy;

        // Ist noch das Item-Detailfenster offen?
        bool itemDetailsOpen =
            ItemDetailUI.Instance != null &&
            ItemDetailUI.Instance.itemDetailPanel != null &&
            ItemDetailUI.Instance.itemDetailPanel.activeInHierarchy;

        // Bewegung nur freigeben, wenn kein anderes
        // blockierendes Fenster offen ist.
        if (investigationOpen || itemDetailsOpen)
        {
            player.LockMovement();
        }
        else
        {
            player.UnlockMovement();
        }
    }
}