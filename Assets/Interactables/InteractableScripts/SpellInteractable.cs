using UnityEngine;

public class SpellInteractable : Interactable
{
    [SerializeField]
    private SourceType sourceType;

    protected override void Interact(GameObject triggeringObject)
    {
        SpellObject spellObject = triggeringObject.GetComponent<SpellObject>();
        if (spellObject != null && spellObject.Spell != null) 
        {
                if (spellObject.Spell.SourceType == sourceType)
                {
                    SpellActionTriggered(triggeringObject, spellObject.Spell);
                }
        }
    }

    protected virtual void SpellActionTriggered(GameObject triggeringObject, SpellArchetype incomingSpell)
    {
        Debug.Log("Spell action triggered by: " + triggeringObject.name + " with spell: " + incomingSpell.SpellName);
    }
}
