
using UnityEngine;
using UnityEngine.UI;

public class ForgeLever : MonoBehaviour
{
    [Header("Schmiederätsel")]
    public ForgeMachinePuzzleController puzzleController;

    [Tooltip("I = 1, II = 2, III = 3, IV = 4")]
    public int leverID;

    [Header("Hebel-UI")]
    public Image leverImage;

    public Sprite leverUpSprite;
    public Sprite leverDownSprite;
    [Header("Sound")]
    public AudioClip interactionSound;

    private bool isDown = false;
    private Button leverButton;

    private void Awake()
    {
        if (leverImage == null)
        {
            leverImage = GetComponent<Image>();
        }

        leverButton = GetComponent<Button>();

        UpdateSprite();
    }

    private void Start()
    {
        if (leverButton == null)
        {
            Debug.LogWarning(
                name + ": Kein Button gefunden! " +
                "Bitte füge eine Button-Komponente hinzu."
            );
        }
    }

    public void Interact()
    {
        if (puzzleController == null)
        {
            Debug.LogWarning(
                name + ": Kein ForgeMachinePuzzleController zugewiesen!"
            );
            return;
        }

        // Bereits heruntergedrückte Hebel nicht erneut betätigen.
        if (isDown || puzzleController.IsSolved())
            return;

        // Vorhandenen Interaktions-Sound verwenden.
        if (interactionSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(interactionSound);
        }

        puzzleController.PressLever(leverID);
    }

    public void SetLeverDown(bool down)
    {
        isDown = down;
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        if (leverImage == null)
            return;

        Sprite targetSprite = isDown
            ? leverDownSprite
            : leverUpSprite;

        if (targetSprite != null)
        {
            leverImage.sprite = targetSprite;
        }
        else
        {
            Debug.LogWarning(
                name + ": Sprite für die Hebelposition fehlt!"
            );
        }
    }

    public bool IsDown()
    {
        return isDown;
    }
}
