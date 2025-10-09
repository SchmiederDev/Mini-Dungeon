using UnityEngine;

public class OnOffMechanism : Mechanism
{
    [SerializeField]
    private GameObject OnOffObject;

    public override bool Activate()
    {
        if (base.Activate())
        {
            OnOffObject.SetActive(true);
            return true;
        }

        return false;
    }

    public override bool Deactivate()
    {
        if (base.Deactivate()) 
        {
            OnOffObject.SetActive(false);
            return true;
        }
        return false;
    }
}
