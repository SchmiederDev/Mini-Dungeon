using UnityEngine;

public class SpellBaseState : MonoBehaviour, ISpellState
{
    protected GameObject SpellTarget;
    protected SpellArchetype Spell;
    [SerializeField]
    protected CharacterValues characterValues;

    protected virtual void Awake()
    {
        if (characterValues == null)
        {
            characterValues = GetComponentInParent<CharacterValues>();
        }
    }

    public void SetTarget(GameObject spellTarget)
    {
        SpellTarget = spellTarget;
    }

    public virtual void Enter(SpellArchetype archetype)
    {
        Spell = archetype;
    }

    public virtual bool Cast()
    {
        //Debug.Log("Casting spell: " +  Spell.SpellName);
        if (characterValues.SpendSourcePoints(Spell.SourceCost))
        {
            return true;
        }
        return false;
    }

    public virtual void Exit() 
    { 
        StopAllCoroutines();
    }
    
}
