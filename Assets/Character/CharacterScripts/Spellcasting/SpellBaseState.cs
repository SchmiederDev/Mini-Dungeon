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
        characterValues.OnSourceChanged += ShowSourcePoints;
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
        characterValues.OnSourceChanged -= ShowSourcePoints;    
        StopAllCoroutines();
    }

    private void ShowSourcePoints()
    {
        //Debug.Log("Source Points: " + characterValues.CurrentSourcePoints);
    }
    
}
