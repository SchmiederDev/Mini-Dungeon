using UnityEngine;
using UnityEngine.UI;

public class SelectedSpells : MonoBehaviour
{
    [SerializeField]
    private Image LeftSpellIcon;

    private void Awake()
    {
        SpellSlot.OnSpellSelected += SetSpellIcon;
    }

    // Add logic for two selected spells later: LMB/ RMB
    public void SetSpellIcon(SpellArchetype archetype)
    {
        if (archetype != null) 
        {
            LeftSpellIcon.sprite = archetype.Icon;
            LeftSpellIcon.color = new Color(LeftSpellIcon.color.r, LeftSpellIcon.color.g, LeftSpellIcon.color.b, 1f);
        }
    }
}
