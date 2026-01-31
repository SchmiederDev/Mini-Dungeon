using UnityEngine;

public class PuzzlePiece : MonoBehaviour
{
    [SerializeField]
    private Puzzle mPuzzle;

    [SerializeField]
    private int activationOrder = 0;
    public int ActivationOrder => activationOrder;
    
    //At the moment unused. Might be helpful in derived types. If not, DELETE!
    private bool hasBeenActivated = false;
    public bool HasBeenActivated => hasBeenActivated;

    [HideInInspector]
    public int indexOfActivation = -1;

    public void ActivatePiece()
    {
        if (!hasBeenActivated && !mPuzzle.PuzzleSolved)
        {
            hasBeenActivated = true;
            mPuzzle.AddPiece(this);
        }
    }

    public void ResetPiece()
    {
        hasBeenActivated = false;
        indexOfActivation = -1;
    }
}
