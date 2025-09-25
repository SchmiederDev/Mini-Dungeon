using System.Collections;
using UnityEngine;

public class RaySpellState : SpellBaseState
{
    [SerializeField]
    private SpellCastHandler spellHandler;

    [SerializeField]
    private Transform sourcePoint;

    [SerializeField]
    private LineRenderer lineRenderer;

    private bool targetCanTakeDamage = true;

    public override void Enter(SpellArchetype archetype)
    {
        base.Enter(archetype);

        if (spellHandler == null) 
        {
            spellHandler = GetComponent<SpellCastHandler>();
        }

        spellHandler.OnSpellEnded += ResetLineRenderer;

        if (Spell != null && Spell.AssociatedMaterial != null) 
        {
            lineRenderer.material = Spell.AssociatedMaterial;
        }
    }

    public override bool Cast()
    {
        if (base.Cast()) 
        {
            DrawRay();
            DetermineAndDamageEnemyTarget();
            DetermineAndActUponSpellTarget();
            return true;
        }

        return false;
    }

    private void DetermineAndDamageEnemyTarget()
    {
        if (SpellTarget.CompareTag("Enemy"))
        {
            EnemyStats enemyStats = SpellTarget.GetComponent<EnemyStats>();
            if (targetCanTakeDamage)
            {
                enemyStats.TakeDamage(Spell.EffectValue);
                targetCanTakeDamage = false;
                StartCoroutine(WaitDamageDelay());
            }
        }
    }

    private void DetermineAndActUponSpellTarget()
    {
        if (SpellTarget.CompareTag("SpellTarget"))
        {
            SpellTriggeredMechanism mechanism = SpellTarget.GetComponent<SpellTriggeredMechanism>();
            if (mechanism != null) 
            {
                mechanism.ActivateMechanism();
            }

            SpellDestructible destructible = SpellTarget.GetComponent<SpellDestructible>();
            if (destructible != null)
            {
                destructible.TakeDamage(Spell.EffectValue, Spell.Duration);
            }
        }
    }

    private IEnumerator WaitDamageDelay()
    {
        yield return new WaitForSecondsRealtime(Spell.Duration);
        targetCanTakeDamage = true;
    }

    private void DrawRay()
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, sourcePoint.position);
        lineRenderer.SetPosition(1, SpellTarget.transform.position);
    }

    private void ResetLineRenderer()
    {
        lineRenderer.positionCount = 0;
    }

}
