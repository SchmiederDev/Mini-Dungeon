using UnityEngine;

public class EnemyTarget : SpellTarget
{
    [SerializeField]
    EnemyStats stats;

    private void Awake()
    {
        if (stats == null)
        {
            stats = GetComponent<EnemyStats>();
        }
    }

    protected override void OnSpellTrigger()
    {
        base.OnSpellTrigger();
        stats.TakeDamage(triggeringSpell.EffectValue, false, triggeringSpell.SourceType);
    }
}
