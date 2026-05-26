using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameStart : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private List<GameObject> Allies = new List<GameObject>();
    private PlayerVariables pv;

    GameObject playerUI;
    GameObject win;
    Movement m;
    CameraMovement cm;
    GenerateHitBox ghb;

    //get all of the components in case the player will win and need to show ui
    void Start()
    {
        GameObject player = PlayerVariables.instance.gameObject;
        m = player.GetComponent<Movement>();
        ghb = player.GetComponentInChildren<GenerateHitBox>();
        cm = FindFirstObjectByType<CameraMovement>();
        win = WinScript.instance.gameObject;
        PlayerUIManager uiManager = FindFirstObjectByType<PlayerUIManager>();
        playerUI = uiManager.transform.root.gameObject;
        pv = PlayerVariables.instance;
        Allies = pv.getAllies();

        //spawns allies of the list in the player from what they purchased/leftover
        for (int i = 0; i < Allies.Count; i++)
        {
            Vector3 position = new Vector3(-20 + i, 1, 20);
            GameObject newally =  Instantiate(Allies[i] ,position, Quaternion.identity);
            newally.tag = "Ally";

        }
    }


    // Update is called once per frame
    void Update()
    {
        if (EnemyTowerController.allTowers.Count == 0) {
            pv.currLevel += 1;
            if(pv.currLevel == 12)
            {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            m.controlMove(false);
            cm.controlMove(false);
            ghb.controlAttack(false);
            playerUI.SetActive(false);
            win.SetActive(true);
            }
            else{
            SceneManager.LoadScene("DungeonCrawler");
            }
            
        }
    }
}
