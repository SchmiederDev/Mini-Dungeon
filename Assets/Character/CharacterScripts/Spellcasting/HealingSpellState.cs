using UnityEngine;

public class HealingSpellState : SpellBaseState
{   

    public override bool Cast()
    {
        if (base.Cast()) 
        {   
            if (characterValues.CurrentHealthPoints < characterValues.MaximumHealthPoints)
            {
                characterValues.Heal(Spell.EffectValue);
                return true;
            }
            else
            {
                characterValues.AddSourcePoints(Spell.SourceCost);
                return false;
            }
        }
        return false;
        
    }
}
