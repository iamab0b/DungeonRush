using UnityEngine;

[CreateAssetMenu(fileName = "Ally", menuName = "Scriptable Objects/Ally")]
public class Ally : ScriptableObject
{
    public new string name;
    public string description;
    public float atkDamage;
    public float atkCooldown;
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
    public float volume =.75f;

}
//fields for scriptable objects