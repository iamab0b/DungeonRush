using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class AttackController : MonoBehaviour
{
    public Enemy myself;
    public Transform projectileSpawn;
    private AttackType attackType;
    private Collider parentBody;
    private Collider atkBody;
    private float speed;
    private float lifetime;
    private float size;
    private float spawnRange;
    private GameObject projectile;
    private projectileScript ps;
    private Vector2[] directions;

    void Start()
    {
        atkBody = GetComponent<Collider>();
        setValues();
    }
    //get values from the scriptable object to set up the attack
    private void setValues()
    {
        attackType = myself.attackType;
        speed = attackType.speed;
        lifetime = attackType.lifetime;
        size = attackType.size;
        directions = attackType.directions;
        projectile = attackType.projectile;
        spawnRange = attackType.spawnRange;
    }
    public void attackChange(AttackType newAttack)
    {
        attackType = newAttack;
        setValues();
    }
    //spawns the projectile and gives it direction, and then calls fire for it to be managed by the projectile script
    public void attack(float dmg, string target, Transform targetTransform)
    {
        Vector3 spawnPosition;
        if (projectileSpawn != null)
        {
            spawnPosition = projectileSpawn.position;
        }
        else
        {
            spawnPosition = transform.position + transform.forward * spawnRange;
        }
        Quaternion spawnRotation = transform.rotation;
        Vector3 direction = (targetTransform.position + Vector3.up * 1.5f - spawnPosition).normalized;
        spawnRotation = Quaternion.LookRotation(direction);
        for (int i = 0; i < directions.Length; i++)
        {
            GameObject proj = Instantiate(projectile);
            proj.transform.position = spawnPosition;
            proj.transform.rotation = spawnRotation * Quaternion.Euler(directions[i].x, directions[i].y, 0);
            proj.transform.parent = null;
            proj.GetComponent<projectileScript>().fire(speed, lifetime, dmg, target);
        }
    }

}
