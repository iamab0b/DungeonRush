using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class projectileScript : MonoBehaviour
{

    private Collider myBody;
    private Collider parentBody;
    private float damage;
    private string targetTag;
    private float speed;
    private bool ready = false;
    void Start()
    {
        myBody = GetComponent<Collider>();
        //parentBody = GetComponentInParent<Collider>();
    }

    void FixedUpdate()
    {
        // smooth movement of object
        if (ready)
        {
            transform.position += transform.forward * speed * Time.deltaTime;
        }
    }
    public void fire(float spd, float lifetime, float dmg, string target) 
    //when spawned apply forward to direction to itself
    {
        damage = dmg;
        speed = spd;
        targetTag = target;
        StartCoroutine(AttackLife(lifetime));
        ready = true;
    }
    //keeps the projectile alive for its lifetime then gets rid of it
    IEnumerator AttackLife(float lifetime)
    {
        float incrementer = 0;
        while (incrementer < lifetime)
        {
            incrementer += Time.deltaTime;
            yield return null;
        }
        Destroy(gameObject);
    }
    //this is handling when the projectile actually hits something, doing damagage to the cooresponding target
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(targetTag))
        {

            if (targetTag == "Player")
            {
                other.GetComponent<PlayerVariables>().takeDamage(damage);
            }
            else if(targetTag == "Ally")
            {
                other.GetComponent<AllyScript>().takeDamage(damage);
            }
            else if (targetTag == "Tower")
            {
                Debug.Log("Projectile hit tower");
                other.GetComponent<EnemyTowerController>().takeDamage(damage);
            }
            else
            {
                other.GetComponent<EnemyController>().takeDamage(damage);
            }
            ApplyKnockback kb = other.GetComponentInParent<ApplyKnockback>();
            if (kb != null)
            {
                kb.knockback(transform.forward);
            }
            Destroy(gameObject);
            
        } 
        else if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }





}
