
using UnityEngine;

public class RoomExitTrigger : MonoBehaviour
{
    [Header("Room Transition")]
    public RoomManager roomManager;
    public GameObject targetRoom;
    public Transform targetSpawnPoint;

    [Header("Door Lock")]
    public bool requiresPuzzle;
    public bool puzzleSolved;

    private bool playerInside;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;
        TryChangeRoom();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerInside = false;
    }

    public void TryChangeRoom()
    {
        if (!playerInside)
            return;

        if (requiresPuzzle && !puzzleSolved)
        {
            Debug.Log("Dieser Durchgang ist noch verschlossen!");
            return;
        }

        if (roomManager == null ||
            targetRoom == null ||
            targetSpawnPoint == null)
        {
            Debug.LogWarning("RoomExitTrigger: Referenzen fehlen!");
            return;
        }

        roomManager.ChangeRoom(targetRoom, targetSpawnPoint);
    }

    public void UnlockDoor()
    {
        puzzleSolved = true;
        Debug.Log("Der Durchgang ist jetzt freigeschaltet!");
    }
}
