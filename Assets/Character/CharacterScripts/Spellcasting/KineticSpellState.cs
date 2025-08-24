using UnityEngine;

public class KineticSpellState : SpellBaseState
{
    [SerializeField]
    private PlayerInput input;

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private float maxXDistance;
    
    [SerializeField]
    private float maxYDistance;
    
    [SerializeField]
    private float maxZDistance;

    private KineticObject kineticObject;

    public override bool Cast()
    {
        if (base.Cast() && SpellTarget.gameObject.CompareTag("MovableObject")) 
        {
            if (kineticObject == null)
            {
                kineticObject = SpellTarget.AddComponent<KineticObject>();
                kineticObject.InitKineticObject(characterValues.transform, input, moveSpeed, maxXDistance, maxYDistance, maxZDistance);
                kineticObject.OnDestroy += ResetObject;
            }
            return true;
        }

        return false;
    }

    private void ResetObject()
    {
        kineticObject.OnDestroy -= ResetObject;
        kineticObject = null;
    }
}
