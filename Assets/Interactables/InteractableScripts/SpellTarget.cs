using System;
using UnityEngine;

public class SpellTarget : MonoBehaviour
{
    protected SpellArchetype triggeringSpell;

    public Action OnSpellTriggered;

    public void TriggerSpellAction(SpellArchetype spell)
    {  
        if (spell == null) 
        {
            return;
        }

        triggeringSpell = spell;
        OnSpellTrigger();
    }

    protected virtual void OnSpellTrigger()
    {
        //Debug.Log($"Object {gameObject.name} was hit with spell {triggeringSpell.SpellName}");
        OnSpellTriggered?.Invoke();
    }
}
