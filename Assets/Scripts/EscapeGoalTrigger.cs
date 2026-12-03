using UnityEngine;

public class EscapeGoalTrigger : MonoBehaviour
{
    EscapeRoomPuzzle puzzle;

    public void Initialize(EscapeRoomPuzzle roomPuzzle)
    {
        puzzle = roomPuzzle;
    }

    void OnTriggerEnter(Collider other)
    {
        if (puzzle == null || other.GetComponentInParent<FirstPersonController>() == null) return;
        puzzle.Escape();
    }
}
