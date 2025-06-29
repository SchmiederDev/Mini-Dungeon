using UnityEngine;

public class ShieldSpellState : SpellBaseState
{
    [SerializeField]
    private GameObject ShieldGameObject;

    [SerializeField]
    private SpellCastHandler spellHandler;

    protected override void Awake()
    {
        base.Awake();
        ShieldGameObject.SetActive(false);   
        if (spellHandler == null )
        {
            spellHandler = GetComponent<SpellCastHandler>();
        }
    }

    private void DeactivateShield()
    {
        ShieldGameObject.SetActive(false);
        characterValues.IsShieldActive = false;
    }

    public override void Enter(SpellArchetype archetype)
    {
        base.Enter(archetype);
        spellHandler.OnSpellEnded += DeactivateShield;
    }

    public override bool Cast()
    {
        if (base.Cast())
        {
            if (!ShieldGameObject.activeSelf)
            {
                ShieldGameObject.SetActive(true);
                characterValues.IsShieldActive = true;
            }
            
            return true;
        }

        else
        {
            DeactivateShield();
            return false;
        }        
    }

    public override void Exit()
    {
        base.Exit();
        spellHandler.OnSpellEnded -= DeactivateShield;
    }

    
}
