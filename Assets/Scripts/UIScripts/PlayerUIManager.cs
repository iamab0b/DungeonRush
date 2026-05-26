using UnityEngine;
using TMPro;

public class PlayerUIManager : MonoBehaviour
{
    public TextMeshProUGUI balanceText;
    public TextMeshProUGUI levelText;
    public PlayerVariables pv;

    //the functionality of this is mostly just to update the level from the player and balance text in the ui
    void Start()
    {
        pv = PlayerVariables.instance;
        balanceText.text = pv.getBalance().ToString();
        if (pv.getLevel() == 10)
        {
            levelText.text = "Final Level";
        }
        else
        {
            levelText.text = pv.getLevel().ToString();
        }
    }

    void Update()
    {
        if (pv == null) return;

        balanceText.text = pv.getBalance().ToString();
        if (pv.getLevel() == 11)
        {
            levelText.text = "Final Level";
        }
        else
        {
            levelText.text = pv.getLevel().ToString();
        }
    }
}
