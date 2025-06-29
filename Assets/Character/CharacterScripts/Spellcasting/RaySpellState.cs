using UnityEngine;

public class RaySpellState : SpellBaseState
{
    [SerializeField]
    private SpellCastHandler spellHandler;

    [SerializeField]
    private Transform sourcePoint;

    [SerializeField]
    private LineRenderer lineRenderer;

    

    public override void Enter(SpellArchetype archetype)
    {
        base.Enter(archetype);

        if (spellHandler == null) 
        {
            spellHandler = GetComponent<SpellCastHandler>();
        }

        spellHandler.OnSpellEnded += ResetLineRenderer;

        if (Spell != null && Spell.AssociatedMaterial != null) 
        {
            lineRenderer.material = Spell.AssociatedMaterial;
        }
    }

    public override bool Cast()
    {
        if (base.Cast()) 
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, sourcePoint.position);
            lineRenderer.SetPosition(1, SpellTarget.transform.position);
            return true;
        }

        return false;
    }

    private void ResetLineRenderer()
    {
        lineRenderer.positionCount = 0;
    }

}
