using System.Runtime.Serialization;
using UnityEngine;

public class RoomCamera : MonoBehaviour
{

    [SerializeField] private Transform player;
    [SerializeField] private Vector2 roomSize = new Vector2(16f, 12f);
    [SerializeField] private Vector2 firstRoomCenter = Vector2.zero;

    private Vector2Int currentRoom;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentRoom = GetRoomIndex(player.position);
        SnapToRoom();
    }

    private void LateUpdate()
    {
        Vector2Int room = GetRoomIndex(player.position);
        if (room != currentRoom)
        {
            currentRoom = room;
            SnapToRoom();
        }
    }

    private Vector2Int GetRoomIndex(Vector2 position)
    {
        Vector2 local = position - firstRoomCenter;
        return new Vector2Int(Mathf.FloorToInt(local.x / roomSize.x + 0.5f), Mathf.FloorToInt(local.y / roomSize.y + 0.5f));
    }

    private void SnapToRoom()
    {
        Vector2 center = firstRoomCenter + new Vector2(currentRoom.x * roomSize.x, currentRoom.y * roomSize.y);
        transform.position = new Vector3(center.x, center.y, transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector2 center = firstRoomCenter + new Vector2(currentRoom.x * roomSize.x, currentRoom.y * roomSize.y);
        Gizmos.DrawWireCube(center, roomSize);
    }
}
