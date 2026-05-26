using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine;

public class AttackTowerController : MonoBehaviour
{
    public EnemyTower myself;  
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

    //get the components from the sciptable object to set values
    void Start()
    {
        atkBody = GetComponent<Collider>();
        attackType = myself.attackType;
        speed = attackType.speed;
        lifetime = attackType.lifetime;
        size = attackType.size;
        directions = attackType.directions;
        projectile = attackType.projectile;
        spawnRange = attackType.spawnRange;

            
            
    }
    

   
public void attack(float dmg, GameObject targetObject)
{
    if (targetObject == null || projectile == null) return;

    // Spawn at center of the tower and top
    Vector3 spawnPos = atkBody.bounds.center; 
    spawnPos.y = atkBody.bounds.size.y;

    for (int i = 0; i < directions.Length; i++)
    {
        GameObject proj = Instantiate(projectile, spawnPos, Quaternion.identity);
        // Point projectile toward the target
        Vector3 direction = (targetObject.transform.position - spawnPos).normalized;
        proj.transform.rotation = Quaternion.LookRotation(direction);
        proj.transform.Rotate(directions[i].x, directions[i].y, 0, Space.Self);

        // Fire the projectile
        var ps = proj.GetComponent<projectileScript>();
        if (ps != null)
        ps.fire(speed, lifetime, dmg, targetObject.tag);
    }
}
}


