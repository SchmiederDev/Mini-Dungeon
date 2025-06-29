using UnityEngine;

public class HealingSpellState : SpellBaseState
{
    [SerializeField]
    private CharacterValues characterValues;

    private void Awake()
    {
        if (characterValues == null) 
        {
            characterValues = GetComponentInParent<CharacterValues>();
        }
    }

    public override void Cast()
    {
        base.Cast();
        if (characterValues.CurrentHealthPoints < characterValues.MaximumHealthPoints) 
        {
            characterValues.Heal(Spell.EffectValue);
        }
    }
}
