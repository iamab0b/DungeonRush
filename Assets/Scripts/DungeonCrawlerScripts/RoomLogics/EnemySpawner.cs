using UnityEngine;
using System.Collections;
using UnityEngine.Assertions.Must;

public class EnemySpawner : MonoBehaviour
{
    public float spawnRadius = 2f;

    RoomLogic_Combat roomLogic;
    int enemiesToSpawn;

    public void Begin(RoomLogic_Combat logic, int count)
    {
        roomLogic = logic;
        int levelinc = Mathf.Abs(PlayerVariables.instance.getLevel() /3);
        if(levelinc >= 7)
        {
            levelinc = 7;
        }
        enemiesToSpawn = count +levelinc;

        float interval = roomLogic.spawnDuration / Mathf.Max(1, enemiesToSpawn);
        StartCoroutine(SpawnRoutine(interval));
    }

    IEnumerator SpawnRoutine(float interval)
    {
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            yield return new WaitForSeconds(interval);

            GameObject prefab = roomLogic.GetRandomEnemy();

            Vector3 position = transform.position + Random.insideUnitSphere * spawnRadius;
            position.y = transform.position.y;

            GameObject enemy = Instantiate(prefab, position, Quaternion.identity);
            roomLogic.ApplyDifficulty(enemy);
            enemy.GetComponent<EnemyController>().OnDeath += roomLogic.OnEnemyDeath;
        }
    }
}
