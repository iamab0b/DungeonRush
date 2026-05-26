using UnityEngine;
using System.Collections;

public class RoomLogic_Spawn : MonoBehaviour, IRoomLogic
{
    System.Action onComplete;
    // Later maybe have some type of enter dungeon scene or load in spawn room
    public void Begin(RoomController rc, System.Action onComplete)
    {
        this.onComplete = onComplete;
        rc.StartCoroutine(OpenSoon());
    }

    IEnumerator OpenSoon()
    {
        yield return new WaitForSeconds(0.1f);
        onComplete?.Invoke();
    }
}
