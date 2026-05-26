using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "Scriptable Objects/Enemy")]
public class Enemy : ScriptableObject
{
    public new string name;
    public string description;
    public float atkDamage;
    public float atkCooldown;
    public float atkStartup;
    public float atkRange;
    public float detectRange;
    public float health;
    public float maxhealth;
    public float movementSpeed;
    public AttackType attackType; 
    public string target;
    public int value;
    public AudioClip soundAttack;
    public AudioClip soundDamage;
    public  float volume =.75f;
}
