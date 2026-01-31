using UnityEngine;

[RequireComponent (typeof(PuzzlePiece))]
public class InteractablePuzzlePiece : InputInteractable
{
    [SerializeField]
    private PuzzlePiece piece;

    protected override void Awake()
    {
        base.Awake();
        
    }

    private void Start()
    {
        if (piece == null)
        {
            piece = GetComponent<PuzzlePiece>();
        }
    }

    protected override void Interact()
    {
        base.Interact();
        piece.ActivatePiece();
    }
}
