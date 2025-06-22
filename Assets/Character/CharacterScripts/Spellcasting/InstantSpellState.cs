using UnityEngine;

public class InstantSpellState : SpellBaseState
{
    private GameObject projectilePrefab;

    [SerializeField]
    private Transform sourcePoint;
    
    public void InitSpellPrefab(GameObject prefab)
    {
        projectilePrefab = prefab;
    }

    public override void Cast()
    {
        base.Cast();
        GameObject projectileGO = Instantiate(projectilePrefab, transform);
        SpellProjectile projectile = projectileGO.GetComponent<SpellProjectile>();
        projectile.InitProjectile(SpellTarget.transform, sourcePoint);
    }
}
