using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static WinScript instance;

    Movement m;
    CameraMovement cm;
    GenerateHitBox ghb;
    GameObject playerUI;
    
    //get components for movement for later use
    void Awake()
    {
        instance = this;
        GameObject player = PlayerVariables.instance.gameObject;
        m = player.GetComponent<Movement>();
        ghb = player.GetComponentInChildren<GenerateHitBox>();
        cm = FindFirstObjectByType<CameraMovement>();
        PlayerUIManager uiManager = FindFirstObjectByType<PlayerUIManager>();
        playerUI = uiManager.transform.root.gameObject;
    }


    //send the player back to main menu by finding the scene controller and calling its function
    public void mainMenu()
    {
        gameObject.SetActive(false);
        SceneController sc = FindFirstObjectByType<SceneController>();
        sc.ReturnToMainMenu();
    }

    //if the player wants to free play turn off the ui and give back control
    public void keepPlaying()
    {
        gameObject.SetActive(false);

        playerUI.SetActive(true);
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;

        m.controlMove(true);
        cm.controlMove(true);
        ghb.controlAttack(true);
    }
}
