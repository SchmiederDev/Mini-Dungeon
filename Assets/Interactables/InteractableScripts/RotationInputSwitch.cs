using UnityEngine;

public class RotationInputSwitch : InputInteractable
{
    [SerializeField]
    private int startingIndex = 0;

    private int rotationIndex = 0;

    [SerializeField]
    private int targetIndex = 0;

    [SerializeField]
    private int maxIndex = 8;

    [SerializeField]
    private GameObject rotatingObject;

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private SynchronousPuzzlePiece puzzlePiece;

    private void Start()
    {
        rotationIndex = startingIndex;
        if (rotatingObject == null)
        {
            Debug.LogWarning($"WARNING! Missing Component on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }

        animator = rotatingObject.GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogWarning($"WARNING! Missing Component on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }

        if (puzzlePiece == null)
        {
            puzzlePiece = rotatingObject.GetComponent<SynchronousPuzzlePiece>();
        }

        if (puzzlePiece == null)
        {
            Debug.LogWarning($"WARNING! Missing Component on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }
    }

    protected override void Interact()
    {
        base.Interact();
        IncrementIndex();
        PlayRotationAnimation();
    }

    private void IncrementIndex()
    {
        rotationIndex++;
        if (rotationIndex > maxIndex)
        {
            rotationIndex = 0;
        }
        
        CheckTargetIndex();
    }

    private void CheckTargetIndex()
    {
        if (rotationIndex == targetIndex)
        {
            puzzlePiece.IsPieceComplete = true;
        }

        else
        {
            puzzlePiece.IsPieceComplete = false;
        }
    }

    private void PlayRotationAnimation()
    {
        animator.SetInteger("RotationIndex", rotationIndex);
    }
}
