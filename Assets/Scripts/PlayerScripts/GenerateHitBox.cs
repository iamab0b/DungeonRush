using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class GenerateHitBox : MonoBehaviour
{
    PlayerVariables player;

    private SoundHorn myHorn;
    public GameObject hitbox;
    public float distance = 1.5f;
    public float attackCooldown = 0.25f;
    float nextAttackTime = 0f;

    public GameObject arrow_hitbox;
    public GameObject arrow_asset;
    private GameObject arrow_visual;
    public Vector3 arrowSpawnPosition;
    public Quaternion arrowSpawnRotation;
    public float bowCooldown = 1f;
    float bow_nextAttackTime = 0f;
    public float bowMaxChargeTime = 2f;
    float currentBowCharge = 0f;
    bool bowIsCharging = false;

    public GameObject fireball_hitbox;
    public Vector3 fireballSpawnPosition;
    public Quaternion fireballSpawnRotation;
    public float fireballCooldown = 1.8f;
    float fireball_nextAttackTime = 0f;

    private GameObject currentArm;
    public GameObject swordArm;
    public GameObject bowArm;
    public GameObject staffArm;
    public GameObject hornArm;

    public float hornCooldown = 4f;
    private float horn_nextCall = 0f;


    Vector3 armSpawnPosition;
    Quaternion armSpawnRotation;
    private bool canattack = true;
    public bool isAttacking = false;

    private AudioSource swordSound;
    private AudioSource bowShootSound;
    private AudioSource hornSound;
    private AudioSource wandSound;
    public AudioClip swordBoom;
    public AudioClip bowBoom;
    public AudioClip hornBoom;
    public AudioClip wandBoom;
    private float audVol = 0.25f;

    void Start()
    {
        swordSound = gameObject.AddComponent<AudioSource>();
        bowShootSound = gameObject.AddComponent<AudioSource>();
        hornSound = gameObject.AddComponent<AudioSource>();
        wandSound = gameObject.AddComponent<AudioSource>();
        swordSound.volume = audVol; bowShootSound.volume = audVol; 
        hornSound.volume = audVol; wandSound.volume = audVol;
        swordSound.clip = swordBoom; bowShootSound.clip = bowBoom;
        hornSound.clip = hornBoom; wandSound.clip = wandBoom;

        player = GetComponentInParent<PlayerVariables>();
        myHorn = GetComponentInParent<SoundHorn>();
        changeArm(swordArm, 1);
    }
    void Update()
    {
        if (bowIsCharging)
        {
            currentBowCharge += Time.deltaTime;
            currentBowCharge = Mathf.Min(currentBowCharge, bowMaxChargeTime);
            arrow_visual.transform.position = Vector3.Lerp(transform.position + transform.forward * (1f) + transform.up * (-0.35f) + transform.right * (0.7f), (transform.position + transform.forward * (1f) + transform.up * (-0.35f) + transform.right * (0.7f)) + (arrow_visual.transform.forward * (-0.25f)), (currentBowCharge/bowMaxChargeTime));
            arrow_visual.transform.rotation = transform.rotation;
        }
    }

    public void changeArm(GameObject arm, int weapon){
        if (currentArm != null)
        {
            Destroy(currentArm);
        }
        if (weapon == 1)
        {
            armSpawnPosition = new Vector3(0.7f, -0.7f, 0.45f);
            armSpawnRotation = Quaternion.Euler(-90f, 0f, 0f);
        }
        else if (weapon == 2)
        {
            armSpawnPosition = new Vector3(0.7f, -0.7f, 0.45f);
            armSpawnRotation = Quaternion.Euler(-90f, 0f, 0f);
        }
        else if (weapon == 3)
        {
            armSpawnPosition = new Vector3(0.7f, -0.7f, 0.45f);
            armSpawnRotation = Quaternion.Euler(-90f, 0f, 0f);
        }
        else if (weapon == 4)
        {
            armSpawnPosition = new Vector3(0.7f, -0.7f, 0.45f);
            armSpawnRotation = Quaternion.Euler(-90f, 0f, 0f);

        }
        else
        {
            Debug.Log("Weapon not found");
        }
        currentArm = Instantiate(arm, transform);
        currentArm.transform.localPosition = armSpawnPosition;
        currentArm.transform.localRotation = armSpawnRotation;
    }

    public void OnSetWeaponToSword(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        player.changeWeapon(1);
        changeArm(swordArm, 1);
    }

    public void OnSetWeaponToBow(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        player.changeWeapon(2);
        changeArm(bowArm, 2);
    }

    public void OnSetWeaponToMagic(InputAction.CallbackContext ctx)
    {
        print("magic");
        if (!ctx.performed) return;
        player.changeWeapon(3);
        changeArm(staffArm, 3);
    }

    public void OnSetWeaponToHorn(InputAction.CallbackContext ctx)
    {
        print("Horn");
        if (!ctx.performed) return;
        player.changeWeapon(4);
        changeArm(hornArm, 4);
    }

    public void OnAttack(InputAction.CallbackContext ctx)
    {
        if (canattack)
        {
            if (!ctx.started && !ctx.performed && !ctx.canceled) return;
            if (player.getWeapon() == PlayerVariables.Weapon.sword){
                if (Time.time < nextAttackTime)
                {
                    return;
                }
                else
                {
                    if (!swordSound.isPlaying) swordSound.Play();

                    nextAttackTime = Time.time + attackCooldown;
                    Vector3 spawnPos = transform.position + transform.forward * distance;
                    Quaternion spawnRot = transform.rotation;
                    var hb = Instantiate(hitbox, spawnPos, spawnRot);
                    StartCoroutine(moveSwordArm());
                    hb.transform.SetParent(transform, true);
                }
            }
            else if (player.getWeapon() == PlayerVariables.Weapon.bow_n_arrow)
            {
                if (Time.time < bow_nextAttackTime)
                {
                    return;
                }
                else
                {

                    if (ctx.started)
                    {
                        currentBowCharge = 0f;
                        bowIsCharging = true;
                        isAttacking = true;
                        arrow_visual = Instantiate(arrow_asset, transform.position + transform.forward * (1f) + transform.up * (-0.35f) + transform.right * (0.7f), transform.rotation);

                    }
                    if (ctx.canceled && bowIsCharging)
                    {
                        if (!bowShootSound.isPlaying) bowShootSound.Play();
                        Destroy(arrow_visual);
                        FireArrow();
                        bowIsCharging = false;
                        isAttacking = false;
                        bow_nextAttackTime = Time.time + bowCooldown;
                    }
                }
            }
            else if (player.getWeapon() == PlayerVariables.Weapon.magic)
            {
                if (!ctx.performed) return;
                if (Time.time < fireball_nextAttackTime)
                {
                    return;
                }
                else
                {
                    if (!wandSound.isPlaying) wandSound.Play();

                    isAttacking = true;
                    GameObject magicFireball = Instantiate(fireball_hitbox, transform.position + transform.forward * distance, transform.rotation);
                    StartCoroutine(moveStaffArm());
                    fireball_nextAttackTime = Time.time + fireballCooldown;
                    Invoke(nameof(stopAttacking), 0.2f);
                }
            }
            else if (player.getWeapon() == PlayerVariables.Weapon.horn)
            {
                if (!ctx.performed) return;
                if (Time.time < horn_nextCall)
                {
                    return;
                }
                else
                {
                    hornSound.pitch = myHorn.getHornPitch();
                    if (!hornSound.isPlaying) hornSound.Play();

                    isAttacking = true;
                    myHorn.HornCall();
                    StartCoroutine(moveHornArm());
                    horn_nextCall = Time.time + hornCooldown;
                    Invoke(nameof(stopAttacking), 0.3f);
                }
            }
        }
/*
        if (canattack) {
            if (!ctx.performed) return;
            if (Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + attackCooldown;

            Vector3 spawnPos = transform.position + transform.forward * distance;
            Quaternion spawnRot = transform.rotation;
            var hb = Instantiate(hitbox, spawnPos, spawnRot);
            hb.transform.SetParent(transform, true);
        } 
*/
    }
    
    public void controlAttack(bool b) 
    {
        canattack = b;
    }

    public void stopAttacking()
    {
        isAttacking = false;
    }

    void FireArrow()
    {
        float charge = currentBowCharge / bowMaxChargeTime;
        GameObject arrowhb = Instantiate(arrow_hitbox,  transform.position + transform.forward * distance, transform.rotation);
        ArrowHitBox arrow = arrowhb.GetComponent<ArrowHitBox>();
        if (arrow != null)
        {
            arrow.launchArrow(charge);
        } 
    }

    IEnumerator moveSwordArm()
    {
        float length = 0.1f;
        float currentTime = 0f;

        Quaternion endRotation = currentArm.transform.localRotation;
        Quaternion startRotation = endRotation * Quaternion.Euler(-60f, 0f, 0f);

        currentArm.transform.localRotation = startRotation;

        while (currentTime < length)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = Mathf.Clamp((currentTime/length), 0, 1);
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);
            
            yield return null;
        }

        currentArm.transform.localRotation = endRotation;

        
        yield return null;
    }

    IEnumerator moveHornArm()
    {
        float length = 1f;
        float currentTime = 0f;

        Quaternion startRotation = currentArm.transform.localRotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(-20f, 0f, 0f);

        while (currentTime < length)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = Mathf.Clamp((currentTime/length), 0, 1);
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);
            
            yield return null;
        }

        currentArm.transform.localRotation = endRotation;

        length = 2.6f;
        currentTime = 0f;

        while (currentTime < length){
            currentTime += Time.deltaTime;
            yield return null;
        }

        length = 0.3f;
        currentTime = 0f;

        startRotation = currentArm.transform.localRotation;
        endRotation = startRotation * Quaternion.Euler(20f, 0f, 0f);

        while (currentTime < length)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = Mathf.Clamp((currentTime/length), 0, 1);
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);
            
            yield return null;
        }

        currentArm.transform.localRotation = endRotation;


        
        yield return null;
    }

    IEnumerator moveStaffArm()
    {
        float length = 0.05f;
        float currentTime = 0f;

        Quaternion endRotation = currentArm.transform.localRotation;
        Quaternion startRotation = endRotation * Quaternion.Euler(-30f, 0f, 0f);

        currentArm.transform.localRotation = startRotation;

        while (currentTime < length)
        {
            currentTime += Time.deltaTime;
            float lerpProgrss = Mathf.Clamp((currentTime/length), 0, 1);
            currentArm.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, lerpProgrss);

            
            yield return null;
        }

        currentArm.transform.localRotation = endRotation;

        yield return null;
    }


}
