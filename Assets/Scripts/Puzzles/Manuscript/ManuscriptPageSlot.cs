
using UnityEngine;

public class ManuscriptPageSlot : MonoBehaviour
{
    [Header("Slot")]
    public int slotIndex;

    [HideInInspector]
    public ManuscriptPageDrag currentPage;
}
