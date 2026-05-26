using System.Collections.Generic;
using UnityEngine;

public class RoomLogic_Combat : MonoBehaviour, IRoomLogic
{
    RoomController controller;
    System.Action onComplete;

    public float spawnDuration;
    int remainingEnemies;

    EnemySpawner[] spawners;

    public void Begin(RoomController c, System.Action complete)
    {
        controller = c;
        onComplete = complete;

        RoomScriptableObject room = controller.room;

        spawnDuration = room.spawnDuration;
        remainingEnemies = room.enemyCount;

        // get the enemy spawners in the room
        spawners = GetComponentsInChildren<EnemySpawner>();

        // Distribute enemies evenly between spawners
        int spawnerCount = spawners.Length;
        int basePerSpawner = room.enemyCount / spawnerCount;
        int extra = room.enemyCount % spawnerCount;

        remainingEnemies = 0;

        for (int i = 0; i < spawnerCount; i++)
        {
            // extra for uneven amount of enemies
            int countForThisSpawner = basePerSpawner + (i < extra ? 1 : 0);

            if (countForThisSpawner <= 0)
                continue;

            spawners[i].Begin(this, countForThisSpawner);
            remainingEnemies += countForThisSpawner;
        }
    }
    // look at the pool and pick a random enemy
    public GameObject GetRandomEnemy()
    {
        List<GameObject> pool = controller.room.enemyPrefabs;
        int random = Random.Range(0, pool.Count);
        return pool[random];
    }
    // when enemy dies decrease and check for complete
    public void OnEnemyDeath()
    {
        remainingEnemies--;
        if (remainingEnemies <= 0)
        {
            onComplete?.Invoke();
        }
    }

    public void ApplyDifficulty(GameObject enemy)
    {
        int run = PlayerVariables.instance.currLevel - 1;
        // so it doesn't calculate level -1
        if (run <= 0)
            return;
        // scales enemy health and damage based on game level
        EnemyController controller = enemy.GetComponent<EnemyController>();
        Enemy ec = Instantiate(controller.myself);  
        ec.health *= (run/12f)+1;
        ec.atkDamage *= (run /14f) +1;
        controller.myself = ec;
    }
    // method to add extra enemy for other spawners like the Skeleton boss
    public void extraEnemy(EnemyController ec)
    {
        remainingEnemies++;
        ec.OnDeath += OnEnemyDeath;
    }



}
