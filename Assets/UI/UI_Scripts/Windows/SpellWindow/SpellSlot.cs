using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SpellSlot : MonoBehaviour
{
    public bool IsEmpty { get; private set; } = true;

    public SpellArchetype AssociatedSpell { get; private set; } = null;

    [SerializeField]
    private Image spellIcon;

    [SerializeField]
    private TMP_Text spellLevelText;

    public static Action<SpellArchetype> OnSpellSelected;

    public void InitSpellSlot(SpellArchetype spellArchetype)
    {
        if (spellArchetype != null)
        {
            IsEmpty = false;
            AssociatedSpell = spellArchetype;
            spellIcon.sprite = AssociatedSpell.Icon;
            spellIcon.color = new Color(spellIcon.color.r, spellIcon.color.g, spellIcon.color.b, 1f);
            spellLevelText.text = AssociatedSpell.SpellLevel.ToString();
        }

        else
        {
            Debug.LogWarning("Warning spell archetype for initializing spell slots missing");
        }
    }

    public void ResetSpell()
    {
        IsEmpty = true;
        AssociatedSpell = null;
        spellIcon = null;
        spellIcon.color = new Color(spellIcon.color.r, spellIcon.color.g, spellIcon.color.b, 0f);
        spellLevelText.text = string.Empty;
    }

    public void SelectSpell()
    {
        if (!IsEmpty && AssociatedSpell != null) 
        {
            OnSpellSelected?.Invoke(AssociatedSpell);
            UserInterfaceManager.Instance.CloseSpellWindow();   
        }
    }
}
