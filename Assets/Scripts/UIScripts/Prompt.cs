using UnityEngine;

public class Prompt : MonoBehaviour
{
    public GameObject Player;

    void Start()
    {
        Player = PlayerVariables.instance.gameObject;
    }
    //for the shop prompt, faces the player since it is a ui element in world space
    void Update()
    {
        transform.LookAt(Player.transform);
        transform.Rotate(0, 180, 0);
    }
}
