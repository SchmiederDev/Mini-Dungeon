using System.Collections.Generic;
using UnityEngine;

public class SynchronousPuzzle : MonoBehaviour
{
    [SerializeField]
    private List<Mechanism> triggeredMechanisms;

    [SerializeField]
    private List<SynchronousPuzzlePiece> puzzlePieces;

    [SerializeField]
    private AudioSource puzzleSolvedSound;

    private void Awake()
    {
        if (triggeredMechanisms.Count < 1 || puzzlePieces.Count < 1) 
        {
            Debug.LogWarning($"WARNING! Missing Component on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }

        foreach (SynchronousPuzzlePiece piece in puzzlePieces) 
        {
            piece.OnPieceStateChanged += CheckPuzzleState;
        }
    }

    private void CheckPuzzleState()
    {
        bool puzzleSolved = puzzlePieces.TrueForAll(pieceElement => pieceElement.IsPieceComplete == true);
        if (puzzleSolved) 
        {
            //Debug.Log("PuzzleSolved");
            PlaySolvedSound();
            TriggerMechanisms();
        }
    }

    private void TriggerMechanisms()
    {
        foreach(Mechanism mechanism in triggeredMechanisms)
        {
            TriggerMechanism(mechanism);
        }
    }

    private void TriggerMechanism(Mechanism mechanism)
    {
        if (!mechanism.IsActive) 
        {
            mechanism.Activate();
        }

        else
        {
            mechanism.Deactivate();
        }
    }

    private void PlaySolvedSound()
    {
        if (puzzleSolvedSound != null && puzzleSolvedSound.clip != null)
        {
            puzzleSolvedSound.Play();
        }
    }
}
