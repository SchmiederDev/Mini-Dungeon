using System.Collections.Generic;
using UnityEngine;

public class SpellDataBase : MonoBehaviour
{
    [SerializeField]
    private SpellArchetype[] archetypes;

    public List<Spell> Spells;
    public List<GameObject> SpellPrefabs;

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
    }

    public Spell FindSpell(string name, SpellType type)
    {
        return Spells.Find(spellElement => spellElement.Archetype.SpellName == name && spellElement.Archetype.Type == type);
    }

    public GameObject FindPrefab(string name)
    {
        return SpellPrefabs.Find(prefabElement => prefabElement.name == name);
    }
}
