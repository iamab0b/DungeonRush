using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HealthBarScript : MonoBehaviour
{
    public Image healthbar;
    public PlayerVariables pv;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pv = PlayerVariables.instance;
        healthbar.fillAmount = pv.gethealth() / pv.getmaxhealth();
    }

    // check how full the hp bar should be each frame
    void Update()
    {
        healthbar.fillAmount = pv.gethealth() / pv.getmaxhealth();
    }
}
