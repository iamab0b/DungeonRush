using UnityEngine;
using TMPro;

public class ShopController : MonoBehaviour
{
    public CountScript[] counts;
    public TextMeshProUGUI cost;
    public TextMeshProUGUI balance;
    public PlayerVariables pv;
    public int shopType;

    void Start()
    {
        pv = PlayerVariables.instance;
        int bal = pv.getBalance();
        balance.text = bal.ToString();
    }
    //updates the current balance of what the player is buying and their total balance
    void Update()
    {
        if (pv == null) return;
        int bal = pv.getBalance();
        balance.text = bal.ToString();
        int total = 0;
        foreach (var count in counts)
        {
            total += count.getcost();
        }
        cost.text = total.ToString();
    }

    //checks the shoptype in and makes sure the player has enough money to buy the correct things
    //then gets the counts from each field and does the appropriate actions
    public void buy() {
        int total = 0;
        
        foreach (var count in counts) {

            total += count.getcost();
        }
        if (pv.getBalance() < total) {
            return;
        }
        pv.deductBalance(total);
        if (shopType == 2) {
            foreach (var count in counts) {
                for (int i = 0; i < count.getCount(); i++) {
                    pv.addAlly(count.getPrefab());
                }
            }
        } else if (shopType == 1) {
            foreach (var count in counts) {
                if (count.ishealth) {
                    pv.changeHealth(count.getCount()); 
                } else if (count.issworddmg) {
                    pv.changeSwordDamage(count.getCount());
                } else if (count.isbowdmg) {
                    pv.changeBowDamage(count.getCount());
                } else if (count.isstaffdmg) {
                    pv.changeStaffDamage(count.getCount());
                }
            }
        }
        
    }
}
