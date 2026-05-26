using UnityEngine;

public class ZombieScript : MonoBehaviour
{
    public GameObject player;
    public PlayerVariables pv;
    private Rigidbody r;
    private float attackTimer = 0f;
    public float attackCooldown = 1f;
    public float moveSpeed = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        r = GetComponent<Rigidbody>();
        player = GameObject.FindWithTag("Player");
        if (player != null)
            pv = player.GetComponent<PlayerVariables>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;
        Vector3 direction = (player.transform.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance > 1.1f)
        {
            Vector3 targetPos = transform.position + direction * moveSpeed * Time.deltaTime;
            r.MovePosition(targetPos);
        }
        else
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= attackCooldown)
            {
                if (pv != null)
                    pv.takeDamage(25);
                attackTimer = 0f;
            }
        }

    }
}
