using UnityEngine;
using UnityEngine.InputSystem;

public class ShopScript : MonoBehaviour
{
    public GameObject ShopMenu;
    public Movement m;
    public CameraMovement cm;
    public GenerateHitBox ghb;
    public GameObject PlayerUI;
    public GameObject shopPrompt;
    public Transform playerSpawnPoint;

    private bool promptyn = false;

    //sets it true so it can show the "press e to open shop" prompt
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptyn = true;
        }
    }
    //sets it false for same reason as above
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            promptyn = false;
        }
    }
    //get movement and player components to turn off later
    void Start()
    {
        GameObject player = PlayerVariables.instance.gameObject;
        m = player.GetComponent<Movement>();
        ghb = player.GetComponentInChildren<GenerateHitBox>();
        cm = FindFirstObjectByType<CameraMovement>();
        PlayerUIManager uiManager = FindFirstObjectByType<PlayerUIManager>();
        PlayerUI = uiManager.transform.root.gameObject;
        player.transform.SetPositionAndRotation(playerSpawnPoint.position, playerSpawnPoint.rotation);
    }
    //check if the player is in range and pressing e, and if so freeze player and open shop
    void Update()
    {
        shopPrompt.SetActive(promptyn);

        if (promptyn && Keyboard.current.eKey.isPressed)
        {
            promptyn = false;
            if (PlayerUI != null) PlayerUI.SetActive(false);
            if (ShopMenu != null) ShopMenu.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (m != null) m.controlMove(false);
            if (cm != null) cm.controlMove(false);
            if (ghb != null) ghb.controlAttack(false);
        }
    }
    //called when you click exit, just close shop and restore player control
    public void dontShow()
    {
        promptyn = true;
        if (PlayerUI != null) PlayerUI.SetActive(true);
        if (ShopMenu != null) ShopMenu.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (m != null) m.controlMove(true);
        if (cm != null) cm.controlMove(true);
        if (ghb != null) ghb.controlAttack(true);
    }
}
