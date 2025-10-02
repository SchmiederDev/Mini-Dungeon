using UnityEngine;

public class TriggerSwitch : Interactable
{
    [SerializeField]
    private Mechanism triggeredMechanism;

    private bool canTrigger = true;

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        if (canTrigger ) 
        {
            TriggerMechanism();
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
    }

    private void OnTriggerExit(Collider other)
    {
        canTrigger = true;
    }
}
