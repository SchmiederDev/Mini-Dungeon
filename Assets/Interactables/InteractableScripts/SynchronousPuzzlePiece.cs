using System;
using UnityEngine;

public class SynchronousPuzzlePiece : MonoBehaviour
{
    private bool isPieceComplete = false;
    public bool IsPieceComplete 
    { 
        get
        {  
            return isPieceComplete; 
        }
        set
        {
            isPieceComplete = value;
            OnPieceStateChanged?.Invoke();
        }
    }

    public Action OnPieceStateChanged;
}
