using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    [Header("References")]
    public Transform slotParent;
    public InventorySlot slotPrefab;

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

    private void Start()
    {
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        if (slotParent == null)
        {
            Debug.LogWarning(
                "InventoryUI: Slot Parent ist nicht zugewiesen!"
            );

            return;
        }

        if (slotPrefab == null)
        {
            Debug.LogWarning(
                "InventoryUI: Slot Prefab ist nicht zugewiesen!"
            );

            return;
        }

        // Alte Slots löschen
        foreach (Transform child in slotParent)
        {
            Destroy(child.gameObject);
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogWarning(
                "InventoryUI: Kein InventoryManager gefunden!"
            );

            return;
        }

        ItemData selectedItem =
            InventoryManager.Instance.GetSelectedItem();

        // Neue Slots erzeugen
        foreach (ItemData item in InventoryManager.Instance.items)
        {
            InventorySlot newSlot = Instantiate(
                slotPrefab,
                slotParent
            );

            newSlot.SetItem(item);

            // Auswahl anzeigen
            if (item == selectedItem)
            {
                newSlot.SetSelected(true);
            }
            else
            {
                newSlot.SetSelected(false);
            }
        }
    }
}