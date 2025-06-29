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
        characterValues.Heal(Spell.EffectValue);
    }
}
