using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    public Enemy myself;
    public Transform projectileSpawn;
    private string target;

    private Collider myBody;
    private AttackType atkType;
    private AttackController atkController;
    private float atkDamage;
    private float atkRange;
    private float detectRange;
    private float VERTICAL_DETECTION = 20f;
    private float NEARBY_DETECTION = 5F;
    private float SIGHT_RANGE = 15f;
    private float atkCooldown;
    private bool atkIsReady = true;
    private bool isAttacking = false;
    private float atkStartup;
    private bool firstAttackDone = false;
    private float speed;
    private float health;
    public event Action OnDeath;
    private GameObject enemyObject;
    public bool canAttack = true;
    private Scene currScene;
    private AudioSource damageSound;
    private AudioSource attackSound;
    private PlayerVariables pv;
    //gets most of its stats from the sciptable object that it is
    void Start()
    {
        attackSound = gameObject.AddComponent<AudioSource>();
        attackSound.clip = myself.soundAttack;
        attackSound.volume = myself.volume;
        damageSound = gameObject.AddComponent<AudioSource>();
        damageSound.clip = myself.soundDamage;
        damageSound.volume = myself.volume;
        myBody = GetComponent<Collider>();
        atkController = GetComponent<AttackController>();
        setValues();
        atkType = myself.attackType;
        BoxCollider coll1 = gameObject.AddComponent<BoxCollider>();
        coll1.isTrigger = true;
        coll1.size = new Vector3(NEARBY_DETECTION, VERTICAL_DETECTION, NEARBY_DETECTION);
        coll1.center = Vector3.zero;
        BoxCollider coll2 = gameObject.AddComponent<BoxCollider>();
        coll2.isTrigger = true;
        coll2.size = new Vector3(SIGHT_RANGE, VERTICAL_DETECTION, detectRange);
        coll2.center = Vector3.zero;
        OnDeath += deathValue;
    }
    //if it can attack, then attack
    void Update()
    {
        if (enemyObject != null && canAttack)
        {
            attackTarget();
        }
    }
    //get values from the scriptable object to set up the enemy
    private void setValues()
    {
        atkDamage = myself.atkDamage;
        atkRange = myself.atkRange;
        detectRange = myself.detectRange;
        atkCooldown = myself.atkCooldown;
        atkStartup = myself.atkStartup;
        health = myself.health;
        speed = myself.movementSpeed;
        target = myself.target;
    }

    //handles taking damage and playing the damage sound
    public void takeDamage(float dmg)
    {
        if (!damageSound.isPlaying)
        {
            damageSound.Play();
        }
        health -= dmg;
        if (health < 0)
        {
            pv = PlayerVariables.instance;
            pv.heal(pv.getmaxhealth()/5);
            OnDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    //handles the attack cooldown and startup time
    IEnumerator CooldownTime()
    {
        isAttacking = true;
        atkIsReady = false;
        float incrementer = 0f;
        if (!firstAttackDone)
        {
            while (incrementer < atkStartup)
            {
                incrementer += Time.deltaTime;
                yield return null;
            }
        }
        if (!attackSound.isPlaying)
        {
            attackSound.Play();
        }
        else
        {

            attackSound.Stop();
        }
        atkController.attack(atkDamage, target, enemyObject.transform);
        firstAttackDone = true;
        isAttacking = false;
        incrementer = 0f;
        while (incrementer < atkCooldown)
        {
            incrementer += Time.deltaTime;
            yield return null;
        }
        atkIsReady = true;
    }
    //handles attacking the target if in range, basically moves towards the
    //  target if outside of its range, and if within then attack
    public void attackTarget()
    {
        float dist = Vector3.Distance(transform.position, enemyObject.transform.position);
        Vector3 direction = enemyObject.transform.position - transform.position;
        direction.y = 0f;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
        projectileSpawn.LookAt(enemyObject.transform.position, Vector3.up);
        if (isAttacking)
        {
            return;
        }
        if (dist > atkRange)
        {
            firstAttackDone = false;
            gameObject.transform.position += direction.normalized * speed * Time.deltaTime;
            return;
        }
        else
        {
            if (!atkIsReady)
            {
                return;
            }
            StartCoroutine(CooldownTime());
        }

    }
    
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(target))
        {
            if (enemyObject == null)
            {
                enemyObject = other.gameObject;
            }
            else
            {
                float currDist = Vector3.Distance(gameObject.transform.position, enemyObject.transform.position);
                float newDist = Vector3.Distance(gameObject.transform.position, other.gameObject.transform.position);
                if (newDist < currDist) enemyObject = other.gameObject;
            }


        }
    }

    //handles giving the player money on death
    private void deathValue()
    {
        if (enemyObject.CompareTag("Player"))
        {
            PlayerVariables playerVariables = enemyObject.GetComponent<PlayerVariables>();
            int baseValue = myself.value;
            float valueMult = 1f + Mathf.Max(0, playerVariables.currLevel - 1) * 0.2f;
            int payout = (int)(baseValue * valueMult);

            playerVariables.addBalance(payout);
            Debug.Log("Player balance increased by " + myself.value);
        }
    }
    //getter and setter functions for the enemy stats
    public float getDamage()
    {
        return atkDamage;
    }

    public void setHealth(float newHealth)
    {
        health = newHealth;
    }

    public void setDamage(float value)
    {
        atkDamage = value;
    }

    public float getCooldown()
    {
        return atkCooldown;
    }

    public void setCooldown(float value)
    {
        atkCooldown = value;
    }

    public float getStartup()
    {
        return atkStartup;
    }

    public void setStartup(float value)
    {
        atkStartup = value;
    }

    public float getSpeed()
    {
        return speed;
    }

    public float gethealth()
    {
        return health;
    }

    public void setSpeed(float value)
    {
        speed = value;
    }

    public float getRange()
    {
        return atkRange;
    }

    public void setRange(float value)
    {
        atkRange = value;
    }
}
