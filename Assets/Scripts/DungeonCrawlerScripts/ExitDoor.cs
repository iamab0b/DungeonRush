using UnityEngine;
using UnityEngine.SceneManagement;
// final exit door that sends player back to another scene
public class ExitDoor : MonoBehaviour
{
    // scene name that it will go to
    public string targetScene;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;
        // ask scene controller to load the target scene
        SceneController sc = FindFirstObjectByType<SceneController>();
        sc.LoadScene(targetScene);
    }
}
