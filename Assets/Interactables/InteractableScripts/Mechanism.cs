using System;
using System.Collections;
using UnityEngine;

public class Mechanism : MonoBehaviour, IMechanism
{ 
    [SerializeField]
    private bool isActive = false;
    public bool IsActive => isActive;

    public Action OnActivate;
    public Action OnDeactivate;

    private bool isLocked = false;

    [SerializeField]
    private float timeToUnlock = 0.0f;

    public virtual bool Activate()
    {
        //Debug.Log($"Locked: {isLocked}");
        if (!isActive && !isLocked) 
        {
            //Debug.Log("Activate mechanism");
            isActive = true;
            OnActivate?.Invoke();
            return true;
        }
        return false;
    }

    public virtual bool Deactivate()
    {
        //Debug.Log($"Locked: {isLocked}");
        if (isActive && !isLocked)
        {
            //Debug.Log("Deactivate mechanism");
            isActive = false;
            OnDeactivate?.Invoke();
            return true;
        }
        return false;
    }

    public void LockMechanism()
    {
        isLocked = true;
    }

    public void UnlockMechanism(bool wait, bool activate)
    {
        //Debug.Log("Wait: " + wait);
        if (wait) 
        {
            StartCoroutine(WaitForUnlock(activate));
        }

        else 
        { 
            isLocked = false;
            if (activate) 
            {
                if (!isActive)
                    Activate();
                else
                    Deactivate();
            }
        }
        //Debug.Log($"Locked: {isLocked}");
    }

    private IEnumerator WaitForUnlock(bool activate)
    {
        yield return new WaitForSecondsRealtime(timeToUnlock);
        isLocked = false;
        if (activate)
        {
            if (!isActive)
                Activate();
            else
                Deactivate();
        }
        //Debug.Log($"Locked: {isLocked}");
    }
}
