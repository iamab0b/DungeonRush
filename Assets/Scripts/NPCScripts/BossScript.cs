using UnityEngine;
using System.Collections;

public class BossScript : MonoBehaviour
{
    public EnemyController enemy;

    public float damageMultiplier = 1.5f;
    public float cooldownMultiplier = 0.7f;
    public float startupMultiplier = 0.7f;
    public float speedMultiplier = 1.4f;
    public float rangeMultiplier = 0.7f;

    public GameObject supportEnemy;
    public float spawnInterval = 10f;
    public float spawnOffset = 2f;

    public GameObject phase2Visual;
    public AudioClip phase2Sound;
    AudioSource audioSource;

    bool phase2 = false;
    float maxHP;

    void Start()
    {
        enemy = GetComponent<EnemyController>();
        maxHP = enemy.gethealth();
        audioSource = GetComponent<AudioSource>();
        phase2Visual.SetActive(false);
    }

    void Update()
    {
        if (!phase2 && enemy.gethealth() <= maxHP * 0.5f)
        {
            EnterPhase2();
        }
    }
    //changes boss stats and starts spawning support enemies once phase 2 is entered
    void EnterPhase2()
    {
        phase2 = true;
        enemy.setDamage(enemy.getDamage() * damageMultiplier);
        enemy.setCooldown(enemy.getCooldown() * cooldownMultiplier);
        enemy.setStartup(enemy.getStartup() * startupMultiplier);
        enemy.setSpeed(enemy.getSpeed() * speedMultiplier);
        enemy.setRange(enemy.getRange() * rangeMultiplier);
        phase2Visual.SetActive(true);
        audioSource.PlayOneShot(phase2Sound);
        StartCoroutine(SpawnSkeletonWaves());
        Debug.Log("BOSS PHASE 2 ACTIVATED");
    }
    //spawns support enemies on either side of the boss at set intervals after the phase changes
    IEnumerator SpawnSkeletonWaves()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);

            Vector3 rightPosition = transform.position + new Vector3(spawnOffset, 0, 0);
            Instantiate(supportEnemy, rightPosition, Quaternion.identity);

            Vector3 leftPosition = transform.position + new Vector3(-spawnOffset, 0, 0);
            Instantiate(supportEnemy, leftPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnInterval - 1f);
        }
    }
}
