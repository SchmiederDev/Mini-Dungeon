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

    [SerializeField]
    private AudioSource activatedSound;

    [SerializeField]
    private AudioSource inactiveSound;

    [SerializeField]
    private AudioSource lockedSound;

    [SerializeField]
    private AudioSource unlockedSound;

    private AudioSource currentSound;

    public virtual bool Activate()
    {
        //Debug.Log($"Locked: {isLocked}");
        if (!isActive && !isLocked) 
        {
            //Debug.Log("Activate mechanism");
            isActive = true;
            PlaySoundEffect(activatedSound);
            OnActivate?.Invoke();
            return true;
        }

        PlaySoundEffect(lockedSound);
        return false;
    }

    private void PlaySoundEffect(AudioSource source)
    {
        if (source != null && source.clip != null)
        {
            if (currentSound != null) 
            {
                currentSound.Stop();
            }
            currentSound = source;
            currentSound.Play();
        }
    }

    public virtual bool Deactivate()
    {
        //Debug.Log($"Locked: {isLocked}");
        if (isActive && !isLocked)
        {
            //Debug.Log("Deactivate mechanism");
            isActive = false;
            OnDeactivate?.Invoke();
            PlaySoundEffect(inactiveSound);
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
            PlaySoundEffect(unlockedSound);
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
        PlaySoundEffect(unlockedSound);
        //Debug.Log($"Locked: {isLocked}");
    }
}
