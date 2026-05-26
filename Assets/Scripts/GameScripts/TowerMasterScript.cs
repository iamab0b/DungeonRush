using System.Threading;
using UnityEngine;

public class TowerMasterScript : MonoBehaviour
{
    public bool baseDestroyed = false;
    SceneController sceneController;
    void Start()
    {
        sceneController = GetComponent<SceneController>();
    }
    //switches from tower rush to dungeon crawler when the base is destroyed
    void Update()
    {
        if (baseDestroyed)
        {
            sceneController.LoadScene("DungeonCrawler");
        }

    }

}
