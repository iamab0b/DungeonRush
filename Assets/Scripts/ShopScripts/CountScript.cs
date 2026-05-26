using UnityEngine;
using TMPro;

public class CountScript : MonoBehaviour
{
    public int count = 0;
    public int price;
    public TextMeshProUGUI num;
    public GameObject prefab;
    public bool ishealth;
    public bool issworddmg;
    public bool isbowdmg;
    public bool isstaffdmg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    //add to the number with a plus/minus in the shop /ui
    public void add() {
        if (ishealth) {
            count = count + 10;
        } else {
            count++;
        }  
        num.text = count.ToString();
    }

//subtract to the number with a plus/minus in the shop /ui
    public void subtract() {
        if (count != 0) {
            if (ishealth) {
                count = count - 10;
            } else {
                count--;
            }  
            num.text = count.ToString();
        }
    }

    //getters and setters
    public int getcost() {
        return count*price;
    }

    public GameObject getPrefab() {
        return prefab;
    }

    public int getCount() {
        return count;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
