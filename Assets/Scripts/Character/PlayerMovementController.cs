using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerMovementController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    private float targetX;
    private bool isMoving;
    private bool movementLocked;

    private Interactable targetInteractable;
    private Inspectable targetInspectable;

    private void Start()
    {
        targetX = transform.position.x;
    }

    private void Update()
    {
        // Bewegung blockieren, solange ein Menü oder Dialog offen ist.
        if (IsBlockingUIOpen())
        {
            if (!movementLocked)
                LockMovement();

            return;
        }

        // Eine explizit gesetzte Sperre nicht automatisch aufheben.
        if (movementLocked)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleClick();
        }

        MoveToTarget();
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
        // Klicks auf UI-Elemente dürfen keine Bewegung in der Welt auslösen.
        //if (EventSystem.current != null &&
        //EventSystem.current.IsPointerOverGameObject())
        //{
        //isMoving = false;
        //targetInteractable = null;
        //targetInspectable = null;
        //return;
        //}

        //if (Camera.main == null)
        //return;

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

        Debug.Log("PLAYER MOVEMENT LOCKED");
    }

    public void UnlockMovement()
    {
        // Nur freigeben, wenn tatsächlich kein blockierendes
        // Fenster oder Dialog mehr offen ist.
        if (IsBlockingUIOpen())
            return;

        movementLocked = false;

        Debug.Log("PLAYER MOVEMENT UNLOCKED");
    }
}