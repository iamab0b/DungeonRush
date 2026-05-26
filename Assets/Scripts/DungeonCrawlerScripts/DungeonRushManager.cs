using UnityEngine;
using System.Collections.Generic;

// this script manages the overall dungeon flor and room and door spawns
public class DungeonRushManager : MonoBehaviour
{
    public Transform player;
    // root for rooms
    public Transform roomsRoot;

    // combat door prefab
    public GameObject doorPrefab;
    // special door prefabs for different room types
    public GameObject puzzleDoorPrefab;
    public GameObject rewardDoorPrefab;
    public GameObject miniBossDoorPrefab;
    public GameObject bossDoorPrefab;
    // exit door shown after boss
    public GameObject exitDoorPrefab;

    public RoomScriptableObject startRoom;
    public RoomScriptableObject bossRoom;
    public List<RoomScriptableObject> roomPool;
    private int currLevel;
    // how many rooms before boss appears
    public int roomsBeforeBoss = 4;
    // current room depth into the dungeon
    int depth = 0;
    GameObject currentRoomObject;
    RoomController currentRoomController;
    // doors spawned in the current room
    List<GameObject> spawnedDoors = new List<GameObject>();
    Rigidbody rb;
    AudioSource audioSource;
    public AudioClip roomCompleteClip;
    public AudioClip doorEnterClip;

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = 0.3f;
        audioSource.playOnAwake = false;
        // scale number of rooms based on player level
        currLevel = PlayerVariables.instance.getLevel();
        roomsBeforeBoss += currLevel -1;
        SpawnRoom(startRoom);
    }
    // called by doors to move to the next room
    public void GoToNextRoom(RoomScriptableObject next)
    {
        audioSource.PlayOneShot(doorEnterClip);
        depth++;
        SpawnRoom(next);
    }
    // destroys old room and creats new room
    void SpawnRoom(RoomScriptableObject room)
    {
        if (player == null && PlayerVariables.instance != null)
        {
            player = PlayerVariables.instance.transform;
        }
        // remove old room
        if (currentRoomObject != null)
        {
            Destroy(currentRoomObject);
        }
        // remove old doors
        for (int i = 0; i < spawnedDoors.Count; i++)
        {
            Destroy(spawnedDoors[i]);
        }
        spawnedDoors.Clear();
        // spawn new room
        currentRoomObject = Instantiate(room.roomPrefab, roomsRoot);
        currentRoomController = currentRoomObject.GetComponent<RoomController>();
        currentRoomController.room = room;
        // move player to room spawn point
        if (player != null)
        {
            // makes player face room spawn transformation
            player.SetPositionAndRotation(currentRoomController.playerSpawn.position, currentRoomController.playerSpawn.rotation);
            rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                // makes it so player stop momentum when in new room
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }
        // listen for room completion
        currentRoomController.OnRoomCompleted += OnRoomCompleted;
    }
    // called when the current room logic says the room is complete
    void OnRoomCompleted()
    {
        currentRoomController.OnRoomCompleted -= OnRoomCompleted;
        audioSource.PlayOneShot(roomCompleteClip);
        // if boss completes spawn exit door
        if (currentRoomController.room.type == RoomType.Boss)
        {
            SpawnExitDoor();
            return;
        }
        // at a certain depth will spawn bossdoor at bossdoor position
        if (depth >= roomsBeforeBoss)
        {
            SpawnBossDoor();
        }
        else
        {
            // gets 3 random rooms from pool to offer as choices
            List<RoomScriptableObject> offers = GetRandomRooms(3);
            SpawnDoorChoices(offers);
        }
    }
    // picks which door prefab to use based on room type
    GameObject GetDoorPrefabForRoom(RoomScriptableObject room)
    {
        switch (room.type)
        {
            case RoomType.Combat:
                return doorPrefab;

            case RoomType.Puzzle:
                return puzzleDoorPrefab != null ? puzzleDoorPrefab : doorPrefab;

            case RoomType.Reward:
                return rewardDoorPrefab != null ? rewardDoorPrefab : doorPrefab;

            case RoomType.MiniBoss:
                return miniBossDoorPrefab != null ? miniBossDoorPrefab : doorPrefab;

            case RoomType.Boss:
                return bossDoorPrefab != null ? bossDoorPrefab : doorPrefab;

            default:
                return doorPrefab;
        }
    }
    // spawns a single door that leads to the boss room at boss door position set in room controller
    void SpawnBossDoor()
    {
        Transform position = currentRoomController.bossDoorPositions;
        GameObject prefab = GetDoorPrefabForRoom(bossRoom);

        GameObject doorObject = Instantiate(prefab, position.position, position.rotation, roomsRoot);
        RoomDoor door = doorObject.GetComponent<RoomDoor>();
        if (door != null)
        {
            door.Begin(bossRoom);
        }
        spawnedDoors.Add(doorObject);
    }
    // spawns multiple doors that let the player choose the next room
    void SpawnDoorChoices(List<RoomScriptableObject> offers)
    {
        // just check to make sure we don't spawn more doors than positions for early bugs
        int count = offers.Count;
        if (count > currentRoomController.doorPositions.Length)
        {
            count = currentRoomController.doorPositions.Length;
        }
        // for each of the 3 random doors
        for (int i = 0; i < count; i++)
        {
            // gets door position from room controller
            Transform position = currentRoomController.doorPositions[i];
            RoomScriptableObject targetRoom = offers[i];
            // ge the door for that room type
            GameObject prefab = GetDoorPrefabForRoom(targetRoom);
            // spawn the door found
            GameObject doorObject = Instantiate(prefab, position.position, position.rotation, roomsRoot);
            RoomDoor door = doorObject.GetComponent<RoomDoor>();
            if (door != null)
            {
                // make the door to point to the target room
                door.Begin(targetRoom);
            }
            // keep track of spawned doors
            spawnedDoors.Add(doorObject);
        }
    }
    void SpawnExitDoor()
    {
        Transform pos;

        if (currentRoomController.bossDoorPositions != null)
        {
            pos = currentRoomController.bossDoorPositions;
        }
        else
        {
            pos = currentRoomController.transform;
        }

        if (exitDoorPrefab == null)
        {
            Debug.LogError("DungeonRushManager: exitDoorPrefab is not assigned.");
            return;
        }

        GameObject doorObject = Instantiate(exitDoorPrefab, pos.position, pos.rotation, roomsRoot);
        spawnedDoors.Add(doorObject);
    }
    // picks n random rooms from the pool
    List<RoomScriptableObject> GetRandomRooms(int n)
    {
        List<RoomScriptableObject> picks = new List<RoomScriptableObject>();
        for (int i = 0; i < n; i++)
        {
            int num = Random.Range(0, roomPool.Count);
            picks.Add(roomPool[num]);
        }
        // return the list of picked rooms
        return picks;
    }
}
