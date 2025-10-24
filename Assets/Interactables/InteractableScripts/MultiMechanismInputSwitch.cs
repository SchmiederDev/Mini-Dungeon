using UnityEngine;

public class MultiMechanismInputSwitch : InputInteractable
{
    [SerializeField]
    private Mechanism[] mechanisms;

    protected override void Interact()
    {
        base.Interact();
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
}
