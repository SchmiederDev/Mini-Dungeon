using UnityEngine;

public class SourceTypeTriggeredObject : SpellTarget
{
    [SerializeField]
    private SourceType sourceType;

    protected override void OnSpellTrigger()
    {
        base.OnSpellTrigger();
        if (triggeringSpell.SourceType == sourceType) 
        {
            OnSourceTrigger();
        }
    }

    protected virtual void OnSourceTrigger()
    {
        Debug.Log("Source type invoke");
    }
}
