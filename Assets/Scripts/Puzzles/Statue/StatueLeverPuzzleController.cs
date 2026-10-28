

using UnityEngine;
using UnityEngine.Events;

public class StatueLeverPuzzleController : MonoBehaviour
{
    [Header("Hebel")]
    public StatueLever[] levers;

    [Tooltip("0 = Sonne, 1 = Blitz, 2 = Mond")]
    public int[] correctSequence = { 0, 1, 2 };

    [Header("Tür nach erfolgreicher Lösung")]
    [Tooltip("Muss mit der Required Puzzle Id der Tür übereinstimmen.")]
    public string solvedPuzzleId = "Statuenraetsel";

    [System.Serializable]
    public class PuzzleSolvedEvent : UnityEvent<string> { }

    public PuzzleSolvedEvent onPuzzleSolved;

    [Header("Dialog - Deutsch")]
    [TextArea(2, 4)]
    public string[] wrongGermanLines =
    {
        "Das war die falsche Reihenfolge. Die Hebel springen zurück!"
    };

    [TextArea(2, 4)]
    public string[] successGermanLines =
    {
        "Ein tiefes Grollen hallt durch den Raum. Eine geheime Tür öffnet sich!"
    };

    [Header("Dialog - Englisch")]
    [TextArea(2, 4)]
    public string[] wrongEnglishLines =
    {
        "That was the wrong order. The levers reset!"
    };

    [TextArea(2, 4)]
    public string[] successEnglishLines =
    {
        "A deep rumble fills the room. A secret door opens!"
    };

    [Header("Audio")]
    public AudioClip wrongSound;
    public AudioClip successSound;

    private int currentStep = 0;
    private bool puzzleSolved = false;

    private void Awake()
    {
        ResetLevers();
    }

    public void PressLever(int leverID)
    {
        if (puzzleSolved)
            return;

        if (correctSequence == null || correctSequence.Length == 0)
        {
            Debug.LogWarning(
                "StatueLeverPuzzleController: Die Reihenfolge fehlt!"
            );
            return;
        }

        if (currentStep >= correctSequence.Length)
            return;

        if (leverID == correctSequence[currentStep])
        {
            SetLeverState(leverID, true);
            currentStep++;

            Debug.Log(
                "Richtiger Hebel: "
                + currentStep + "/" + correctSequence.Length
            );

            if (currentStep >= correctSequence.Length)
            {
                SolvePuzzle();
            }
        }
        else
        {
            currentStep = 0;
            ResetLevers();

            PlaySound(wrongSound);

            ShowDialogue(
                wrongGermanLines,
                wrongEnglishLines
            );

            Debug.Log("Falscher Hebel! Rätsel zurückgesetzt.");
        }
    }

    private void ResetLevers()
    {
        if (levers == null)
            return;

        foreach (StatueLever lever in levers)
        {
            if (lever != null)
                lever.SetLeverDown(false);
        }
    }

    private void SetLeverState(int leverID, bool down)
    {
        if (levers == null)
            return;

        foreach (StatueLever lever in levers)
        {
            if (lever != null && lever.leverID == leverID)
            {
                lever.SetLeverDown(down);
                return;
            }
        }
    }

    private void SolvePuzzle()
    {
        if (puzzleSolved)
            return;

        puzzleSolved = true;

        PlaySound(successSound);

        ShowDialogue(
            successGermanLines,
            successEnglishLines
        );

        // Übergibt die Rätsel-ID an RoomExitTrigger.UnlockDoor(string).
        onPuzzleSolved?.Invoke(solvedPuzzleId);

        Debug.Log(
            "Statuenrätsel erfolgreich gelöst! Rätsel-ID: "
            + solvedPuzzleId
        );
    }

    private void ShowDialogue(
        string[] germanLines,
        string[] englishLines)
    {
        if (DialogueManager.Instance == null)
            return;

        bool isGerman =
            LanguageManager.Instance == null ||
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.German;

        string[] lines = isGerman
            ? germanLines
            : englishLines;

        if (lines == null || lines.Length == 0)
            return;

        DialogueManager.Instance.ShowDialogue(
            "Chronos",
            lines
        );
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
    }

    public bool IsSolved()
    {
        return puzzleSolved;
    }
}
