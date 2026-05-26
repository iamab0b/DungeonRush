using UnityEngine;

public class ApplyKnockback : MonoBehaviour
{
    public Rigidbody rb;
    public float backwardsKnockback = 4f;
    public float upKnockback = 6f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    //when called provides knockback force to the rigidbody in the opposite direction of the projectile that hit the object
    public void knockback(Vector3 projectileDirection)
    {
        Vector3 direction = projectileDirection.normalized;
        direction.y = 0f;
        Vector3 force = direction * backwardsKnockback + Vector3.up * upKnockback;
        rb.AddForce(force, ForceMode.Impulse);
    }

    //when called provides knockback force to the rigidbody in the opposite direction of the projectile that hit the object but without any vertical force
    public void knockbackNoYForce(Vector3 projectileDirection)
    {
        Vector3 direction = projectileDirection.normalized;
        direction.y = 0f;
        Vector3 force = direction * (backwardsKnockback * 0.25f);
        rb.AddForce(force, ForceMode.Impulse);
    }
}
