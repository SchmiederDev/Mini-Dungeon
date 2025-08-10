using System;
using UnityEngine;

public class SpellPanel : MonoBehaviour
{
    [SerializeField]
    private MagicSchool asscociatedSchoolOfMagic;
    public MagicSchool AssociatedSchoolOfMagic => asscociatedSchoolOfMagic;

    private SpellSlot[] spellSlots;

    private void Awake()
    {
        spellSlots = GetComponentsInChildren<SpellSlot>();        
    }

    public void AddSpell(SpellArchetype archetype)
    {
        SpellSlot slot = FindEmptySlot();
        if (slot != null) 
        {
            slot.InitSpellSlot(archetype);
        }
    }

    private SpellSlot FindEmptySlot()
    {
        SpellSlot emptySlot = Array.Find(spellSlots, slot => slot.IsEmpty);
        return emptySlot;
    }

    private void RemoveSpell(string spellName, MagicSchool school) 
    {
        SpellSlot removeSpell = Array.Find(spellSlots, slot => slot.AssociatedSpell.SpellName == spellName && slot.AssociatedSpell.School == school);
        if (removeSpell != null) 
        {
            removeSpell.ResetSpell();
        }
    }
}
