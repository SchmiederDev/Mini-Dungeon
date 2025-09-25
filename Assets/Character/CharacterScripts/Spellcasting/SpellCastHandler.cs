using UnityEngine;
using System.Collections;
using System;

public class SpellCastHandler : MonoBehaviour
{
    [SerializeField]
    private CharacterValues characterValues;

    [SerializeField]
    private SpellArchetype testSpell;

    public delegate void OnSpellCast(SpellType type);
    public OnSpellCast onSpellCast;

    private Spell _currentSpell;
    public Spell CurrentSpell 
    {
        set
        {
            if (value != null)
            {
                currentSpellState.Exit();
                _currentSpell = value;
                EnterState();
            }
            return;
        }

        get { return _currentSpell; }
    }
    private SpellBaseState currentSpellState;

    private bool canCast = true;

    private float timer = 0;

    public Action OnSpellEnded;

    private void Awake()
    {
        currentSpellState = GetComponent<SpellStateNone>();
        EquipSpell(testSpell);
        SpellSlot.OnSpellSelected += EquipSpell;
    }

    private void EquipSpell(SpellArchetype archetype)
    {
        if (archetype != null)
        {
            CurrentSpell = new Spell(archetype);
        }
    }

    private void Update()
    {
        if (!canCast) 
        {
            CountSpellCoolDown();
        }
    }

    private void CountSpellCoolDown()
    {
        timer += Time.deltaTime;
        if (timer >= CurrentSpell.Archetype.CastInterval) 
        {
            timer = 0;
            canCast = true;            
        }
    }

    private void EnterState()
    {
        switch(_currentSpell.Archetype.Type)
        {
            case SpellType.Instant:
                currentSpellState = GetComponent<InstantSpellState>();
                break;
            case SpellType.Ray:
                currentSpellState = GetComponent<RaySpellState>();
                break;

            case SpellType.Healing:
                currentSpellState = GetComponent<HealingSpellState>();
                break;

            case SpellType.AreaOfEffect:
                currentSpellState = GetComponent<AoESpellState>();
                break;

            case SpellType.Shield:
                currentSpellState = GetComponent<ShieldSpellState>();
                break;

            case SpellType.Kinetic:
                currentSpellState = GetComponent<KineticSpellState>();
                break;

            case SpellType.OnStaff:
                currentSpellState = GetComponent<OnStaffSpellState>();
                break;

            case SpellType.None:
                currentSpellState = GetComponent<SpellStateNone>();
                break;

            default:
                break;
        }

        currentSpellState.Enter(CurrentSpell.Archetype);
    }

    public void CastSpell(GameObject target)
    { 
        if (canCast)
        {                        
            currentSpellState.SetTarget(target);
            if (currentSpellState.Cast())
            {
                canCast = false;
                onSpellCast.Invoke(CurrentSpell.Archetype.Type);
            }
        }
    }

    private void OnDestroy()
    {
        SpellSlot.OnSpellSelected -= EquipSpell;
    }
}
