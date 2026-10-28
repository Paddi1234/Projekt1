using UnityEngine;
using UnityEngine.UI;

public class ClockPuzzleController : MonoBehaviour
{
    [Header("Puzzle Target")]
    public Inspectable inspectableToSolve;

    [Range(1, 12)]
    public int targetHour = 3;

    [Range(0, 55)]
    public int targetMinute = 15;

    [Header("Initial Time")]
    [Range(1, 12)]
    public int initialHour = 12;

    [Range(0, 55)]
    public int initialMinute = 0;

    [Header("Clock Face and Hands")]
    public RectTransform clockFace;
    public RectTransform hourHand;
    public RectTransform minuteHand;

    [Header("Controls")]
    public Button checkButton;
    public Button resetButton;

    [Header("Intro Dialogue - German")]
    [TextArea(2, 5)]
    public string[] introGermanLines =
    {
        "Die Zeiger lassen sich bewegen. Ich muss die richtige Uhrzeit herausfinden."
    };

    public AudioClip[] introGermanAudioClips;

    [Header("Intro Dialogue - English")]
    [TextArea(2, 5)]
    public string[] introEnglishLines =
    {
        "The hands can be moved. I need to find the correct time."
    };

    public AudioClip[] introEnglishAudioClips;

    [Header("Wrong Time - German")]
    [TextArea(2, 5)]
    public string[] wrongGermanLines =
    {
        "Das scheint nicht die richtige Uhrzeit zu sein."
    };

    public AudioClip[] wrongGermanAudioClips;

    [Header("Wrong Time - English")]
    [TextArea(2, 5)]
    public string[] wrongEnglishLines =
    {
        "That doesn't seem to be the correct time."
    };

    public AudioClip[] wrongEnglishAudioClips;

    [Header("Success - German")]
    [TextArea(2, 5)]
    public string[] successGermanLines =
    {
        "Ein leises Klicken ertönt. Ein verborgenes Fach öffnet sich!"
    };

    public AudioClip[] successGermanAudioClips;

    [Header("Success - English")]
    [TextArea(2, 5)]
    public string[] successEnglishLines =
    {
        "A quiet click sounds. A hidden compartment opens!"
    };

    public AudioClip[] successEnglishAudioClips;

    [Header("Optional Sounds")]
    public AudioClip adjustmentSound;
    public AudioClip incorrectSound;
    public AudioClip correctSound;

    private int currentHour;
    private int currentMinute;

    private bool isSolved;
    private bool hasShownIntro;

    private void Awake()
    {
        currentHour = Mathf.Clamp(initialHour, 1, 12);
        currentMinute = NormalizeMinute(initialMinute);

        if (checkButton != null)
            checkButton.onClick.AddListener(CheckTime);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetClock);

        UpdateClockVisuals();
    }

    private void OnEnable()
    {
        if (inspectableToSolve != null &&
            inspectableToSolve.IsSolved())
        {
            isSolved = true;
        }

        UpdateClockVisuals();

        // Kein Dialog automatisch beim Aktivieren öffnen.
        // Dialoge erscheinen nur nach Prüfen oder bei Erfolg.
    }


    private int NormalizeMinute(int minute)
    {
        minute = Mathf.Clamp(minute, 0, 55);

        return Mathf.RoundToInt(minute / 5f) * 5;
    }

    // Wird vom ClockHandDrag-Script aufgerufen.
    public void SetHandFromPointer(
        bool isHourHand,
        Vector2 screenPosition,
        Camera eventCamera)
    {
        if (isSolved || clockFace == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            clockFace,
            screenPosition,
            eventCamera,
            out Vector2 localPoint))
        {
            return;
        }

        // Verhindert ungenaue Winkel direkt am Mittelpunkt.
        if (localPoint.sqrMagnitude < 25f)
            return;

        // Winkel im Uhrzeigersinn, beginnend bei 12 Uhr.
        float angle = Mathf.Repeat(
            90f - Mathf.Atan2(
                localPoint.y,
                localPoint.x
            ) * Mathf.Rad2Deg,
            360f
        );

        if (isHourHand)
        {
            // Auf die nächste volle Stunde einrasten.
            int selectedHour =
                Mathf.RoundToInt(angle / 30f) % 12;

            currentHour =
                selectedHour == 0 ? 12 : selectedHour;
        }
        else
        {
            // Minuten in Fünf-Minuten-Schritten einstellen.
            int selectedStep =
                Mathf.RoundToInt(angle / 30f);

            currentMinute = (selectedStep * 5) % 60;
        }

        UpdateClockVisuals();
        PlayOptionalSound(adjustmentSound);
    }

    private void UpdateClockVisuals()
    {
        if (hourHand != null)
        {
            // Der Stundenzeiger wandert zwischen den Stunden mit.
            float hourAngle =
                (currentHour % 12) * 30f
                + currentMinute * 0.5f;

            hourHand.localRotation =
                Quaternion.Euler(0f, 0f, -hourAngle);
        }

        if (minuteHand != null)
        {
            float minuteAngle = currentMinute * 6f;

            minuteHand.localRotation =
                Quaternion.Euler(0f, 0f, -minuteAngle);
        }
    }

    public void CheckTime()
    {
        if (isSolved)
            return;

        if (currentHour == targetHour &&
            currentMinute == targetMinute)
        {
            SolvePuzzle();
        }
        else
        {
            PlayOptionalSound(incorrectSound);

            ShowLocalizedDialogue(
                wrongGermanLines,
                wrongGermanAudioClips,
                wrongEnglishLines,
                wrongEnglishAudioClips
            );
        }
    }

    private void SolvePuzzle()
    {
        if (isSolved)
            return;

        if (inspectableToSolve == null)
        {
            Debug.LogError(
                "ClockPuzzleController: Inspectable To Solve ist nicht zugewiesen!"
            );
            return;
        }

        isSolved = true;

        Debug.Log(
            "Uhrenrätsel gelöst! Zustandswechsel für: " +
            inspectableToSolve.name
        );

        // Zustand wechseln:
        // Welt-Sprite, Untersuchungsbild und Objektgruppe aktualisieren.
        inspectableToSolve.SetSolvedState(true);

        PlayOptionalSound(correctSound);

        // Erfolgsdialog anzeigen.
        ShowLocalizedDialogue(
            successGermanLines,
            successGermanAudioClips,
            successEnglishLines,
            successEnglishAudioClips
        );
    }

    public void ResetClock()
    {
        if (isSolved)
            return;

        currentHour = Mathf.Clamp(initialHour, 1, 12);
        currentMinute = NormalizeMinute(initialMinute);

        UpdateClockVisuals();
        PlayOptionalSound(adjustmentSound);
    }

    private void ShowLocalizedDialogue(
        string[] germanLines,
        AudioClip[] germanClips,
        string[] englishLines,
        AudioClip[] englishClips)
    {
        if (DialogueManager.Instance == null)
            return;

        bool isGerman =
            LanguageManager.Instance == null ||
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.German;

        string[] lines =
            isGerman ? germanLines : englishLines;

        AudioClip[] clips =
            isGerman ? germanClips : englishClips;

        if (lines == null || lines.Length == 0)
            return;

        DialogueManager.Instance.ShowDialogue(
            "Chronos",
            lines,
            clips
        );
    }

    private void PlayOptionalSound(AudioClip clip)
    {
        if (clip != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
    }
}