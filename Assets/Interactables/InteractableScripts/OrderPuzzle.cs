using System.Collections.Generic;
using UnityEngine;

public class OrderPuzzle : MonoBehaviour
{
    [SerializeField]
    private string puzzleName;
    public string PuzzleName => puzzleName;

    public bool PuzzleSolved = false;

    [SerializeField]
    private OrderPuzzlePiece[] piecesNeeded;

    public List<OrderPuzzlePiece> piecesAdded;

    private void Awake()
    {
        if (piecesNeeded == null || piecesNeeded.Length <= 0)
        {
            Debug.LogError($"Warning no puzzle pieces provided for puzzle {puzzleName}");
            Destroy(gameObject);
        }

        piecesAdded = new List<OrderPuzzlePiece>();
    }

    public void AddPiece(OrderPuzzlePiece pieceToAdd)
    {
        if (pieceToAdd == null)
        {
            return;
        }

        else
        {
            pieceToAdd.indexOfActivation = piecesAdded.Count;
            Debug.Log("Index of Activation: " + pieceToAdd.indexOfActivation);
            piecesAdded.Add(pieceToAdd);
            CheckPuzzleSolved();
        }
    }

    private void CheckPuzzleSolved()
    {        
        if (piecesNeeded.Length == piecesAdded.Count)
        {
            int numPiecesAddedCorrectly = 0;
            foreach (OrderPuzzlePiece piece in piecesAdded) 
            {
                //Debug.Log("Index of Activation: " + piece.indexOfActivation);
                if (piece.ActivationOrder == piece.indexOfActivation)
                {
                    numPiecesAddedCorrectly++;
                }
            }

            if (piecesNeeded.Length == numPiecesAddedCorrectly)
            {
                SolvePuzzle();
            }

            else
            {
                ResetPuzzle();
            }
        }
    }

    protected virtual void SolvePuzzle()
    {
        //Debug.Log($"Puzzle {puzzleName} solved");
        PuzzleSolved = true;
    }

    protected virtual void ResetPuzzle()
    {
        //Debug.Log($"Puzzle {puzzleName} reset");
        foreach (OrderPuzzlePiece piece in piecesAdded)
        {
            piece.ResetPiece();
        }
        piecesAdded.Clear();
    }
}
