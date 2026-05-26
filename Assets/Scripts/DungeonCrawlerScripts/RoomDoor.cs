using UnityEngine;
// door that leads to another dungeon room
public class RoomDoor : MonoBehaviour
{
    // which room this door will go into
    public RoomScriptableObject nextRoom;
    // called by manager when spawning doors
    public void Begin(RoomScriptableObject target)
    {
        nextRoom = target;
    }

    void OnTriggerEnter(Collider other)
    {
        // only do to player walking into the door
        if (other.CompareTag("Player"))
        {
            FindFirstObjectByType<DungeonRushManager>().GoToNextRoom(nextRoom);
        }
    }
}
