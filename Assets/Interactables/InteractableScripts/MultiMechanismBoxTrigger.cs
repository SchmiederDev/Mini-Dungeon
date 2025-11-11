using UnityEngine;

public class MultiMechanismBoxTrigger : BoxTrigger
{
    [SerializeField]
    private Mechanism[] mechanisms;

    private bool canTrigger = true;

    [SerializeField]
    private bool oneTimeOnlyInteraction = false;

    private bool triggeredOnce = false;

    protected override void Interact(GameObject triggeringOBject)
    {
        base.Interact(triggeringOBject);
        if (canTrigger)
        {
            if (!oneTimeOnlyInteraction)
            {
                TriggerMechanisms();
            }

            else
            {
                if (!triggeredOnce)
                {                    
                    TriggerMechanisms();
                }
            }
        }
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
    }

    private void TriggerMechanism(Mechanism triggeredMechanism)
    {
        if (triggeredMechanism == null)
        {
            return;
        }

        canTrigger = false;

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

        if (!triggeredOnce)
        {
            triggeredOnce = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!oneTimeOnlyInteraction)
        {
            canTrigger = true;
        }
    }

}
