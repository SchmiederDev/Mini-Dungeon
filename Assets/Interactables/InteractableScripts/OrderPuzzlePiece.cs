using System;
using UnityEngine;

public class OrderPuzzlePiece : MonoBehaviour
{
    [SerializeField]
    private OrderPuzzle mPuzzle;

    [SerializeField]
    private int activationOrder = 0;
    public int ActivationOrder => activationOrder;
    
    //At the moment unused. Might be helpful in derived types. If not, DELETE!
    private bool hasBeenActivated = false;
    public bool HasBeenActivated => hasBeenActivated;

    [HideInInspector]
    public int indexOfActivation = -1;

    public Action OnPieceActivated;
    public Action OnPieceDeactivated;

    public void ActivatePiece()
    {
        if (!hasBeenActivated && !mPuzzle.PuzzleSolved)
        {
            hasBeenActivated = true;
            OnPieceActivated?.Invoke();
            mPuzzle.AddPiece(this);
        }
    }

    public void ResetPiece()
    {
        hasBeenActivated = false;
        OnPieceDeactivated?.Invoke();
        indexOfActivation = -1;
    }
}
