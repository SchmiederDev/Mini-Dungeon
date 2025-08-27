using UnityEngine;

public class SpellInteractable : Interactable
{
    [SerializeField]
    private SourceType sourceType;

    protected override void Interact(GameObject triggeringObject)
    {
        SpellArchetype incomingSpell = triggeringObject.GetComponent<SpellObject>().Spell;
        if (incomingSpell != null) 
        {
            if (incomingSpell.SourceType == sourceType) 
            {
                SpellActionTriggered(triggeringObject, incomingSpell);
            }
        }
    }

    protected virtual void SpellActionTriggered(GameObject triggeringObject, SpellArchetype incomingSpell)
    {
        Debug.Log("Spell action triggered by: " + triggeringObject.name + " with spell: " + incomingSpell.SpellName);
    }
}
