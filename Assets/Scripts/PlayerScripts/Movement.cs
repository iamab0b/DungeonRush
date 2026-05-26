using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.TextCore.Text;

public class Movement : MonoBehaviour
{
    private bool isRunning = false;
    public float speedMulti = 1f;
    private Vector2 moveDirection;
    private Vector3 objectMovement;
    private bool canmove = true;
    private bool isGrounded = false;
    private bool jumpCheck = true;
    private Vector3 forceDirection;
    public float baseGravity;
    public float extraFallGravity;
    public float cooldownTimeJump;
    public float jumpForce = 5f;

    public AudioClip jumpSound;
    public AudioClip walkSound;

    private AudioSource walkComp;
    private AudioSource jumpComp;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] public float moveSpeed = 8f;

    void Start()
    {
        walkComp = gameObject.AddComponent<AudioSource>();
        walkComp.clip = walkSound;
        walkComp.volume = 0.16f;
        jumpComp = gameObject.AddComponent<AudioSource>();
        jumpComp.clip = jumpSound;
        jumpComp.volume = 0.16f;
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveDirection = context.ReadValue<Vector2>();
        forceDirection = new Vector3(moveDirection.x, 0, moveDirection.y);
    }

    IEnumerator JumpCooldown()
    {
        jumpCheck = false;
        float incrementer = 0f;

        while (incrementer < cooldownTimeJump)
        {
            incrementer += Time.deltaTime;
            yield return null;
        }

        jumpCheck = true;
        yield return null;

    }

    void FixedUpdate()
    {
        if (canmove) {
        if (jumpCheck)
        {
            isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.3f);
        }
        if (isGrounded &&Keyboard.current.spaceKey.isPressed)
        {
        
            StartCoroutine(JumpCooldown());
            isGrounded = false;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            
        }

        if (Keyboard.current.wKey.isPressed && !Keyboard.current.aKey.isPressed && !Keyboard.current.dKey.isPressed && !Keyboard.current.sKey.isPressed)
        {
            if (!isRunning)
            {
                isRunning = true;
                StartCoroutine(speedIncrease());
            }
        } else
        {
            isRunning = false;
        }
        if (canmove) {
          if (moveDirection.magnitude > 0.01f && isGrounded) 
        {
            
            if (!walkComp.isPlaying)
            {
                walkComp.Play(); // Start playing the audio only if it's not already playing
            }
        }
        else
        {
            walkComp.Stop(); // Stop the audio if there is no movement input
        }
    }
            transform.Translate(forceDirection * Time.deltaTime * moveSpeed * speedMulti);
        
        rb.AddForce(Vector3.up * baseGravity, ForceMode.Acceleration);

        // when falling apply extra gravity make it feel better
        if (!isGrounded && rb.linearVelocity.y < 0)
        {
            rb.AddForce(Vector3.up * extraFallGravity, ForceMode.Acceleration);
            if (Mathf.Round(rb.linearVelocity.y ) == 0)
            {
            if(!jumpComp.isPlaying){
                jumpComp.Play();
            }
            else
            {
                jumpComp.Stop();
            }
            }
        }
        }
    }

    IEnumerator speedIncrease()
    {
        while (isRunning)
        {
            if (speedMulti < 1.25f)
            {
                speedMulti += 0.01f;
                print(speedMulti);
            }
            yield return  new WaitForSeconds(0.1f);
        }

        speedMulti = 1f;
        yield return null;
    }
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        rb = GetComponent<Rigidbody>();
    }

    public void controlMove(bool b) {
        canmove = b;
    }
}
