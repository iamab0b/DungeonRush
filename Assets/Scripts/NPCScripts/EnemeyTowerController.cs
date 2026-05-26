using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTowerController : MonoBehaviour
{
    public static List<EnemyTowerController> allTowers = new List<EnemyTowerController>();

    public EnemyTower myself;                    // Tower stats
    private AttackTowerController atkController; // Attack logic
    private float atkDamage;
    private float atkRange;
    private float detectRange;
    private float atkCooldown;
    private bool atkIsReady = true;
    public float totalHealth;
    public float health;
    public event Action OnDeath;
    public bool towerActive = false;
    private GameObject enemyObject;                // Current target
    private List<string> targetTags;             // Multiple tags to attack
    private float speed;

    private AudioSource damageSound;
    private AudioSource attackSound;


//Update global list of towers
    void Awake()
    {
        allTowers.Add(this);
    }

    void OnDestroy()
    {
        allTowers.Remove(this);
    }

    void Start()
    {
        damageSound =gameObject.AddComponent<AudioSource>();
        damageSound.volume = myself.volume;
        damageSound.clip = myself.soundDamage;

        attackSound = gameObject.AddComponent<AudioSource>();
        attackSound.volume = myself.volume;
        attackSound.clip = myself.soundAttack;

        atkController = GetComponent<AttackTowerController>();

        atkDamage = myself.atkDamage;
        atkRange = myself.atkRange;
        detectRange = myself.detectRange;
        atkCooldown = myself.atkCooldown;
        totalHealth = myself.health;
        health = myself.health;

        // Initialize target tags from the ScriptableObject
        targetTags = new List<string>(myself.target); // assume this is string[]
    }

    void Update()
    {
        // Find nearest valid target each frame
        enemyObject = FindNearestTarget();

        if (enemyObject != null && towerActive) {
            AttackTarget();
        }
    }

    public void takeDamage(float dmg)
    {
        if (!damageSound.isPlaying)
        {
            damageSound.Play();
        }
        health -= dmg;
        if (health <= 0)
        {
            OnDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    public bool isdead()
    {
        return health <= 0;
    }

private GameObject FindNearestTarget()
{
    GameObject nearest = null;
    float nearestDist = Mathf.Infinity;

    // Loop through each tag your tower can attack
    foreach (string tag in targetTags)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (GameObject obj in objs)
        {
            if (obj == null) continue;
            float dist = Vector3.Distance(transform.position, obj.transform.position);

            if (dist < nearestDist && dist <= detectRange) // <- here detectRange is used
            {
                nearest = obj;
                nearestDist = dist;
            }
        }
    }

    return nearest;
}


    private void AttackTarget()
    {
        if (enemyObject == null) return;
        float dist = Vector3.Distance(transform.position, enemyObject.transform.position);
        Vector3 direction = (enemyObject.transform.position - transform.position).normalized;

        if (dist <= atkRange)
        {
            // Move toward the target
           if (atkIsReady) FireAttack();
        }
    
    }

    private void FireAttack()
    {
        atkIsReady = false;
        if (!attackSound.isPlaying)
            {
                attackSound.Play();
            }
        atkController.attack(atkDamage, enemyObject); // pass the actual tag of the current target
        StartCoroutine(Cooldown());
    }

    private IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(atkCooldown);
        atkIsReady = true;
    }
}
