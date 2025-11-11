using UnityEngine;

public class BoxTriggerSwitch : BoxTrigger
{
    [SerializeField]
    private Mechanism triggeredMechanism;

    private bool canTrigger = true;

    [SerializeField]
    private bool oneTimeOnlyInteraction = false;

    private bool triggeredOnce = false;

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        if (canTrigger)
        {
            if (!oneTimeOnlyInteraction)
            {
                TriggerMechanism();
            }

            else 
            {
                if (!triggeredOnce)
                {
                    TriggerMechanism();
                }
            }
        }
    }

    private void TriggerMechanism()
    {
        if (triggeredMechanism == null)
        {
            return;
        }

        canTrigger = false;

        if (!triggeredMechanism.IsActive)
        {
            triggeredMechanism.Activate();
        }

        else
        {
            triggeredMechanism.Deactivate();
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
