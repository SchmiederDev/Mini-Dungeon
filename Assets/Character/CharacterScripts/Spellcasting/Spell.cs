using System;
using UnityEngine;

public class Spell
{
    public SpellArchetype Archetype;
    public bool Unlocked { get; private set; } = false;
    public Action<Spell> OnSpellUnlocked;

    public Spell(SpellArchetype archetype)
    {
        Archetype = archetype;
    }

    public void UnlockSpell()
    {
        Unlocked = true;
        OnSpellUnlocked?.Invoke(this);
    }
}
