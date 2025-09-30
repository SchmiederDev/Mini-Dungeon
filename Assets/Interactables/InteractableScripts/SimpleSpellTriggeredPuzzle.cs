using UnityEngine;

public class SimpleSpellTriggeredPuzzle : MonoBehaviour
{
    [SerializeField]
    private SpellTriggeredMechanism[] mechanisms;

    [SerializeField]
    private bool subscribeToActivation;

    [SerializeField]
    private bool subscribeToDeactivation;

    private int activePieces = 0;

    [SerializeField]
    private bool resetOnOneInactive;


    void Awake()
    {
        if (mechanisms != null && mechanisms.Length > 0) 
        {
            if (subscribeToActivation)
            {
                SubscribeToActivation();
            }

            if (subscribeToDeactivation)
            {
                SubscribeToDeactivation();
            }
        }

        else 
        {
            Destroy(this);
        }
    }


    private void SubscribeToActivation()
    {
        for (int i = 0; i < mechanisms.Length; i++) 
        {
            mechanisms[i].OnActivation += AddPiece;
        }
    }

    private void SubscribeToDeactivation()
    {
        for (int i = 0; i < mechanisms.Length; i++)
        {
            mechanisms[i].OnDeactivation += RemovePiece;
        }
    }

    private void UnsubscribeToActivation()
    {
        for (int i = 0; i < mechanisms.Length; i++)
        {
            mechanisms[i].OnActivation -= AddPiece;
        }

    }

    private void UnsubscribeToDeactivation()
    {
        for (int i = 0; i < mechanisms.Length; i++)
        {
            mechanisms[i].OnDeactivation -= RemovePiece;
        }
    }

    private void AddPiece()
    {
        activePieces++;
        CheckPuzzleSolved();
    }

    private void CheckPuzzleSolved()
    {
        if (activePieces == mechanisms.Length)
        {
            SolvePuzzle();
        }
    }

    protected virtual void SolvePuzzle()
    {
        Debug.Log("Puzzle Solved");
    }

    private void RemovePiece()
    {
        activePieces--;
        CheckReset();
    }

    private void CheckReset()
    {
        if (resetOnOneInactive) 
        {
            ResetPuzzle();
        }

        else 
        {
            if (activePieces == 0)
            {
                ResetPuzzle();
            }
        }
    }

    protected virtual void ResetPuzzle() 
    {
        Debug.Log("Puzzle reset");
    }

    private void OnDisable()
    {
        if (subscribeToActivation)
        {
            UnsubscribeToActivation();
        }

        if (subscribeToDeactivation)
        {
            UnsubscribeToDeactivation();
        }
    }
}
