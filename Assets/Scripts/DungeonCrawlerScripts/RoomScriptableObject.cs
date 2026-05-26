using System.Collections.Generic;
using UnityEngine;

public enum RoomType
{
    Combat, Puzzle, Reward, MiniBoss, Boss, Spawn
}

[CreateAssetMenu(menuName = "Dungeon/Room")]
public class RoomScriptableObject : ScriptableObject
{
    public string roomName;
    public RoomType type;
    // prefab for the actual room layout
    public GameObject roomPrefab;
    // enemies that can spawn in this room this stuff is for combat rooms
    public List<GameObject> enemyPrefabs;
    public int enemyCount = 5;
    public float spawnDuration = 8f;
    // puzzle stuff only for puzzle rooms. maxTimer is starting time mintimer
    // is lowest time reduceperrun is how much less time you get each time you complete the puzzle
    public float maxTimer = 60f;
    public float minTimer = 30f;
    public float reducePerRun = 10f;
    // tracks how many times the puzzle has been completed in this run
    public int puzzleCompletions = 0;
}
