using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory")]
    public int maxSlots = 8;

    public List<ItemData> items = new List<ItemData>();

    // Aktuell ausgewähltes Item
    private ItemData selectedItem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool AddItem(ItemData item)
    {
        if (item == null)
            return false;

        // Item bereits vorhanden?
        if (items.Contains(item))
        {
            Debug.Log("Item bereits im Inventar: " + item.itemName);
            return false;
        }

        // Inventar voll?
        if (items.Count >= maxSlots)
        {
            Debug.Log("Inventar ist voll!");
            return false;
        }

        items.Add(item);

        Debug.Log("Item erhalten: " + item.itemName);

        RefreshInventoryUI();

        return true;
    }

    public bool HasItem(ItemData item)
    {
        if (item == null)
            return false;

        return items.Contains(item);
    }

    public void RemoveItem(ItemData item)
    {
        if (item == null)
            return;

        if (items.Contains(item))
        {
            items.Remove(item);

            // Falls das entfernte Item gerade ausgewählt war
            if (selectedItem == item)
            {
                selectedItem = null;
            }

            RefreshInventoryUI();
        }
    }

    // =========================================================
    // ITEM AUSWÄHLEN
    // =========================================================

    public void SelectItem(ItemData item)
    {
        if (item == null)
            return;

        if (!items.Contains(item))
            return;

        // Wenn dasselbe Item nochmal angeklickt wird:
        // Auswahl aufheben
        if (selectedItem == item)
        {
            selectedItem = null;
        }
        else
        {
            selectedItem = item;
        }

        Debug.Log(
            selectedItem != null
            ? "Item ausgewählt: " + selectedItem.itemName
            : "Item-Auswahl aufgehoben."
        );

        RefreshInventoryUI();
    }

    public void DeselectItem()
    {
        selectedItem = null;

        RefreshInventoryUI();
    }

    public ItemData GetSelectedItem()
    {
        return selectedItem;
    }

    public bool HasSelectedItem()
    {
        return selectedItem != null;
    }

    private void RefreshInventoryUI()
    {
        if (InventoryUI.Instance != null)
        {
            InventoryUI.Instance.RefreshInventory();
        }
    }
}