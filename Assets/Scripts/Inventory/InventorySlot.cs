using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [Header("UI")]
    public Image itemIcon;
    public Button button;

    [Header("Selection")]
    public GameObject selectionHighlight;

    private ItemData currentItem;

    private void Awake()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.AddListener(OnSlotClicked);
        }

        if (selectionHighlight != null)
        {
            selectionHighlight.SetActive(false);
        }
    }

    public void SetItem(ItemData item)
    {
        currentItem = item;

        if (item == null)
        {
            ClearSlot();
            return;
        }

        if (itemIcon != null)
        {
            itemIcon.gameObject.SetActive(true);
            itemIcon.sprite = item.icon;
        }
    }

    public void ClearSlot()
    {
        currentItem = null;

        if (itemIcon != null)
        {
            itemIcon.sprite = null;
            itemIcon.gameObject.SetActive(false);
        }

        SetSelected(false);
    }

    private void OnSlotClicked()
    {
        if (currentItem == null)
            return;

        // Item auswählen
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.SelectItem(currentItem);
        }

        // Item-Detailfenster öffnen
        if (ItemDetailUI.Instance != null)
        {
            ItemDetailUI.Instance.OpenItemDetails(currentItem);
        }
    }

    public void SetSelected(bool selected)
    {
        if (selectionHighlight != null)
        {
            selectionHighlight.SetActive(selected);
        }
    }

    public ItemData GetItem()
    {
        return currentItem;
    }
}