using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    GameObject playerUI;
    GameObject deathScreen;

    Movement m;
    CameraMovement cm;
    GenerateHitBox ghb;

    //gets components to make the death screen ui come up when the player dies
    void Start()
    {
        PlayerVariables.instance.OnDeath += HandleDeath;
        GameObject player = PlayerVariables.instance.gameObject;
        m = player.GetComponent<Movement>();
        ghb = GetComponentInChildren<GenerateHitBox>();
        cm = FindFirstObjectByType<CameraMovement>();

        PlayerUIManager uiManager = FindFirstObjectByType<PlayerUIManager>();
        playerUI = uiManager.transform.root.gameObject;

        deathScreen = DeathScript.instance.gameObject;
    }

    void OnDestroy()
    {
        PlayerVariables.instance.OnDeath -= HandleDeath;
    }

    //handles what happens when the player dies to give the ui
    void HandleDeath()
    {
        playerUI.SetActive(false);
        deathScreen.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        m.controlMove(false);
        cm.controlMove(false);
        ghb.controlAttack(false);
    }
}
