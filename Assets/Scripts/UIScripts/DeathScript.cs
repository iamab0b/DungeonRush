using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScript : MonoBehaviour
{
    public static DeathScript instance;

    void Awake()
    {
        instance = this;
    }

    //send the player back to main menu by finding the scene controller and calling its function
    public void mainMenu()
    {
        SceneController sc = FindFirstObjectByType<SceneController>();
        sc.ReturnToMainMenu();
    }
}
