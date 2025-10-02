using UnityEngine;

public class MechanismLock : InputInteractable
{
    [SerializeField]
    private Mechanism[] mechanisms;

    [SerializeField]
    private bool lockOnAwake = true;

    [SerializeField]
    private bool requireKey;

    [SerializeField]
    private bool waitToUnlock = true;

    protected override void Awake()
    {
        base.Awake();
        if (mechanisms.Length == 0)
        {
            Destroy(this);
        }

        if (lockOnAwake) 
        {
            LockMechanisms();
        }
    }

    public void LockMechanisms()
    {
        //Debug.Log("locking mechanisms");
        for (int i = 0; i < mechanisms.Length; i++) 
        {
            mechanisms[i].LockMechanism();
        }
    }

    public void UnlockMechanisms()
    {
        for (int i = 0; i < mechanisms.Length; i++)
        {
            mechanisms[i].UnlockMechanism(waitToUnlock);
        }
    }

    protected override void Interact()
    {
        base.Interact();
        if (requireKey) 
        {
            Debug.Log("key required");
            bool removedKeySuccessfully = Inventory.Instance.RemoveKey();
            if (removedKeySuccessfully)
            {
                Debug.Log("removed key");
                UnlockMechanisms();
            }
        }

        else 
        {
            UnlockMechanisms();
        }
    }
}
