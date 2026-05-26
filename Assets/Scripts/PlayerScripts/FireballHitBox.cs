using UnityEngine;

public class FireballHitBox : MonoBehaviour
{
    public float speed = 10f;
    public float lifespan = 3f;
    public float damage = 40f;
    public float explosionScale = 8f;
    public float explosionDamage = 0.5f;
    public float fireballSize = 0.25f;
    private bool hasExploded = false;
    private bool hitEnemy = false;


    private PlayerVariables pv;

    void Start()
    {
        pv = PlayerVariables.instance;
        Invoke(nameof(Explode), lifespan);
    }

    void Update()
    {
        if (!hasExploded)
            transform.position += transform.forward * speed * Time.deltaTime;
    }


    void OnTriggerEnter(Collider other)
    {
        if (hasExploded) return;
        if (other.isTrigger) return;

        
        if (other.CompareTag("Zombie"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            hitEnemy = true;
            enemy.takeDamage(pv.getStaffDamage());
        }
        else if (other.CompareTag("Player"))
        {
            pv.takeDamage(pv.getStaffDamage());
            hitEnemy = true;
        }
        else if (other.CompareTag("Ally"))
        {
            AllyScript ally = other.GetComponent<AllyScript>();
            ally.takeDamage(pv.getStaffDamage());
            hitEnemy = true;
        }

        // puzzle activator stuff
        PuzzleActivator activator = other.GetComponentInParent<PuzzleActivator>();
        if (activator != null)
        {
            activator.Activate(ActivationSource.Fireball);
            hitEnemy = true;
        }
        if (!other.CompareTag("Tower")) Explode();
    }

    void Explode()
    {
        if (hasExploded) return;
        hasExploded = true;

        Vector3 currentScale = transform.localScale;
        transform.localScale = currentScale * explosionScale;
        DoExplosionDamage();
        Destroy(gameObject, 0.05f);
    }

    void DoExplosionDamage()
    {
        float explosionRadius = fireballSize * explosionScale;
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider hit in hits)
        {
            if (hit.isTrigger) continue;

            AllyScript ally = hit.GetComponent<AllyScript>();
            EnemyController enemy = hit.GetComponent<EnemyController>();
            if (enemy == null && ally == null)
                enemy = hit.GetComponentInParent<EnemyController>();
                ally = hit.GetComponentInParent<AllyScript>();

            if (enemy != null || ally != null)
            {
                if (enemy != null) enemy.takeDamage(pv.getStaffDamage() * explosionDamage);
                else ally.takeDamage(pv.getStaffDamage() * explosionDamage);
                ApplyKnockback kb = hit.GetComponentInParent<ApplyKnockback>();
                if (kb != null)
                {
                    Vector3 explosionDirection = (hit.transform.position - transform.position);
                    kb.knockback(explosionDirection);
                }
            }
            // puzzle activator stuff
            PuzzleActivator activator = hit.GetComponentInParent<PuzzleActivator>();
            if (activator != null)
            {
                activator.Activate(ActivationSource.Fireball);
            }
        }
    }
}