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
    private bool requireQuestItem;

    [SerializeField]
    private bool removeItem = false;

    [SerializeField]
    private bool waitToUnlock = true;

    [SerializeField]
    private bool activateOnUnlock = false;

    [SerializeField]
    private QuestItemData questItem;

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

        if (requireQuestItem) 
        {
            if (questItem == null)
            {
                Debug.LogWarning($"WARNING! Requiring quest item but no quest data provided on {gameObject.name}. Script will self destruct");
                Destroy(this);
            }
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
            mechanisms[i].UnlockMechanism(waitToUnlock, activateOnUnlock);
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

        else if (requireQuestItem)
        {
            if (Inventory.Instance.ContainsItem(questItem))
            {
                Debug.Log("Contains item");
                UnlockMechanisms();
                if (removeItem)
                {
                    Inventory.Instance.RemoveItem(questItem);
                }
            }
                 
        }

        else
        {
            UnlockMechanisms();
        }
    }
}
