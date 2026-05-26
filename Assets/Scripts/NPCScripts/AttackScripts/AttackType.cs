using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "AttackType", menuName = "Scriptable Objects/AttackType")]
public class AttackType : ScriptableObject
{
    public new string name;
    public string description;
    public float speed;
    public float lifetime;
    public float size;
    public float spawnRange;


    public GameObject projectile;
    public Vector2[] directions;
    //scriptable object for attack types

}
