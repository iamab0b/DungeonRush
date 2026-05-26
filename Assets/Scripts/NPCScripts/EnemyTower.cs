using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyTower", menuName = "Scriptable Objects/EnemyTower")]
public class EnemyTower : ScriptableObject
{
    public new string name;
    public string description;
    public float atkDamage;
    public float atkCooldown;
    public float atkRange;
    public float detectRange;
    public float health;
    public float maxhealth;
    public AttackType attackType;
    public List<string> target;

    public AudioClip soundAttack;
    public AudioClip soundDamage;
    public float volume =.75f;
    //fields for scriptable objects

}