using UnityEngine;

[RequireComponent (typeof(OrderPuzzlePiece))]
public class InteractablePuzzlePiece : InputInteractable
{
    [SerializeField]
    private OrderPuzzlePiece piece;

    protected override void Awake()
    {
        base.Awake();
        
    }

    private void Start()
    {
        if (piece == null)
        {
            piece = GetComponent<OrderPuzzlePiece>();
        }
    }

    protected override void Interact()
    {
        base.Interact();
        piece.ActivatePiece();
    }
}
