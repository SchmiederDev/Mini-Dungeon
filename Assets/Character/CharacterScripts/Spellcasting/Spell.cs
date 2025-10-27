using System;
using UnityEngine;

public class Spell
{
    public SpellArchetype Archetype;
    public bool Unlocked { get; set; } = false;
    public Action<Spell> OnSpellUnlocked;

    public Spell(SpellArchetype archetype)
    {
        Archetype = archetype;
    }
}
