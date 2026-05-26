using UnityEngine;
using System;
using System.Collections.Generic;

public class PlayerVariables : MonoBehaviour
{
    public static PlayerVariables instance { get; private set; }

    //stats
    private float health = 100;
    private float maxhealth = 100;
    private int balance = 100;
    public int currLevel = 1;
    private int swordDamage = 60;
    private int bowDamageMin = 10;
    private int bowDamageMax = 50;
    private int staffDamage = 40;

    private int currAlly = 0;
    private int currTarget = 0;
    public AudioClip music;
    private AudioSource musicController;

    // your event-based death system
    public event Action OnDeath;

    // ally list support
    private static List<GameObject> allylist = new List<GameObject>();

    public enum Weapon { sword, bow_n_arrow, magic, horn };
    public Weapon currentWeapon = Weapon.sword;

    public bool keptPlaying = true;

    //Essentially just a large singleton that stays on the player to keep track of variables across scenes
    // as well as the current level and for which weapon should be displayed.

    //various getters and setters for player variables

    public AudioClip damageSound;
    private AudioSource sound;
    void Start()
    {
        musicController = gameObject.AddComponent<AudioSource>();
        musicController.clip = music;
        musicController.volume =.5f;
        musicController.Play();
        sound = gameObject.AddComponent<AudioSource>();
        sound.clip = damageSound;
    }

    public void changeWeapon(int weapon)
    {
        if (weapon == 1)
        {
            currentWeapon = Weapon.sword;
        }
        else if (weapon == 2)
        {
            currentWeapon = Weapon.bow_n_arrow;
        }
        else if (weapon == 3)
        {
            currentWeapon = Weapon.magic;
        }
        else if (weapon == 4)
        {
            currentWeapon = Weapon.horn;
        }
    }

    public void setPlay()
    {
        keptPlaying =false;
    }
    public Weapon getWeapon()
    {
        return currentWeapon;
    }

    void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void addAlly(GameObject ally)
    {
        Debug.Log("Adding ally: ");
        allylist.Add(ally);
    }

    public List<GameObject> getAllies()
    {
        return allylist;
    }

    public void removeAlly(GameObject ally)
    {
        allylist.Remove(ally);
    }

    public void takeDamage(float amount)
    {
        if (!sound.isPlaying)
        {
            sound.Play();
        }
        else
        {
            sound.Stop();
        }

        health -= amount;
        Debug.Log(amount + " damage taken, current health = " + health);
        if (health <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    public int getBalance()
    {
        return balance;
    }

    public float gethealth()
    {
        return health;
    }

    public float getmaxhealth()
    {
        return maxhealth;
    }

    public int getLevel()
    {
        return currLevel;
    }

    public void addBalance(int amt)
    {
        balance += amt;
    }

    public void deductBalance(int amt)
    {
        balance -= amt;
    }

    public void changeHealth(float amt) {
        health = health + amt;
        maxhealth = maxhealth + amt;
    }

    public void heal(float amt) {
        health = Math.Min(health + amt, maxhealth);
    }

    public void changeBowDamage(int amt) {
        bowDamageMin = bowDamageMin + amt;
        bowDamageMax = bowDamageMax + amt;
    }

    public void changeSwordDamage(int amt) {
        swordDamage = swordDamage + amt;
    }

    public void changeStaffDamage(int amt) {
        staffDamage = staffDamage + amt;
    }

    public int getSwordDamage()
    {
        return swordDamage;
    }    

    public int getBowDamageMin()
    {
        return bowDamageMin;
    }

    public int getBowDamageMax()
    {
        return bowDamageMax;
    }

    public int getStaffDamage()
    {
        return staffDamage;
    }

    public void ResetPlayer()
    {
        health = maxhealth;
        balance = 100;
        currLevel = 1;
    }

    public void setHealth(float newHealth)
    {
        health = newHealth;
    }

    public void setAlly(int val)
    {
        currAlly = val;
    }

    public string getAlly()
    {
        if (currAlly == 0) return "Swordsman";
        if (currAlly == 1) return "Archer";
        if (currAlly == 2) return "Giant";
        if (currAlly == 3) return "Musketeer";
        return "";
    }
    public void setTarget(int val)
    {
        currTarget = val;
    }
    public string getTarget()
    {
        if (currTarget == 0) return "Nearest";
        if (currTarget == 1) return "Strongest";
        if (currTarget == 2) return "Weakest";
        return "";
    }
}
