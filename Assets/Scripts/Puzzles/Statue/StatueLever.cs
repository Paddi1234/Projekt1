
using UnityEngine;

public class StatueLever : Interactable
{
    [Header("Statuenrätsel")]
    public StatueLeverPuzzleController puzzleController;

    [Tooltip("0 = Sonne, 1 = Blitz, 2 = Mond")]
    public int leverID;

    [Header("Hebel-Sprites")]
    public SpriteRenderer leverSpriteRenderer;
    public Sprite leverUpSprite;
    public Sprite leverDownSprite;

    private bool isDown = false;

    private void Awake()
    {
        if (leverSpriteRenderer == null)
        {
            leverSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        UpdateSprite();
    }

    public override void Interact()
    {
        if (puzzleController == null)
        {
            Debug.LogWarning(
                name + ": Kein StatueLeverPuzzleController zugewiesen!"
            );
            return;
        }

        // Bereits umgelegte Hebel können nicht erneut betätigt werden.
        if (isDown || puzzleController.IsSolved())
        {
            return;
        }

        // Den vorhandenen Interaktions-Sound verwenden.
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
        if (leverSpriteRenderer == null)
        {
            return;
        }

        Sprite targetSprite = isDown
            ? leverDownSprite
            : leverUpSprite;

        if (targetSprite != null)
        {
            leverSpriteRenderer.sprite = targetSprite;
        }
    }

    public bool IsDown()
    {
        return isDown;
    }
}
