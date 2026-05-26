using System.Drawing;
using UnityEngine;

public class AttackControllerAlly : MonoBehaviour
{
    public Ally myself;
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
    //same script as the AttackController but for allies instead of enemies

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
public void attack(float dmg, string target)
{
    Vector3 spawnPos = atkBody.bounds.center; 
    spawnPos.y = atkBody.bounds.max.y - .2f;
    
    for (int i = 0; i < directions.Length; i++)
    {
        GameObject proj = Instantiate(projectile, spawnPos, Quaternion.identity);
        proj.transform.parent = gameObject.transform;
        proj.transform.position = spawnPos + transform.forward * spawnRange;  
        proj.transform.localRotation = Quaternion.Euler(new Vector3(directions[i].x, directions[i].y, 0));
        proj.transform.parent = null;
        proj.GetComponent<projectileScript>().fire(speed, lifetime, dmg, target);
    }
}

}

