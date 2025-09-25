using UnityEngine;

public class SpellObject : MonoBehaviour
{
    [SerializeField]
    private SpellArchetype spell;
    public SpellArchetype Spell => spell;

    public void SetActiveSpell(SpellArchetype spell)
    { 
        this.spell = spell; 
    }

    public void ResetSpell()
    { 
        spell = null; 
    }
}
