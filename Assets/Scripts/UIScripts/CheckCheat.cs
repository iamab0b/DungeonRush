using UnityEngine;
using UnityEngine.InputSystem;

public class CheckCheat : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    //checking for the cheat menu keypress (L) to open the cheat menu
    void Update()
    {
        if (Keyboard.current.lKey.isPressed) {
            GameObject root = GameObject.FindGameObjectWithTag("testing");
            CheatScript cs = root.GetComponentInChildren<CheatScript>(true);
            cs.openCheatMenu();
        }
    }
}
