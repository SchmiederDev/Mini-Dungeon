using System.Collections.Generic;
using UnityEngine;

public class SpellDB : MonoBehaviour
{
    [SerializeField]
    private SpellArchetype[] archetypes;

    public List<Spell> Spells;

    private void Awake()
    {
        InitSpells();
    }

    private void InitSpells()
    {
        Spells = new List<Spell>();
        for (int i = 0; i < archetypes.Length; i++)
        {
            Spell spell = new Spell(archetypes[i]);
            if (archetypes[i].UnlockedOnGameStart)
            {
                spell.UnlockSpell();
            }
            Spells.Add(spell);
        }

        foreach (Spell spell in Spells)
        {
            Debug.Log(spell.Archetype.SpellName);
        }
    }

    public Spell FindSpell(string name, SpellType type)
    {
        return Spells.Find(spellElement => spellElement.Archetype.SpellName == name && spellElement.Archetype.Type == type);
    }
}
