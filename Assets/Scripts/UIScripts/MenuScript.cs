using UnityEngine;

public class MenuScript : MonoBehaviour
{
    private SceneController sceneController;

    void Start()
    {
        sceneController = GetComponent<SceneController>();
    }

    //starts the game when the player clicks the start button
    public void OnButtonClick()
    {
        sceneController.StartGame();
    }
    //quits the game  
    public void OnExit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
