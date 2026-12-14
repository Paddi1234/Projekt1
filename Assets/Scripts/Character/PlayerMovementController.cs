
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerMovementController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Animation")]
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float targetX;
    private bool isMoving;
    private bool movementLocked;

    private Interactable targetInteractable;
    private Inspectable targetInspectable;

    private void Start()
    {
        targetX = transform.position.x;

        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (animator == null)
        {
            Debug.LogWarning("No Animator found on Player!");
        }

        if (spriteRenderer == null)
        {
            Debug.LogWarning("No SpriteRenderer found on Player!");
        }

        UpdateWalkingAnimation();
    }

    private void Update()
    {
        // Bewegung blockieren, solange ein Menü oder Dialog offen ist.
        if (IsBlockingUIOpen())
        {
            if (!movementLocked)
                LockMovement();

            UpdateWalkingAnimation();
            return;
        }

        // Eine explizit gesetzte Sperre nicht automatisch aufheben.
        if (movementLocked)
        {
            UpdateWalkingAnimation();
            return;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleClick();
        }

        MoveToTarget();

        UpdateWalkingAnimation();
    }

    private void UpdateWalkingAnimation()
    {
        if (animator == null)
            return;

        bool shouldWalk =
            isMoving &&
            !movementLocked &&
            !IsBlockingUIOpen();

        animator.SetBool("IsWalking", shouldWalk);
    }

    private bool IsBlockingUIOpen()
    {
        // Dialog
        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.dialoguePanel != null &&
            DialogueManager.Instance.dialoguePanel.activeInHierarchy)
        {
            return true;
        }

        // Untersuchung
        if (InvestigationManager.Instance != null &&
            InvestigationManager.Instance.investigationPanel != null &&
            InvestigationManager.Instance.investigationPanel.activeInHierarchy)
        {
            return true;
        }

        // Item-Detailfenster
        if (ItemDetailUI.Instance != null &&
            ItemDetailUI.Instance.itemDetailPanel != null &&
            ItemDetailUI.Instance.itemDetailPanel.activeInHierarchy)
        {
            return true;
        }

        // Pause
        if (Time.timeScale == 0f)
            return true;

        return false;
    }

    private void HandleClick()
    {
        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Vector2 worldPosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(
            worldPosition,
            Vector2.zero
        );

        if (hit.collider != null)
        {
            Inspectable inspectable =
                hit.collider.GetComponentInParent<Inspectable>();

            if (inspectable != null)
            {
                targetInspectable = inspectable;
                targetInteractable = null;

                SetMovementTarget(inspectable.transform);
                return;
            }

            Interactable interactable =
                hit.collider.GetComponentInParent<Interactable>();

            if (interactable != null)
            {
                targetInteractable = interactable;
                targetInspectable = null;

                SetMovementTarget(interactable.transform);
                return;
            }
        }

        // Freien Boden anklicken.
        targetInteractable = null;
        targetInspectable = null;
        targetX = worldPosition.x;
        isMoving = true;
    }

    private void SetMovementTarget(Transform target)
    {
        Transform interactionPoint =
            target.Find("InteractionPoint");

        targetX = interactionPoint != null
            ? interactionPoint.position.x
            : target.position.x;

        isMoving = true;
    }

    private void MoveToTarget()
    {
        if (movementLocked || !isMoving)
            return;

        // Blickrichtung an Bewegungsrichtung anpassen.
        // Originalgrafik schaut nach links.
        if (spriteRenderer != null)
        {
            float direction = targetX - transform.position.x;

            if (direction > 0.01f)
                spriteRenderer.flipX = true;

            else if (direction < -0.01f)
                spriteRenderer.flipX = false;
        }

        float newX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            moveSpeed * Time.deltaTime
        );

        transform.position = new Vector3(
            newX,
            transform.position.y,
            transform.position.z
        );

        if (Mathf.Abs(transform.position.x - targetX) < 0.05f)
        {
            transform.position = new Vector3(
                targetX,
                transform.position.y,
                transform.position.z
            );

            isMoving = false;

            if (targetInteractable != null)
            {
                Interactable target = targetInteractable;
                targetInteractable = null;
                target.Interact();
                return;
            }

            if (targetInspectable != null)
            {
                Inspectable target = targetInspectable;
                targetInspectable = null;
                target.Inspect();
            }
        }
    }

    public void LockMovement()
    {
        movementLocked = true;
        isMoving = false;

        targetInteractable = null;
        targetInspectable = null;

        UpdateWalkingAnimation();

        Debug.Log("PLAYER MOVEMENT LOCKED");
    }

    public void UnlockMovement()
    {
        // Nur freigeben, wenn tatsächlich kein blockierendes
        // Fenster oder Dialog mehr offen ist.
        if (IsBlockingUIOpen())
            return;

        movementLocked = false;

        UpdateWalkingAnimation();

        Debug.Log("PLAYER MOVEMENT UNLOCKED");
    }
}
