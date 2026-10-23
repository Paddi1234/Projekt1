
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    [Header("Rooms")]
    public GameObject hauptraum;
    public GameObject nebenraumLinks;
    public GameObject nebenraumRechts;

    [Header("Player")]
    public Transform player;

    [Header("Start")]
    public Transform startPosition;

    private GameObject currentRoom;

    private void Start()
    {
        if (player == null || hauptraum == null)
        {
            Debug.LogError("RoomManager: Player oder Hauptraum fehlt!");
            return;
        }

        ChangeRoom(hauptraum, startPosition);
    }

    public void ChangeRoom(GameObject newRoom, Transform spawnPoint)
    {
        if (newRoom == null)
        {
            Debug.LogWarning("RoomManager: Zielraum fehlt!");
            return;
        }

        // Alle drei Räume deaktivieren
        hauptraum.SetActive(false);
        nebenraumLinks.SetActive(false);
        nebenraumRechts.SetActive(false);

        // Gewünschten Raum aktivieren
        newRoom.SetActive(true);
        currentRoom = newRoom;

        // Spieler an die gewünschte Position setzen
        if (player != null && spawnPoint != null)
        {
            player.position = spawnPoint.position;
        }

        Debug.Log("Aktueller Raum: " + currentRoom.name);
    }
}
