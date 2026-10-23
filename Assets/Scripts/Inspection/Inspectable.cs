using UnityEngine;

public class Inspectable : MonoBehaviour
{
    private enum ObjectState
    {
        Default,
        Solved,
        Completed
    }

    [Header("Investigation - Default")]
    public Sprite investigationImage;
    public GameObject interactiveObjectsParent;

    [Header("Investigation - Solved")]
    public Sprite solvedInvestigationImage;
    public GameObject solvedInteractiveObjectsParent;

    [Header("Investigation - Completed")]
    public Sprite completedInvestigationImage;
    public GameObject completedInteractiveObjectsParent;

    [Header("World Appearance")]
    public SpriteRenderer worldSpriteRenderer;
    public Sprite solvedWorldSprite;
    public Sprite completedWorldSprite;

    [Header("Initial State")]
    public bool startsSolved = false;
    public bool startsCompleted = false;

    [Header("World Interaction")]
    public Collider2D worldCollider;
    public bool disableColliderAfterCompleted = true;

    private Sprite originalWorldSprite;
    private bool originalColliderEnabled;

    private ObjectState currentState;

    private void Awake()
    {
        if (worldSpriteRenderer == null)
        {
            worldSpriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (worldCollider == null)
        {
            worldCollider = GetComponent<Collider2D>();
        }

        if (worldSpriteRenderer != null)
        {
            originalWorldSprite = worldSpriteRenderer.sprite;
        }

        if (worldCollider != null)
        {
            originalColliderEnabled = worldCollider.enabled;
        }

        if (startsCompleted)
        {
            currentState = ObjectState.Completed;
        }
        else if (startsSolved)
        {
            currentState = ObjectState.Solved;
        }
        else
        {
            currentState = ObjectState.Default;
        }

        UpdateWorldAppearance();
        UpdateColliderState();
    }

    public void Inspect()
    {
        if (currentState == ObjectState.Completed &&
            disableColliderAfterCompleted)
        {
            return;
        }

        if (InvestigationManager.Instance == null)
        {
            Debug.LogWarning(
                "Kein InvestigationManager gefunden!"
            );

            return;
        }

        InvestigationManager.Instance.OpenInvestigation(this);
    }

    // Aufrufen, wenn ein Rätsel erfolgreich gelöst wurde.
    public void SetSolvedState(bool solved = true)
    {
        currentState = solved
            ? ObjectState.Solved
            : ObjectState.Default;

        ApplyState();
    }

    // Aufrufen, wenn ein Gegenstand abgeholt
    // oder eine Aktion endgültig abgeschlossen wurde.
    public void SetCompletedState()
    {
        currentState = ObjectState.Completed;

        ApplyState();
    }

    public bool IsSolved()
    {
        return currentState != ObjectState.Default;
    }

    public bool IsCompleted()
    {
        return currentState == ObjectState.Completed;
    }

    public Sprite GetCurrentInvestigationImage()
    {
        switch (currentState)
        {
            case ObjectState.Solved:
                return solvedInvestigationImage != null
                    ? solvedInvestigationImage
                    : investigationImage;

            case ObjectState.Completed:
                if (completedInvestigationImage != null)
                    return completedInvestigationImage;

                if (solvedInvestigationImage != null)
                    return solvedInvestigationImage;

                return investigationImage;

            default:
                return investigationImage;
        }
    }

    public GameObject GetCurrentInteractiveObjectsParent()
    {
        switch (currentState)
        {
            case ObjectState.Solved:
                return solvedInteractiveObjectsParent != null
                    ? solvedInteractiveObjectsParent
                    : interactiveObjectsParent;

            case ObjectState.Completed:
                if (completedInteractiveObjectsParent != null)
                    return completedInteractiveObjectsParent;

                if (solvedInteractiveObjectsParent != null)
                    return solvedInteractiveObjectsParent;

                return interactiveObjectsParent;

            default:
                return interactiveObjectsParent;
        }
    }

    private void ApplyState()
    {
        UpdateWorldAppearance();
        UpdateColliderState();

        // Falls dieses Objekt gerade untersucht wird,
        // sofort auch das geöffnete Fenster aktualisieren.
        if (InvestigationManager.Instance != null)
        {
            InvestigationManager.Instance
                .RefreshCurrentInvestigation(this);
        }
    }

    private void UpdateWorldAppearance()
    {
        if (worldSpriteRenderer == null)
            return;

        switch (currentState)
        {
            case ObjectState.Default:
                worldSpriteRenderer.sprite = originalWorldSprite;
                break;

            case ObjectState.Solved:
                worldSpriteRenderer.sprite =
                    solvedWorldSprite != null
                        ? solvedWorldSprite
                        : originalWorldSprite;
                break;

            case ObjectState.Completed:
                if (completedWorldSprite != null)
                {
                    worldSpriteRenderer.sprite =
                        completedWorldSprite;
                }
                else if (solvedWorldSprite != null)
                {
                    worldSpriteRenderer.sprite =
                        solvedWorldSprite;
                }
                else
                {
                    worldSpriteRenderer.sprite =
                        originalWorldSprite;
                }

                break;
        }
    }

    private void UpdateColliderState()
    {
        if (worldCollider == null)
            return;

        bool shouldDisable =
            currentState == ObjectState.Completed &&
            disableColliderAfterCompleted;

        worldCollider.enabled =
            originalColliderEnabled && !shouldDisable;
    }
}