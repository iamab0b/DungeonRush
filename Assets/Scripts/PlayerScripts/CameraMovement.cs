using System;
using System.Collections;
using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms;

public class CameraMovement : MonoBehaviour
{
    public Transform player;
    public float sensitivity = 50f;
    private Vector2 lookInput;
    public float verticalRotation = 0f;
    public float TILT_AMT = 2.5f;
    public float BOB_SIDE_AMT = 0.4f;
    public float BOB_VERT_AMT = 0.05f;
    public float BOB_HORIZ_AMT = 0.08f;
    private float camOffset = 1.8f;
    private bool isTilting = false;
    private bool isBobbing = false;
    private float cameraTilt = 0f;
    private bool canmove = true;
    private float speedMultiplier = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        speedMultiplier = GetComponentInParent<Movement>().speedMulti;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }
    // Update is called once per frame
    IEnumerator CamPosReset()
    {
        yield return null;
    }
    IEnumerator ReturnCamera()
    {
        float startTilt = cameraTilt;
        
        if (cameraTilt < 0 && startTilt < 0)
        {
            cameraTilt = -1f;
        }
        else if (cameraTilt > 0 && startTilt > 0)
        {
            cameraTilt = 1f;
        }

        yield return new WaitForSeconds(0.025f);
        while (!isTilting)
        {
            if (cameraTilt < 0 && startTilt < 0)
            {
                cameraTilt += 0.125f;
            }
            else if (cameraTilt > 0 && startTilt > 0)
            {
                cameraTilt -= 0.125f;
            }
            
            yield return new WaitForSeconds(0.05f);
        }
        yield return null;
    }
    IEnumerator TiltCamera(float tiltAmt)
    {
        
        while (isTilting)
        {
            if (tiltAmt < 0 && cameraTilt > tiltAmt)
            {
                cameraTilt -= 0.125f;
            }
            else if (tiltAmt > 0 && cameraTilt < tiltAmt)
            {
                cameraTilt += 0.125f;
            }
            yield return new WaitForSeconds(0.05f);
        }

        yield return StartCoroutine(ReturnCamera());
    }
    IEnumerator BobCamera(float bobAmt)
    {
        float vertAmt = BOB_VERT_AMT;
        float horizAmt = BOB_HORIZ_AMT;
        float currVertPos = 0;
        float currHorizPos = 0;
        float tiltIncreaseAmt = 0.075f;
        float vMoveIncreaseAmt = 0.02f;
        float hMoveIncreaseAmt = 0.01f;
        while (isBobbing)
        {
            if (cameraTilt < bobAmt)
            {
                
                if (cameraTilt < 0 && currHorizPos < horizAmt) currHorizPos += hMoveIncreaseAmt;
                else if (currHorizPos >= horizAmt) currHorizPos -= hMoveIncreaseAmt;
                cameraTilt += tiltIncreaseAmt * speedMultiplier;
                if (cameraTilt >= bobAmt) bobAmt = -bobAmt;
            } 
            else if (cameraTilt >= bobAmt)
            {
                if (cameraTilt > 0 && currHorizPos < horizAmt) currHorizPos += hMoveIncreaseAmt;
                else if (currHorizPos >= horizAmt) currHorizPos -= hMoveIncreaseAmt;
                cameraTilt -= tiltIncreaseAmt * speedMultiplier;
                if (cameraTilt <= bobAmt) bobAmt = -bobAmt;
            }

            if (currVertPos < vertAmt)
            {
               currVertPos += vMoveIncreaseAmt * speedMultiplier;
               if (currVertPos >= vertAmt) vertAmt = -vertAmt; 
            }
            else if (currVertPos >= vertAmt)
            {
            currVertPos -= vMoveIncreaseAmt * speedMultiplier;
               if (currVertPos <= vertAmt) vertAmt = -vertAmt; 
            }

            transform.localPosition = Vector3.Lerp(transform.localPosition, new Vector3(currHorizPos, camOffset + currVertPos, 0), 1);
            //transform.localPosition = new Vector3(currHorizPos, camOffset + currVertPos, 0);
            yield return new WaitForSeconds(0.05f);
        }

        transform.localPosition = new Vector3(0, camOffset, 0);
        yield return StartCoroutine(ReturnCamera());
    }

    void Update()
    {
        speedMultiplier = GetComponentInParent<Movement>().speedMulti;
        if (canmove) {
            float mouseX = lookInput.x * sensitivity * Time.deltaTime;
            float mouseY = lookInput.y * sensitivity * Time.deltaTime;
            verticalRotation -= mouseY;
            if (verticalRotation < -90f)
            {
                verticalRotation = -90f;
            }
            else if (verticalRotation > 90f)
            {
                verticalRotation = 90;
            }
            //forward camera bob
            if (Keyboard.current.wKey.isPressed  && !Keyboard.current.aKey.isPressed && !Keyboard.current.dKey.isPressed && !Keyboard.current.sKey.isPressed)
            {
                if (!isBobbing)
                {
                    isBobbing = true;
                    StartCoroutine(BobCamera(BOB_SIDE_AMT));
                }
            }
            else
            {
                isBobbing = false;
            }

            //side-step camera move
            if (Keyboard.current.aKey.isPressed && !Keyboard.current.dKey.isPressed)
            {
                if (!isTilting)
                {
                    isTilting = true;
                    StartCoroutine(TiltCamera(TILT_AMT));
                }
            }
            else if (Keyboard.current.dKey.isPressed && !Keyboard.current.aKey.isPressed)
            {
                if (!isTilting)
                {
                    isTilting = true;
                    StartCoroutine(TiltCamera(-TILT_AMT));
                }
            }
            else
            {
                isTilting = false;
            }

            transform.localRotation = Quaternion.Euler(verticalRotation, 0f, cameraTilt);
            player.Rotate(Vector3.up * mouseX);
        }
    }
    public void controlMove(bool b) {
        canmove = b;
    }
}
