using UnityEngine;

public interface ISpellState
{
    void Enter(SpellArchetype spellArchetype);
    bool Cast();
}
