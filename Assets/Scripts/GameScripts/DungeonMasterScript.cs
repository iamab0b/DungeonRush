using System.Collections;
using System.Threading;
using UnityEngine;

public class DungeonMasterScript : MonoBehaviour
{
    SceneController sceneController;
    void Start()
    {
        //upload player and its info here
        sceneController = GetComponent<SceneController>();
    }
}
