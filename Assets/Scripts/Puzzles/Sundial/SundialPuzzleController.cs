
using UnityEngine;
using UnityEngine.UI;

public class SundialPuzzleController : MonoBehaviour
{
    [Header("Puzzle Target")]
    public Inspectable inspectableToSolve;

    [Tooltip("Zielwinkel: 0 = rechts, 90 = oben.")]
    public float targetAngle = 45f;

    [Range(1f, 30f)]
    public float angleTolerance = 8f;

    [Header("Sundial")]
    public RectTransform sundialFace;
    public RectTransform shadow;

    [Tooltip("Zusätzlicher Winkelversatz des Schatten-Sprites.")]
    public float shadowRotationOffset = 0f;

    [Header("Controls")]
    public Button checkButton;
    public Button resetButton;

    [Header("Initial Position")]
    public float initialAngle = 180f;

    [Header("Intro Dialogue - German")]
    [TextArea(2, 5)]
    public string[] introGermanLines =
    {
        "Der Schatten scheint wichtig zu sein. Ich sollte ihn auf eines der Symbole ausrichten."
    };

    public AudioClip[] introGermanAudioClips;

    [Header("Intro Dialogue - English")]
    [TextArea(2, 5)]
    public string[] introEnglishLines =
    {
        "The shadow seems important. I should align it with one of the symbols."
    };

    public AudioClip[] introEnglishAudioClips;

    [Header("Wrong Position - German")]
    [TextArea(2, 5)]
    public string[] wrongGermanLines =
    {
        "Das ist nicht das richtige Symbol."
    };

    public AudioClip[] wrongGermanAudioClips;

    [Header("Wrong Position - English")]
    [TextArea(2, 5)]
    public string[] wrongEnglishLines =
    {
        "That's not the correct symbol."
    };

    public AudioClip[] wrongEnglishAudioClips;

    [Header("Success - German")]
    [TextArea(2, 5)]
    public string[] successGermanLines =
    {
        "Der Schatten trifft das Symbol! Ein Mechanismus setzt sich in Bewegung."
    };

    public AudioClip[] successGermanAudioClips;

    [Header("Success - English")]
    [TextArea(2, 5)]
    public string[] successEnglishLines =
    {
        "The shadow reaches the symbol! A mechanism begins to move."
    };

    public AudioClip[] successEnglishAudioClips;

    [Header("Sounds")]
    public AudioClip adjustmentSound;
    public AudioClip incorrectSound;
    public AudioClip correctSound;

    private float currentAngle;
    private bool isSolved;
    private bool hasShownIntro;

    private void Awake()
    {
        currentAngle = NormalizeAngle(initialAngle);

        if (checkButton != null)
            checkButton.onClick.AddListener(CheckPuzzle);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetPuzzle);

        SyncSolvedState();
        UpdateShadow();
    }

    private void OnEnable()
    {
        // Den gespeicherten Winkel beibehalten.
        SyncSolvedState();
        UpdateShadow();
    }

    private void OnDestroy()
    {
        if (checkButton != null)
            checkButton.onClick.RemoveListener(CheckPuzzle);

        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetPuzzle);
    }

    private void SyncSolvedState()
    {
        if (inspectableToSolve != null &&
            inspectableToSolve.IsSolved())
        {
            isSolved = true;
        }
    }

    public void SetShadowAngle(float angle)
    {
        if (isSolved)
            return;

        currentAngle = NormalizeAngle(angle);

        UpdateShadow();
        PlaySound(adjustmentSound);
    }

    public void SetShadowFromPointer(
        Vector2 screenPosition,
        Camera eventCamera)
    {
        if (isSolved || sundialFace == null)
            return;

        if (!RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                sundialFace,
                screenPosition,
                eventCamera,
                out Vector2 localPoint))
        {
            return;
        }

        // Verhindert ungenaue Winkel direkt im Mittelpunkt.
        if (localPoint.sqrMagnitude < 100f)
            return;

        float angle =
            Mathf.Atan2(localPoint.y, localPoint.x)
            * Mathf.Rad2Deg;

        SetShadowAngle(angle);
    }

    private void UpdateShadow()
    {
        if (shadow == null)
            return;

        shadow.localRotation = Quaternion.Euler(
            0f,
            0f,
            currentAngle + shadowRotationOffset
        );
    }

    public void CheckPuzzle()
    {
        if (isSolved)
            return;

        float difference = Mathf.Abs(
            Mathf.DeltaAngle(currentAngle, targetAngle)
        );

        if (difference <= angleTolerance)
        {
            SolvePuzzle();
        }
        else
        {
            PlaySound(incorrectSound);

            ShowDialogue(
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
                "SundialPuzzleController: " +
                "Inspectable To Solve ist nicht zugewiesen!"
            );

            return;
        }

        isSolved = true;

        inspectableToSolve.SetSolvedState(true);

        PlaySound(correctSound);

        ShowDialogue(
            successGermanLines,
            successGermanAudioClips,
            successEnglishLines,
            successEnglishAudioClips
        );

        Debug.Log("Sonnenuhr-Rätsel gelöst!");
    }

    public void ResetPuzzle()
    {
        if (isSolved)
            return;

        currentAngle = NormalizeAngle(initialAngle);

        UpdateShadow();
        PlaySound(adjustmentSound);
    }

    public void ShowIntroDialogue()
    {
        if (hasShownIntro || isSolved)
            return;

        hasShownIntro = true;

        ShowDialogue(
            introGermanLines,
            introGermanAudioClips,
            introEnglishLines,
            introEnglishAudioClips
        );
    }

    private float NormalizeAngle(float angle)
    {
        return Mathf.Repeat(angle, 360f);
    }

    private void ShowDialogue(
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

    private void PlaySound(AudioClip clip)
    {
        if (clip != null &&
            AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip);
        }
    }
}
