using UnityEngine;

public class SimpleSpellTriggeredPuzzle : MonoBehaviour
{
    [SerializeField]
    private SpellTriggeredMechanism[] mechanisms;

    [SerializeField]
    private bool subscribeToActivation;
    public bool SubscribeToActivation => subscribeToActivation;

    [SerializeField]
    private bool subscribeToDeactivation;
    public bool SubscribeToDeactivation => subscribeToDeactivation;

    private int activePieces = 0;

    [SerializeField]
    private bool resetOnOneInactive;

    private bool puzzleSolved = false;

    [SerializeField]
    private string solvedSoundName;


    protected virtual void Awake()
    {
        if (mechanisms != null && mechanisms.Length > 0) 
        {
            if (subscribeToActivation)
            {
                RegisterActivation();
            }

            if (subscribeToDeactivation)
            {
                RegisterDeactivation();
            }
        }

        else 
        {
            Destroy(this);
        }
    }


    private void RegisterActivation()
    {
        for (int i = 0; i < mechanisms.Length; i++) 
        {
            mechanisms[i].OnActivation += AddPiece;
        }
    }

    private void RegisterDeactivation()
    {
        for (int i = 0; i < mechanisms.Length; i++)
        {
            mechanisms[i].OnDeactivation += RemovePiece;
        }
    }

    private void UnregisterActivation()
    {
        for (int i = 0; i < mechanisms.Length; i++)
        {
            mechanisms[i].OnActivation -= AddPiece;
        }

    }

    private void UnregisterDeactivation()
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
        //Debug.Log("Puzzle Solved");
        puzzleSolved = true;
        if (!string.IsNullOrEmpty(solvedSoundName)) 
        {
            Game.Instance.AudioManager.PlayEffect("PuzzleSolve");
        }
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
        if (puzzleSolved) 
        {
            Debug.Log("Puzzle reset");
            puzzleSolved = false;
        }
    }

    private void OnDisable()
    {
        if (subscribeToActivation)
        {
            UnregisterActivation();
        }

        if (subscribeToDeactivation)
        {
            UnregisterDeactivation();
        }
    }
}
