
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ChestCombinationLock : MonoBehaviour
{
    [Header("Ziffern - TextMeshPro")]
    public TMP_Text digit1Text;
    public TMP_Text digit2Text;
    public TMP_Text digit3Text;

    [Header("Richtige Kombination")]
    public int correctDigit1 = 3;
    public int correctDigit2 = 7;
    public int correctDigit3 = 2;

    [Header("Kiste")]
    public Inspectable chestInspectable;

    [Header("Optional: Rückmeldung")]
    public TMP_Text feedbackText;

    [Header("Events")]
    public UnityEvent onCorrectCombination;
    public UnityEvent onWrongCombination;

    private int digit1 = 0;
    private int digit2 = 0;
    private int digit3 = 0;

    private bool isSolved = false;

    private void Start()
    {
        UpdateDisplay();

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
    }

    // Erste Ziffer
    public void Digit1Up()
    {
        ChangeDigit(ref digit1, 1);
    }

    public void Digit1Down()
    {
        ChangeDigit(ref digit1, -1);
    }

    // Zweite Ziffer
    public void Digit2Up()
    {
        ChangeDigit(ref digit2, 1);
    }

    public void Digit2Down()
    {
        ChangeDigit(ref digit2, -1);
    }

    // Dritte Ziffer
    public void Digit3Up()
    {
        ChangeDigit(ref digit3, 1);
    }

    public void Digit3Down()
    {
        ChangeDigit(ref digit3, -1);
    }

    private void ChangeDigit(ref int digit, int direction)
    {
        if (isSolved)
            return;

        digit += direction;

        if (digit > 9)
            digit = 0;

        if (digit < 0)
            digit = 9;

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (digit1Text != null)
            digit1Text.text = digit1.ToString();

        if (digit2Text != null)
            digit2Text.text = digit2.ToString();

        if (digit3Text != null)
            digit3Text.text = digit3.ToString();
    }

    // Wird vom ÖFFNEN-Button aufgerufen
    public void CheckCombination()
    {
        if (isSolved)
            return;

        bool correct =
            digit1 == correctDigit1 &&
            digit2 == correctDigit2 &&
            digit3 == correctDigit3;

        if (correct)
        {
            isSolved = true;

            if (feedbackText != null)
                feedbackText.text = "Die Kiste öffnet sich!";

            if (chestInspectable != null)
            {
                chestInspectable.SetSolvedState();
            }
            else
            {
                Debug.LogWarning(
                    "ChestCombinationLock: Chest Inspectable fehlt!"
                );
            }

            onCorrectCombination.Invoke();

            Debug.Log("Zahlenschloss richtig: Kiste geöffnet!");
        }
        else
        {
            if (feedbackText != null)
                feedbackText.text = "Falsche Kombination.";

            onWrongCombination.Invoke();

            Debug.Log("Falsche Kombination!");
        }
    }
}

