using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDetailUI : MonoBehaviour
{
    public static ItemDetailUI Instance;

    [Header("Panel")]
    public GameObject itemDetailPanel;

    [Header("UI")]
    public Image itemIcon;
    public TMP_Text itemNameText;
    public TMP_Text itemDescriptionText;
    public Button closeButton;

    [Header("Player")]
    public PlayerMovementController player;

    private ItemData currentItem;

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

        FindPlayerIfNeeded();
    }

    private void Start()
    {
        if (itemDetailPanel != null)
        {
            itemDetailPanel.SetActive(false);
        }

        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(CloseItemDetails);
            closeButton.onClick.AddListener(CloseItemDetails);
        }
    }

    private void FindPlayerIfNeeded()
    {
        if (player == null)
        {
            player = Object.FindFirstObjectByType<PlayerMovementController>();
        }
    }

    public void OpenItemDetails(ItemData item)
    {
        if (item == null)
            return;

        FindPlayerIfNeeded();

        currentItem = item;

        UpdateItemDetails();

        if (itemDetailPanel != null)
        {
            itemDetailPanel.SetActive(true);
        }

        if (player != null)
        {
            player.LockMovement();
        }
        else
        {
            Debug.LogWarning(
                "ItemDetailUI: Player mit CharacterController nicht gefunden!"
            );
        }
    }

    private void UpdateItemDetails()
    {
        if (currentItem == null)
            return;

        if (itemIcon != null)
        {
            itemIcon.sprite = currentItem.icon;
            itemIcon.gameObject.SetActive(currentItem.icon != null);
        }

        bool isGerman =
            LanguageManager.Instance == null ||
            LanguageManager.Instance.CurrentLanguage ==
            LanguageManager.Language.German;

        if (itemNameText != null)
        {
            itemNameText.text = currentItem.itemName;
        }

        if (itemDescriptionText != null)
        {
            itemDescriptionText.text = isGerman
                ? currentItem.germanDescription
                : currentItem.englishDescription;
        }
    }

    public void CloseItemDetails()
    {
        if (itemDetailPanel != null)
        {
            itemDetailPanel.SetActive(false);
        }

        currentItem = null;

        FindPlayerIfNeeded();

        if (player != null)
        {
            player.UnlockMovement();
        }
    }
}
