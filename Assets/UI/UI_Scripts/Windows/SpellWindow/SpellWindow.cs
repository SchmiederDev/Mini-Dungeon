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
            AddSpellToPanel(spell);
            spell.OnSpellUnlocked += ActivateSpellOnPanel;
        }
    }

    private void AddSpellToPanel(Spell spell)
    {
        switch (spell.Archetype.School)
        {
            case MagicSchool.Ban:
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

    public void ActivateSpellOnPanel(Spell spell)
    {
        if (spell == null)
        {
            Debug.Log("Warning new spell was null");
            return; 
        }

        Debug.Log("Spell Window activating");
        switch (spell.Archetype.School)
        {
            case MagicSchool.Ban:
                banPanel.ActivateSpell(spell.Archetype);
                break;

            case MagicSchool.Enchantment:
                enchantmentPanel.ActivateSpell(spell.Archetype);
                break;

            case MagicSchool.Evocation:
                evocationPanel.ActivateSpell(spell.Archetype);
                break;

            case MagicSchool.Restoration:
                restorationPanel.ActivateSpell(spell.Archetype);
                break;

            case MagicSchool.Revelation:
                revelationPanel.ActivateSpell(spell.Archetype);
                break;

            case MagicSchool.None:
                Debug.Log("Warning new spell school not handled yet.");
                break;
            default:
                break;
        }
    }

    public override void Show()
    {
        base.Show();
    }
}
