using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("Item Information")]
    public string itemName;

    [Header("German")]
    [TextArea(2, 5)]
    public string germanDescription;

    [Header("English")]
    [TextArea(2, 5)]
    public string englishDescription;

    [Header("Icon")]
    public Sprite icon;
}
