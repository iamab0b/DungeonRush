using UnityEngine;

public class DescriptionScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerVariables pv;
    public GameObject descruiptionUI;
    public Movement m;
    public CameraMovement cm;
    public GenerateHitBox ghb;
    public GameObject PlayerUI;

    //get components for movement, since we dont want the player moving while ui is active
    void Start()
    {
        pv = PlayerVariables.instance;
        GameObject player = PlayerVariables.instance.gameObject;
        m = player.GetComponent<Movement>();
        ghb = player.GetComponentInChildren<GenerateHitBox>();
        cm = FindFirstObjectByType<CameraMovement>();
        PlayerUIManager uiManager = FindFirstObjectByType<PlayerUIManager>();
        if (uiManager != null) {
            PlayerUI = uiManager.transform.root.gameObject;
        }
        //check the level so we only prompt the player on the first round through if so then pop up the description
        if (pv.getLevel() == 1)
        {
            descruiptionUI.SetActive(true);
            if (PlayerUI != null) PlayerUI.SetActive(false);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (m != null) m.controlMove(false);
            if (cm != null) cm.controlMove(false);
            if (ghb != null) ghb.controlAttack(false);
        }
        
    }
    //when you press the close button it gives back control and closes the ui and puts the playerui back
    public void closeDescription() {
        descruiptionUI.SetActive(false);
        if (PlayerUI != null) PlayerUI.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (m != null) m.controlMove(true);
        if (cm != null) cm.controlMove(true);
        if (ghb != null) ghb.controlAttack(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
