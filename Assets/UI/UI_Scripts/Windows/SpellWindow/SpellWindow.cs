using UnityEngine;
using UnityEngine.UI;

public class SpellWindow : BaseWindow
{
    [SerializeField]
    private SpellDataBase spellDB;

    [SerializeField] private SpellPanel evocationPanel;
    [SerializeField] private SpellPanel restorationPanel;
    [SerializeField] private SpellPanel banPanel;
    [SerializeField] private SpellPanel enchantmentPanel;
    [SerializeField] private SpellPanel revelationPanel;
    

    private void Awake()
    {
        if (spellDB == null)
        {
            spellDB = GameObject.FindGameObjectWithTag("SpellDatabase").GetComponent<SpellDataBase>();
        }
    }

    private void Start()
    {
        foreach (Spell spell in spellDB.Spells) 
        {
            if (spell.Archetype.UnlockedOnGameStart)
            {
                AddSpellToPanel(spell);
            }
        }
    }

    private void AddSpellToPanel(Spell spell)
    {
        switch (spell.Archetype.School)
        {
            case MagicSchool.Ban:
                Debug.Log("Case Ban");
                banPanel.AddSpell(spell.Archetype);
                break;

            case MagicSchool.Enchantment:
                enchantmentPanel.AddSpell(spell.Archetype);
                break;

            case MagicSchool.Evocation:
                evocationPanel.AddSpell(spell.Archetype);
                break;

            case MagicSchool.Restoration:
                restorationPanel.AddSpell(spell.Archetype);
                break;

            case MagicSchool.Revelation: 
                revelationPanel.AddSpell(spell.Archetype);
                break;

            case MagicSchool.None:
            default:
                break;
        }
    }
}
