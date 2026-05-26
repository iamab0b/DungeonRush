using UnityEngine;
using System.Collections;

// handles timing and completion for puzzle rooms
public class RoomLogic_Puzzle : MonoBehaviour, IRoomLogic
{
    RoomController controller;
    System.Action onComplete;

    float timeLeft;   // puzzle timer

    public void Begin(RoomController rc, System.Action complete)
    {
        controller = rc;
        onComplete = complete;

        RoomScriptableObject room = controller.room;

        // reduces puzzle timer each timecomplete puzzle
        float timer = room.maxTimer - (room.puzzleCompletions * room.reducePerRun);
        timeLeft = Mathf.Max(room.minTimer, timer);

        StartCoroutine(PuzzleRoutine());
    }

    // countdown until puzzle auto finishes
    IEnumerator PuzzleRoutine()
    {
        while (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            yield return null;
        }

        controller.room.puzzleCompletions++;
        onComplete?.Invoke();
    }

    // manually completed by PuzzleManager
    public void PuzzleSolved()
    {
        controller.room.puzzleCompletions++;
        onComplete?.Invoke();
    }
}
