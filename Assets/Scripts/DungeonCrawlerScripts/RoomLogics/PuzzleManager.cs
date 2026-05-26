using UnityEngine;
public class PuzzleManager : MonoBehaviour
{
    // all button put in in a certain order that I want to activate them
    public PuzzleActivator[] activators;
    public RoomLogic_Puzzle puzzleLogic;
    // this makes it so hitting the wrong button won't reset and it doesn't care about order pressed
    // used this for the button target room
    public bool resetOnWrongOrder = true;
    int currentNum = 0;

    // reward for solving puzzle, this is actually an enemy thats a crate
    public GameObject rewardCratePrefab;
    public Transform rewardSpawnPoint;

    void Start()
    {
        if (puzzleLogic == null)
        {
            puzzleLogic = GetComponent<RoomLogic_Puzzle>();
        }
        // sets activators
        foreach (PuzzleActivator activator in activators)
        {
            if (activator == null) 
                continue;
            activator.ResetActivator();
            activator.OnActivated += OnActivatorHit;
        }
    }

    void OnActivatorHit(PuzzleActivator activator)
    {
        // normal order required or else will reset
        if (resetOnWrongOrder)
        {
            if (currentNum >= activators.Length)
                return;
            // check if correct activator based on order in array
            if (activator == activators[currentNum])
            {
                currentNum++;
                // once the end of the array is reached
                if (currentNum >= activators.Length)
                {
                    SolvePuzzle();
                }
            }
            else
            {
                currentNum = 0;
                // resets
                foreach (PuzzleActivator act in activators)
                    act.ResetActivator();
            }

            return;
        }
        // any activator order
        int activatedCount = 0;

        foreach (PuzzleActivator act in activators)
        {
            // just increases
            if (act.IsActivated)
                activatedCount++;
        }

        if (activatedCount >= activators.Length)
        {
            SolvePuzzle();
        }
    }
    void SolvePuzzle()
    {
        Instantiate(rewardCratePrefab, rewardSpawnPoint.position, rewardSpawnPoint.rotation);
        puzzleLogic.PuzzleSolved();
        // stop listening to activators
        foreach (PuzzleActivator act in activators)
        {
            if (act != null)
                act.OnActivated -= OnActivatorHit;
        }
    }
}
