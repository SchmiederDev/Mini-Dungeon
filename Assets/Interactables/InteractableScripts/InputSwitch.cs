using UnityEngine;

public class InputSwitch : InputInteractable
{
    [SerializeField]
    private Mechanism triggeredMechanism;

    protected override void Interact()
    {
        base.Interact();
        TriggerMechanism();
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
        }

        else
        {
            triggeredMechanism.Deactivate();
        }
    }
}
