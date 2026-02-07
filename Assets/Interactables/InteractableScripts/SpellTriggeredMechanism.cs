using System;
using System.Collections;
using UnityEngine;

public class SpellTriggeredMechanism : SourceTypeTriggeredObject
{
    [SerializeField]
    protected Mechanism mechanism;

    [SerializeField]
    private bool activeForDuration;

    [SerializeField]
    private bool spellDuration;

    [SerializeField]
    private float duration;

    public Action OnActivation;
    public Action OnDeactivation;

    [SerializeField]
    private bool triggerOnlyOnce = false;

    private bool wasTriggeredOnce = false;

    protected override void OnSourceTrigger()
    {
        base.OnSourceTrigger();
        if (triggerOnlyOnce)
        {
            if(!wasTriggeredOnce)
            {
                TriggerMechanism();
                wasTriggeredOnce = true;
            }
        }

        else
        {
            TriggerMechanism();
            if (!wasTriggeredOnce)
            {
                wasTriggeredOnce = true;
            }
        }
        AdditionalAction();
    }

    private void TriggerMechanism()
    {
        if (!mechanism.IsActive)
        {
            ActivateMechanism();
        }

        else
        {
            DeactivateMechanism();
        }
    }

    protected virtual void ActivateMechanism()
    {
        //Debug.Log("Activate mechanism");
        mechanism.Activate();
        OnActivation?.Invoke();
        if (activeForDuration)
        {
            StartCoroutine(WaitDuration());
        }
        
    }

    protected virtual void DeactivateMechanism()
    {
        //Debug.Log("Dectivate mechanism");
        mechanism.Deactivate();
        OnDeactivation?.Invoke();
    }

    protected virtual void AdditionalAction()
    {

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
