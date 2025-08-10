using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SpellSlot : MonoBehaviour
{
    public bool IsEmpty { get; private set; } = true;
    public bool IsActivated { get; private set; } = false;

    public SpellArchetype AssociatedSpell { get; private set; } = null;

    [SerializeField]
    private Button spellButton;

    [SerializeField]
    private Image spellIcon;

    [SerializeField]
    private TMP_Text spellLevelText;

    public static Action<SpellArchetype> OnSpellSelected;

    private void Awake()
    {
        DeactivateSpell();
    }

    public void InitSpellSlot(SpellArchetype spellArchetype)
    {
        if (spellArchetype != null)
        {
            IsEmpty = false;
            AssociatedSpell = spellArchetype;
            spellIcon.sprite = AssociatedSpell.Icon;

            if (spellArchetype.UnlockedOnGameStart) 
            {
                ActivateSpell();
            }
        }

        else
        {
            Debug.LogWarning("Warning spell archetype for initializing spell slots missing");
        }
    }

    public void ActivateSpell()
    {
        spellIcon.color = new Color(spellIcon.color.r, spellIcon.color.g, spellIcon.color.b, 1f);
        spellLevelText.text = AssociatedSpell.SpellLevel.ToString();
        spellButton.enabled = true;
    }

    public void DeactivateSpell()
    {
        spellIcon.color = new Color(spellIcon.color.r, spellIcon.color.g, spellIcon.color.b, 0f);
        spellLevelText.text = string.Empty;
        spellButton.enabled = false;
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
