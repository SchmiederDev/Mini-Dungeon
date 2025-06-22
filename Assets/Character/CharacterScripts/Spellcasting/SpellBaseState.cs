using UnityEngine;

public class SpellBaseState : MonoBehaviour, ISpellState
{    
    protected GameObject SpellTarget;
    protected SpellArchetype Spell;

    public void SetTarget(GameObject spellTarget)
    {
        SpellTarget = spellTarget;
    }

    public virtual void Enter(SpellArchetype archetype)
    {
        Spell = archetype;
        Debug.Log("Entered spell: " + Spell.SpellName);
    }

    public virtual void Cast()
    {
        Debug.Log("Casting spell: " +  Spell.SpellName);
    }

    public virtual void Exit() 
    {
        StopAllCoroutines();
    }
    
}
