using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NPChpbar : MonoBehaviour
{
    public Image healthbar;
    public Ally myself1;
    public Enemy myself2;
    public EnemyTower myself3;
    private AllyScript allyScript;
    private EnemyController enemyController;
    private EnemyTowerController enemyTowerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //this script is just updating the healthbar based on the corresponding scriptable object's health for each type of npc
    void Start()
    {
        if (myself1 != null) {
            healthbar.fillAmount = myself1.health / myself1.maxhealth;
            allyScript = GetComponent<AllyScript>();
        }
        else if (myself2 != null) {
            healthbar.fillAmount = myself2.health / myself2.maxhealth;
            enemyController = GetComponent<EnemyController>();
        }
        else if (myself3 != null) {
            enemyTowerController = GetComponent<EnemyTowerController>();
            healthbar.fillAmount = myself3.health / myself3.maxhealth;
        }
    }

    //just checks what the healthbar should be everyfrane 
    void Update()
    {
        if (myself1 != null) {
            healthbar.fillAmount = allyScript.health / myself1.maxhealth;
        }
        else if (myself2 != null) {
            healthbar.fillAmount = enemyController.gethealth() / myself2.maxhealth;
        }
        else if (myself3 != null) {
            healthbar.fillAmount = enemyTowerController.health / myself3.maxhealth;
        }
    }
}
