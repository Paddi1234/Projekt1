using UnityEngine;
using UnityEngine.UI;

public class InvestigationManager : MonoBehaviour
{
    public static InvestigationManager Instance;

    [Header("UI")]
    public GameObject investigationPanel;
    public Image objectImage;
    public Button closeButton;

    [Header("Player")]
    public PlayerMovementController player;

    private Inspectable currentInspectable;
    private GameObject currentInteractiveObjectsParent;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        if (investigationPanel != null)
        {
            investigationPanel.SetActive(false);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseInvestigation);
        }
    }

    public void OpenInvestigation(Inspectable inspectable)
    {
        if (investigationPanel == null || inspectable == null)
            return;

        if (currentInteractiveObjectsParent != null)
        {
            currentInteractiveObjectsParent.SetActive(false);
        }

        currentInteractiveObjectsParent = null;
        currentInspectable = inspectable;

        investigationPanel.SetActive(true);

        RefreshCurrentInvestigationView();

        if (player != null)
        {
            player.LockMovement();
        }
    }

    public void RefreshCurrentInvestigation(Inspectable inspectable)
    {
        if (currentInspectable != inspectable)
            return;

        RefreshCurrentInvestigationView();
    }

    private void RefreshCurrentInvestigationView()
    {
        if (currentInspectable == null)
            return;

        // Passendes Bild für den Zustand anzeigen.
        Sprite image =
            currentInspectable.GetCurrentInvestigationImage();

        if (objectImage != null)
        {
            objectImage.sprite = image;
            objectImage.gameObject.SetActive(image != null);
        }

        // Passende Gruppe interaktiver Elemente aktivieren.
        GameObject nextParent =
            currentInspectable.GetCurrentInteractiveObjectsParent();

        if (currentInteractiveObjectsParent != null &&
            currentInteractiveObjectsParent != nextParent)
        {
            currentInteractiveObjectsParent.SetActive(false);
        }

        currentInteractiveObjectsParent = nextParent;

        if (currentInteractiveObjectsParent != null)
        {
            currentInteractiveObjectsParent.SetActive(true);
        }
    }

    // Für optionale Bildwechsel, die nicht über den
    // Zustand eines Inspectables gesteuert werden.
    public void ChangeInvestigationImage(Sprite newImage)
    {
        if (objectImage == null || newImage == null)
            return;

        objectImage.sprite = newImage;
    }

    public void CloseInvestigation()
    {
        if (investigationPanel != null)
        {
            investigationPanel.SetActive(false);
        }

        if (currentInteractiveObjectsParent != null)
        {
            currentInteractiveObjectsParent.SetActive(false);
        }

        currentInteractiveObjectsParent = null;
        currentInspectable = null;

        if (player != null)
        {
            player.UnlockMovement();
        }
    }
}