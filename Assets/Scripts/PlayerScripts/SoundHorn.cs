using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoundHorn : MonoBehaviour
{
    private bool runningHorn = false;
    private int currTarget = 0; //0 is nearest, 1 is strongest, 2 is weakest
    private int currAlly = 0;
    private PlayerVariables pv;
    private GameObject[] allyList;
    void Start()
    {
        pv = PlayerVariables.instance;
    }

    public float getHornPitch()
    {
        if (currAlly == 0)
        {
            return 0.85f;
        }
        else if (currAlly == 1)
        {
            return 1f;
        }
        else if (currAlly == 2)
        {
            return 1.2f;
        }
        else if (currAlly == 3)
        {
            return 1.3f;
        }
        return 0;
    }

    void Update()
    {
        if (!runningHorn) 
        {
            if (Keyboard.current.qKey.isPressed && pv.currentWeapon == PlayerVariables.Weapon.horn)
            {
                runningHorn = true;
                currAlly += 1;
                if (currAlly >= 4) currAlly = 0;
                pv.setAlly(currAlly);
                print("Current: " + currAlly + " - " + currTarget);
                StartCoroutine(HornCooldown());
            }
            else if (Keyboard.current.eKey.isPressed && pv.currentWeapon == PlayerVariables.Weapon.horn)
            {
                runningHorn = true;
                currTarget += 1;
                if (currTarget >= 3) currTarget = 0;
                pv.setTarget(currTarget);
                print("Current: " + currAlly + " - " + currTarget);
                StartCoroutine(HornCooldown());
            }
        }
    }

    IEnumerator HornCooldown()
    {
        yield return new WaitForSeconds(0.2f);
        runningHorn = false;
        yield return null;
    }
    public void HornCall()
    {
        allyList = GameObject.FindGameObjectsWithTag("Ally");
        foreach (GameObject ally in allyList)
        {
            
            AllyScript allyScript = ally.GetComponent<AllyScript>();
            print(allyScript.allyTag);
            if (!runningHorn && ((allyScript.allyTag == "AllyMelee" && currAlly == 0) || (allyScript.allyTag == "BowAlly" && currAlly == 1) || (allyScript.allyTag == "MusketAlly" && currAlly == 2) || (allyScript.allyTag == "Giant" && currAlly == 3))) //change its target selection
            {
                allyScript.changeTargetType(currTarget);
            }
        }
    }

}
