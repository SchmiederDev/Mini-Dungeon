using System;
using System.Collections;
using UnityEngine;

public class MultiMechanismSpellTrigger : SourceTypeTriggeredObject
{
    [SerializeField]
    private Mechanism[] mechanisms;

    [SerializeField]
    private bool activeForDuration;

    [SerializeField]
    private bool spellDuration;

    [SerializeField]
    private float duration;

    public Action OnActivation;
    public Action OnDeactivation;

    private bool wasActivated = false;

    protected override void OnSpellTrigger()
    {
        base.OnSpellTrigger();
    }

    protected override void OnSourceTrigger()
    {
        base.OnSourceTrigger();
        TriggerMechanisms();
    }

    private void TriggerMechanisms()
    {
        if (mechanisms != null && mechanisms.Length > 0)
        {
            for (int i = 0; i < mechanisms.Length; i++)
            {
                TriggerMechanism(mechanisms[i]);
            }
        }

        if(!wasActivated)
        {
            OnActivation?.Invoke();
            wasActivated = true;
        }
        
        if (activeForDuration)
        {
            StartCoroutine(WaitDuration());
        }
    }

    private void TriggerMechanism(Mechanism triggeredMechanism)
    {
        if (triggeredMechanism == null)
        {
            return;
        }

        if (!triggeredMechanism.IsActive)
        {
            triggeredMechanism.Activate();
            //Debug.Log("Activating " + triggeredMechanism.gameObject.name);
        }

        else
        {
            triggeredMechanism.Deactivate();
            //Debug.Log("Dectivating " + triggeredMechanism.gameObject.name);
        }
    }

    private IEnumerator WaitDuration()
    {
        yield return new WaitForSecondsRealtime(DetermineDuration());
        if (wasActivated)
        {
            OnDeactivation?.Invoke();
            wasActivated = false;
        }

        TriggerMechanisms();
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
