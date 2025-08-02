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
            return true;
        }

        return false;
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
