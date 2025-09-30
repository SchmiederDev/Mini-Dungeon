using System.Collections;
using UnityEngine;

public class SpellTriggeredMechanism : SourceTypeTriggeredObject
{
    [SerializeField]
    private GameObject mechanism;

    [SerializeField]
    private bool activeForDuration;

    [SerializeField]
    private bool spellDuration;

    [SerializeField]
    private float duration;

    protected override void OnSourceTrigger()
    {
        base.OnSourceTrigger();
        ActivateMechanism();
    }

    protected virtual void ActivateMechanism()
    {
        //Debug.Log("Activate mechanism");
        if (!mechanism.activeSelf)
        {
            mechanism.SetActive(true);
            if (activeForDuration) 
            {
                StartCoroutine(WaitDuration());
            }
        }
    }

    protected virtual void DeactivateMechanism()
    {
        //Debug.Log("Dectivate mechanism");
        if (mechanism.activeSelf) 
        {
            mechanism.SetActive(false);
        }
    }

    private IEnumerator WaitDuration()
    {
        yield return new WaitForSecondsRealtime(DetermineDuration());
        DeactivateMechanism();
    }

    private float DetermineDuration()
    {
        if (spellDuration) 
        {
            return triggeringSpell.Duration;
        }

        else 
        {
            return duration;
        }
    }
}
