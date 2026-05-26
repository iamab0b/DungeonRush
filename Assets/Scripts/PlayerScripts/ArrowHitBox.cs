using UnityEngine;
using UnityEngine.UIElements;

public class ArrowHitBox : MonoBehaviour
{
    Rigidbody rb;
    public float maxLaunchSpeed = 25f;
    public float minLaunchSpeed = 3f;
    public float damage = 50f;
    public float minDamage = 5f;
    public float stickTime = 2f;
    float currentDamage;
    bool hitEnemy = false;
    private PlayerVariables pv;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pv = PlayerVariables.instance;
    }
    void FixedUpdate()
    {
        if (hitEnemy) return;

        // makes arrow face the direction it's moving
        if (rb.linearVelocity != Vector3.zero)
        {
            transform.forward = rb.linearVelocity;
        }
    }
    //get the amount of damages and speed and such based on how much it has been charged when released by player
    public void launchArrow(float charge)
    {
        float chargeClamped = Mathf.Clamp(charge, 0f, 1f);
        float speed = minLaunchSpeed + (maxLaunchSpeed - minLaunchSpeed) * chargeClamped;
        rb.linearVelocity = transform.forward * speed;
        currentDamage = pv.getBowDamageMin() + (pv.getBowDamageMax() - pv.getBowDamageMin()) * chargeClamped;
    }

    //sticks the arrow to the object it hit and disables its physics
    void arrowStick(Transform thingHit, bool isEnemy)
    {
        hitEnemy = true;
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
        Collider collider = GetComponent<Collider>();
        collider.enabled = false;
        if (isEnemy)
        {
            transform.SetParent(thingHit, true);
        }
        else
        {
            while (thingHit.parent != null)
            {
                thingHit = thingHit.parent;
            }
            transform.SetParent(thingHit, true);
        }
        Destroy(gameObject, stickTime);
    }
    //handles collision with other objects and applies damage or triggers puzzle activators
    void OnTriggerEnter(Collider other)
    {
        if (hitEnemy) return;
        if (other.isTrigger) return;
        if (other.CompareTag("Player"))
        {
            return;
        }
        if (other.CompareTag("Zombie"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.takeDamage(currentDamage);
                ApplyKnockback kb = other.GetComponentInParent<ApplyKnockback>();
                if (kb != null)
                {
                    kb.knockback(transform.forward);
                }
            }
            arrowStick(other.transform, true);
        }
        else if (other.CompareTag("Tower"))
        {
            EnemyTowerController enemy = other.GetComponent<EnemyTowerController>();
            if (enemy != null)
            {
                enemy.takeDamage(currentDamage);
            }
            arrowStick(other.transform, true);
        }
        // puzzle activator stuff
        PuzzleActivator activator = other.GetComponentInParent<PuzzleActivator>();
        if (activator != null && activator.Activate(ActivationSource.Arrow))
        {
            arrowStick(other.transform, false);
            return;
        }
        arrowStick(other.transform, false);
    }
}