using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CheatScript : MonoBehaviour
{
    public static CheatScript instance;
    private PlayerVariables pv;
    Movement m;
    CameraMovement cm;
    GenerateHitBox ghb;
    public GameObject cheatui;
    private static GameObject playerUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    void Awake()
    {
        instance = this;
        pv = PlayerVariables.instance;
        
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
    //opens the cheat menu and disables player ui and movement
    public void openCheatMenu()
    {
        cheatui.SetActive(true);
        PlayerUIManager uiManager = FindFirstObjectByType<PlayerUIManager>();
        if (uiManager != null) {
            playerUI = uiManager.transform.root.gameObject;
        }
        m = GetComponent<Movement>();
        ghb = GetComponentInChildren<GenerateHitBox>();
        cm = FindFirstObjectByType<CameraMovement>();
        playerUI.SetActive(false);
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    //closes the cheat menu and re-enables player ui and movement
    public void closeCheatMenu()
    {
        
        cheatui.SetActive(false);
        playerUI.SetActive(true);

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }
    //do the scene change button based on the fed string
    public void doButton(string name) {
        SceneController sc = FindFirstObjectByType<SceneController>();
        sc.LoadScene(name);
        closeCheatMenu();
    }
    //set the level based on the chosen int
    public void setLevel(TextMeshProUGUI level) {
        SceneController sc = FindFirstObjectByType<SceneController>();
        sc.changeLevel(int.Parse(level.text));
        closeCheatMenu();
    }
    //adds balance to the player based on the fed amount
    public void addBal(TextMeshProUGUI Amount) {
        pv.addBalance(int.Parse(Amount.text));
    }
}
