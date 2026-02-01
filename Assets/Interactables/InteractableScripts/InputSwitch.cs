using UnityEngine;

public class InputSwitch : InputInteractable
{
    [SerializeField]
    private Mechanism triggeredMechanism;

    [SerializeField]
    private bool oneTimeOnlyInteraction = false;

    private bool triggeredOnce = false;

    protected override void Interact()
    {
        base.Interact();
        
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

    private void TriggerMechanism()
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

        if (!triggeredOnce)
        {
            triggeredOnce = true;
        }
    }
}
