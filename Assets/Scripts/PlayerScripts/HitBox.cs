using UnityEngine;

public class HitBox : MonoBehaviour
{
    public float lifespan = 0.1f;
    public float damage = 1000f;
    bool didHit = false;
    private PlayerVariables pv;

    void Start()
    {
        Destroy(gameObject, lifespan);
        pv = PlayerVariables.instance;
    }

    void OnTriggerEnter(Collider other)
    {
        if (didHit) return;

        if (other.isTrigger) return;
        
        if (other.CompareTag("Zombie"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();
            didHit = true;
            Destroy(gameObject);
            enemy.takeDamage(pv.getSwordDamage());
            ApplyKnockback kb = other.GetComponentInParent<ApplyKnockback>();
            if (kb != null)
            {
                kb.knockback(transform.forward);
            }
        }
        else if (other.CompareTag("Tower"))
        {
            EnemyTowerController enemy = other.GetComponent<EnemyTowerController>();
            didHit = true;
            Destroy(gameObject);
            enemy.takeDamage(pv.getSwordDamage());
        }
        // puzzle activator stuff
        PuzzleActivator activator = other.GetComponentInParent<PuzzleActivator>();
        if (activator != null && activator.Activate(ActivationSource.Sword))
        {
            didHit = true;
            Destroy(gameObject);
        }
    }
}
