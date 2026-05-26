using UnityEngine;
using System;
// controls a single room and picks the room logic of room
public class RoomController : MonoBehaviour
{
    // data that defines this room
    public RoomScriptableObject room;
    public Transform playerSpawn;
    public Transform[] doorPositions;
    public Transform bossDoorPositions;

    // event fired when room is finished
    public event Action OnRoomCompleted;

    // the logic that runs the room
    IRoomLogic logic;

    void Start()
    {
        // pick room logic based on room type, reward uses combat because it spawns the crate which is actually an enemy, same for the other types
        if (room.type == RoomType.Combat || room.type == RoomType.Boss || room.type == RoomType.MiniBoss || room.type == RoomType.Reward)
        {
            logic = gameObject.AddComponent<RoomLogic_Combat>();
        }
        else if (room.type == RoomType.Spawn)
        {
            logic = gameObject.AddComponent<RoomLogic_Spawn>();
        }
        else if (room.type == RoomType.Puzzle)
        {
            logic = gameObject.AddComponent<RoomLogic_Puzzle>();
        }
        else
        {
            // just in case
            CompleteRoom();
            return;
        }
        // start the room logic with the required Begin method because its an interface all logics will have this method
        logic.Begin(this, CompleteRoom);
    }
    // called by room logic when the room is done
    public void CompleteRoom()
    {
        OnRoomCompleted?.Invoke();
    }
}
