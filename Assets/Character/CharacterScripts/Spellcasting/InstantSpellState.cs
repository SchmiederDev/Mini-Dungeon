using UnityEngine;
using System.Collections;

public class InstantSpellState : SpellBaseState
{
    [SerializeField]
    private SpellDataBase spellDB;

    private GameObject projectilePrefab;

    [SerializeField]
    private Transform sourcePoint;

    public override void Enter(SpellArchetype archetype)
    {
        base.Enter(archetype);

        StopAllCoroutines();

        if (spellDB == null) 
        {
            spellDB = GetComponentInChildren<SpellDataBase>();
        }

        projectilePrefab = spellDB.FindPrefab(Spell.SpellName);
    }

    public override bool Cast()
    {
        if (base.Cast()) 
        {
            StartCoroutine(CastDelay());
            return true;
        }
        return false;
    }

    IEnumerator CastDelay()
    {
        yield return new WaitForSeconds(Spell.Duration);
        GameObject projectileGO = Instantiate(projectilePrefab, transform);
        SpellProjectile projectile = projectileGO.GetComponent<SpellProjectile>();
        projectile.InitProjectile(SpellTarget.transform, sourcePoint, Spell.EffectValue);
    }
}
