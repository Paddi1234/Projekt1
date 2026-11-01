using UnityEngine;

public class ForgeMachinePuzzleController : MonoBehaviour
{
    [Header("Hebel")]
    public ForgeLever[] levers;

    [Tooltip("Richtige Reihenfolge: IV -> I -> III")]
    public int[] correctSequence = { 4, 1, 3 };

    [Header("Schublade")]
    public GameObject drawerClosed;
    public GameObject drawerOpen;

    [Header("Dialog - Deutsch")]
    [TextArea(2, 4)]
    public string[] wrongGermanLines =
    {
        "Nein. Das war wohl nicht die richtige Reihenfolge.",
        "Die Hebel springen zurück. Na toll."
    };

    [TextArea(2, 4)]
    public string[] successGermanLines =
    {
        "Ein lautes Klacken ertönt. Die Schublade öffnet sich.",
        "Na bitte. Die Maschine hat also doch noch einen Nutzen."
    };

    [Header("Dialog - Englisch")]
    [TextArea(2, 4)]
    public string[] wrongEnglishLines =
    {
        "Nope. That wasn't the correct sequence.",
        "The levers reset. Wonderful."
    };

    [TextArea(2, 4)]
    public string[] successEnglishLines =
    {
        "A loud click echoes through the room. The drawer opens.",
        "There we go. At least the machine is still useful."
    };

    [Header("Audio")]
    public AudioClip wrongSound;
    public AudioClip successSound;

    private int currentStep = 0;
    private bool puzzleSolved = false;

    private void Awake()
    {
        ResetLevers();

        if (drawerClosed != null)
            drawerClosed.SetActive(true);

        if (drawerOpen != null)
            drawerOpen.SetActive(false);
    }

    public void PressLever(int leverID)
    {
        if (puzzleSolved)
            return;

        if (correctSequence == null || correctSequence.Length == 0)
        {
            Debug.LogWarning(
                "ForgeMachinePuzzleController: Die Reihenfolge fehlt!"
            );
            return;
        }

        if (currentStep >= correctSequence.Length)
            return;

        if (leverID == correctSequence[currentStep])
        {
            // Richtigen Hebel nach unten drücken.
            SetLeverState(leverID, true);

            currentStep++;

            Debug.Log(
                "Schmiederätsel: Richtiger Hebel! "
                + currentStep + "/" + correctSequence.Length
            );

            if (currentStep >= correctSequence.Length)
            {
                SolvePuzzle();
            }
        }
        else
        {
            // Falsche Reihenfolge: alle Hebel zurücksetzen.
            currentStep = 0;
            ResetLevers();

            PlaySound(wrongSound);

            ShowDialogue(
                wrongGermanLines,
                wrongEnglishLines
            );

            Debug.Log("Schmiederätsel: Falsche Reihenfolge!");
        }
    }

    private void ResetLevers()
    {
        if (levers == null)
            return;

        foreach (ForgeLever lever in levers)
        {
            if (lever != null)
                lever.SetLeverDown(false);
        }
    }

    private void SetLeverState(int leverID, bool down)
    {
        if (levers == null)
            return;

        foreach (ForgeLever lever in levers)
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

        // Schublade öffnen.
        if (drawerClosed != null)
            drawerClosed.SetActive(false);

        if (drawerOpen != null)
            drawerOpen.SetActive(true);

        PlaySound(successSound);

        ShowDialogue(
            successGermanLines,
            successEnglishLines
        );

        Debug.Log("Schmiederätsel erfolgreich gelöst!");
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
