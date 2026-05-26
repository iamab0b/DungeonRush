using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public class AllyScript : MonoBehaviour
{
    private Rigidbody r;
    public Ally myself;
    public string allyTag = "";
    private float movementSpeed;
    private float atkDistance;
    //public float cooldownTimer = 3f;
    private AttackControllerAlly atkController;
    private float atkCooldown;
    private bool atkIsReady = true;

    public float health;
    private EnemyTowerController nearest = null;
    private EnemyTowerController strongest = null;
    private EnemyTowerController weakest = null;
    private EnemyTowerController myTarget = null;
    private float damage;
    private AudioSource damageSound;
    private AudioSource attackSound;
    public bool isSword;
    public bool isBow;
    public bool isMusket;
    public bool isGiant;
    public GameObject currentArm;
    public GameObject LeftLeg;
    public GameObject RightLeg;
    private int currTarget = 0;
public static List<AllyScript> allAllies = new List<AllyScript>();

//Add to global list of allies

//remove from the list if they die
void OnDestroy()
{
    allAllies.Remove(this);
}
    //change based on target type selected
    public void changeTargetType(int index)
    {
        if (index == 0) currTarget = 0;
        if (index == 1) currTarget = 1;
        if (index == 2) currTarget = 2;
    }
    //get stats from scriptable object
    void Start()
    {
        damageSound =gameObject.AddComponent<AudioSource>();
        damageSound.clip = myself.soundDamage;
        damageSound.volume = myself.volume;
        attackSound = gameObject.AddComponent<AudioSource>();
        attackSound.clip = myself.soundAttack;
        damageSound.volume = myself.volume;
        atkController = GetComponent<AttackControllerAlly>();
        atkCooldown = myself.atkCooldown;
        r = GetComponent<Rigidbody>();
        atkDistance = myself.atkRange;
        movementSpeed = myself.movementSpeed;
        damage = myself.atkDamage;
        health = myself.health;
        myTarget = nearest;
        allyTag = myself.name;
    }
    //attack the tower and do the correct animation and set the cooldown, also call attack controler to handle the attack
    private void attack(EnemyTowerController tower)
    {
            if (!attackSound.isPlaying)
            {
                attackSound.Play();
            }
        atkIsReady = false;
        atkController.attack(damage, "Tower");
        if (isSword) {
            StartCoroutine(swordAttack());
        } else if (isBow) {

        } else if (isMusket) {
            StartCoroutine(musketAttack());
        } else if (isGiant) {
            StartCoroutine(giantAttack());
        }
        StartCoroutine(CooldownTime());
    }
    public void takeDamage(float damage)
    {
            if (!damageSound.isPlaying)
            {
                damageSound.Play();
            }

        health -=damage;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    //dont set atkisready until the time for the cooldown is up
    IEnumerator CooldownTime()
    {
        float incrementer = 0;
        while (incrementer < atkCooldown)
        {
            incrementer += Time.deltaTime;
            yield return null;
        }
        atkIsReady = true;
    }


    void Update()
    {
        //set diff. options for attacks
        //EnemyTowerController 
        float nearestDist = Mathf.Infinity;
        float mostHealth = -Mathf.Infinity;
        float leastHealth = Mathf.Infinity;
        // Get the nearest tower from the list of towers
        foreach (var tower in EnemyTowerController.allTowers)
        {
            if (tower == null || tower.isdead() || !tower.towerActive) {
                continue;
            }
            float healthAmt = tower.totalHealth;
            float dist = Vector3.Distance(transform.position, new Vector3(tower.transform.position.x, 0, tower.transform.position.z));

            if (dist < nearestDist)
            {
                nearest = tower;
                nearestDist = dist;
            }
            if (healthAmt > mostHealth || (healthAmt == mostHealth && dist < Vector3.Distance(transform.position, new Vector3(strongest.transform.position.x,0,strongest.transform.position.z))) )
            {
                strongest = tower;
                mostHealth = healthAmt;
            }
            if (healthAmt < leastHealth || (healthAmt == mostHealth && dist < Vector3.Distance(transform.position, new Vector3(weakest.transform.position.x,0,weakest.transform.position.z))))
            {
                weakest = tower;
                leastHealth = healthAmt;
            }
        }

        if (nearest == null && strongest == null && weakest == null)
            return;

        if (currTarget == 0) myTarget = nearest;
        else if (currTarget == 1) myTarget = strongest;
        else myTarget = weakest;
        //Move toward the nearest tower if it is not null
        Vector3 targetPos = myTarget.transform.position;
        Vector3 targetDir = new Vector3(myTarget.transform.position.x, 0, myTarget.transform.position.z);

        if (nearestDist > atkDistance)
        {
            float angle = Mathf.Sin(Time.time * 6f) * 20f;
            LeftLeg.transform.localRotation = Quaternion.Euler(angle, 0, 0);
            RightLeg.transform.localRotation = Quaternion.Euler(-angle, 0, 0);
            Vector3 dir = (targetDir - transform.position).normalized;
            transform.position += dir.normalized * movementSpeed * Time.deltaTime;
            //r.MovePosition(transform.position + dir * movementSpeed);
            r.transform.LookAt(targetDir);
        }
        else
        {
            LeftLeg.transform.localRotation = Quaternion.Lerp(LeftLeg.transform.localRotation, Quaternion.identity, Time.deltaTime * 8f);
            RightLeg.transform.localRotation = Quaternion.Lerp(RightLeg.transform.localRotation, Quaternion.identity, Time.deltaTime * 8f);
            if (atkIsReady) {
                r.transform.LookAt(targetPos);
                attack(myTarget);
            }
        }
    }
    //animation for sword ally, using lerp to smoothly transition the arm movement in between the desired timeframe
    IEnumerator swordAttack()
    {
        float length = 0.5f;
        float currentTime = 0f;

        Quaternion endRotation = currentArm.transform.localRotation;
        Quaternion startRotation = endRotation * Quaternion.Euler(-60f, 0f, 0f);

        while (currentTime < length/2)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = (currentTime/(length/2));
            currentArm.transform.localRotation = Quaternion.Lerp(endRotation, startRotation, lerpProgrss);
            
            yield return null;
        }
        currentTime = 0f;
        while (currentTime < length/2)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = (currentTime/(length/2));
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);
            
            yield return null;
        }

        


        currentArm.transform.localRotation = endRotation;

        
        yield return null;
    }

    //animation for giant ally, using lerp to smoothly transition the arm movement in between the desired timeframe
    IEnumerator giantAttack()
    {
        float length = 1.5f;
        float currentTime = 0f;

        Quaternion endRotation = currentArm.transform.localRotation;
        Quaternion startRotation = endRotation * Quaternion.Euler(-80f, 0f, 0f);

        while (currentTime < length/2)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = currentTime/(length/2);
            currentArm.transform.localRotation = Quaternion.Lerp(endRotation, startRotation, lerpProgrss);
            
            yield return null;
        }
        currentTime = 0f;

        while (currentTime < length/2)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = currentTime/(length/2);
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);
            
            yield return null;
        }

        currentArm.transform.localRotation = endRotation;

        
        yield return null;
    }
        //animation for musket ally, using lerp to smoothly transition the arm movement in between the desired timeframe
    IEnumerator musketAttack()
    {
        float length = 2f;
        float currentTime = 0f;

        Quaternion endRotation = currentArm.transform.localRotation;
        Quaternion startRotation = endRotation * Quaternion.Euler(-10f, 0f, 0f);

        while (currentTime < length/4)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = currentTime/(length/4);
            currentArm.transform.localRotation = Quaternion.Lerp(endRotation, startRotation, lerpProgrss);
            
            yield return null;
        }
        currentTime = 0f;

        while (currentTime < (length*3)/4)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = currentTime/((length*3)/4);
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);
            
            yield return null;
        }

        currentArm.transform.localRotation = endRotation;

        
        yield return null;
    }
}
