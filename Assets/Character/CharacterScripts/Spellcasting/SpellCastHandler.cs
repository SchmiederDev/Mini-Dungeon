using UnityEngine;
using System.Collections;
using System;

public class SpellCastHandler : MonoBehaviour
{
    [SerializeField]
    private CharacterValues characterValues;

    [SerializeField]
    private SpellDB spellDB;

    [SerializeField]
    private SpellArchetype testSpell;

    private Spell _currentSpell;
    public Spell CurrentSpell 
    {
        set
        {
            if (value != null)
            {
                _currentSpell = value;
                EnterState();
            }
            return;
        }

        get { return _currentSpell; }
    }
    private SpellBaseState currentSpellState;

    private bool canCast = true;
    public bool IsCasting { get; private set; } = false;

    private float timer = 0;

    private void Awake()
    {
        currentSpellState = GetComponent<SpellStateNone>();
        CurrentSpell = new Spell(testSpell);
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
            Debug.Log("Reset");
        }
    }

    private void EnterState()
    {
        switch(_currentSpell.Archetype.Type)
        {
            case SpellType.Instant:
                currentSpellState = GetComponent<InstantSpellState>();
                GameObject prefab = spellDB.FindPrefab(CurrentSpell.Archetype.SpellName);
                if (prefab != null)
                {
                    (currentSpellState as InstantSpellState).InitSpellPrefab(prefab);
                }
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
        if (canCast && characterValues.SpendSourcePoints(CurrentSpell.Archetype.SourceCost))
        {
            canCast = false;
            currentSpellState.SetTarget(target);
            currentSpellState.Cast();
        }
    }
}
