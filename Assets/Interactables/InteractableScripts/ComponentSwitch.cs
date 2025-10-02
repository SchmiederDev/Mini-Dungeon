using UnityEngine;

public class ComponentSwitch : Mechanism
{
    [SerializeField]
    private Behaviour component;

    public override bool Activate()
    {
        if (base.Activate()) 
        {
            component.enabled = true;
            return true;
        }

        return false;        
    }

    public override bool Deactivate()
    {
        if (base.Deactivate()) 
        {
            component.enabled = false;
            return true;
        }
        
        return false;
    }
}
