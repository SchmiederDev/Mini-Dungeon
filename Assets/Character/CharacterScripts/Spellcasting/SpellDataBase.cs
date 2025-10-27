using System;
using System.Collections.Generic;
using UnityEngine;

public class SpellDataBase : MonoBehaviour
{
    [SerializeField]
    private SpellArchetype[] archetypes;

    public List<Spell> Spells;
    public List<GameObject> SpellPrefabs;

    public Action<string,Spell> OnSpellUnlocked;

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
                spell.Unlocked = true;
                spell.OnSpellUnlocked?.Invoke(spell);
            }
            Spells.Add(spell);
        }
    }

    public Spell FindSpell(string name, SpellType type)
    {
        return Spells.Find(spellElement => spellElement.Archetype.SpellName == name && spellElement.Archetype.Type == type);
    }


    public Spell FindSpell(string name, MagicSchool school)
    {
        return Spells.Find(spellElement => spellElement.Archetype.SpellName == name && spellElement.Archetype.School == school);
    }

    public Spell FindSpell(SpellArchetype archetype)
    {
        return Spells.Find(spellElement => spellElement.Archetype == archetype);
    }

    public GameObject FindPrefab(string name)
    {
        return SpellPrefabs.Find(prefabElement => prefabElement.name == name);
    }

    public void LearnSpell(SpellArchetype archetype)
    {        
        if (archetype != null) 
        {
            Spell newSpell = FindSpell(archetype);
            if (newSpell != null)
            {
                if (!newSpell.Unlocked)
                {
                    string learnedSpellText = "You learned ";
                    //string learnedSpellText = $"You learned {newSpell.Archetype.SpellName}";
                    //UserInterfaceManager.Instance.PlayerMessageDisplay.DisplayPlayerMessage(learnedSpellText);
                    newSpell.Unlocked = true;
                    OnSpellUnlocked?.Invoke(learnedSpellText, newSpell);                    
                }

                else
                {
                    string spellAlreadyKnownText = $"Spell {newSpell.Archetype.SpellName} already known";
                    UserInterfaceManager.Instance.PlayerMessageDisplay.DisplayPlayerMessage(spellAlreadyKnownText);
                }
            }

            else
            {
                Debug.LogWarning($"Warning {archetype.SpellName} could not be learned. Spell not found");
            }
        }

        else
        {
            Debug.LogWarning("WARNING: Trying to learn spell with empty archetype");
        }
    }
}
