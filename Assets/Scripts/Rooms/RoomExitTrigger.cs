

using UnityEngine;

public class RoomExitTrigger : MonoBehaviour
{
    [Header("Room Transition")]
    public RoomManager roomManager;
    public GameObject targetRoom;
    public Transform targetSpawnPoint;

    [Header("Door Lock")]
    public bool requiresPuzzle = true;
    public bool puzzleSolved = false;

    [Tooltip("Eindeutige ID des Rätsels, das diese Tür öffnet.")]
    public string requiredPuzzleId;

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
            Debug.Log("Dieser Durchgang ist noch verschlossen: "
                      + gameObject.name);
            return;
        }

        if (roomManager == null ||
            targetRoom == null ||
            targetSpawnPoint == null)
        {
            Debug.LogWarning(
                "RoomExitTrigger: Referenzen fehlen bei "
                + gameObject.name);
            return;
        }

        roomManager.ChangeRoom(targetRoom, targetSpawnPoint);
    }

    public void UnlockDoor(string solvedPuzzleId)
    {
        if (!requiresPuzzle)
            return;

        if (string.IsNullOrWhiteSpace(requiredPuzzleId))
        {
            Debug.LogWarning(
                "Keine Rätsel-ID für Tür " + gameObject.name
                + " eingetragen!");
            return;
        }

        if (solvedPuzzleId != requiredPuzzleId)
            return;

        puzzleSolved = true;

        Debug.Log(
            "Tür " + gameObject.name
            + " wurde durch Rätsel " + solvedPuzzleId
            + " freigeschaltet!");

        TryChangeRoom();
    }
}
