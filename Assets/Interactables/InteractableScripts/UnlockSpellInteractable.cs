using UnityEngine;

public class UnlockSpellInteractable : InputInteractable
{
    [SerializeField]
    private SpellArchetype spellArchetype;

    protected override void Awake()
    {
        base.Awake();
        if (spellArchetype == null)
        {
            Destroy(gameObject);
        }
    }

    protected override void Interact()
    {
        base.Interact();
        Game.Instance.SpellDB.LearnSpell(spellArchetype);
    }
}
